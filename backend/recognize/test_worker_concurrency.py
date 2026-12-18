import asyncio
import threading
import time
import unittest
from types import SimpleNamespace
from unittest.mock import Mock, patch

import recognizer
from worker_concurrency import run_blocking, run_bounded


class ConcurrencyTests(unittest.IsolatedAsyncioTestCase):
    async def test_limit_and_failure_isolation(self):
        active = peak = 0
        completed = []
        async def action(i):
            nonlocal active, peak
            active += 1
            peak = max(peak, active)
            try:
                await asyncio.sleep(0.01)
                if i == 2:
                    raise ValueError("expected")
                completed.append(i)
            except ValueError:
                pass
            finally:
                active -= 1
        await run_bounded(range(8), action, 3)
        self.assertEqual(peak, 3)
        self.assertEqual(sorted(completed), [0, 1, 3, 4, 5, 6, 7])

    async def test_invalid_limit(self):
        with self.assertRaises(ValueError):
            await run_bounded([], lambda _: None, 0)

    async def test_blocking_call_drains_on_timeout(self):
        finished = threading.Event()
        def blocking():
            time.sleep(0.05)
            finished.set()
        with self.assertRaises(asyncio.TimeoutError):
            await asyncio.wait_for(run_blocking(blocking), timeout=0.01)
        self.assertTrue(finished.is_set())

    async def test_tracker_serializes_shared_storage(self):
        tracker = recognizer.RadioPlaysTracker.__new__(recognizer.RadioPlaysTracker)
        tracker.write_lock = asyncio.Lock()
        tracker.logger = Mock()
        tracker.stream_capture = SimpleNamespace(capture=lambda url, name, **kw: name)
        tracker.spotify_client = Mock()
        tracker.spotify_client.search_track.side_effect = lambda title, artist: ({"id": title}, 1)
        tracker.config_manager = Mock()
        tracker.track_processor = Mock()
        active = peak = 0
        lock = threading.Lock()
        def store(*args):
            nonlocal active, peak
            with lock:
                active += 1
                peak = max(peak, active)
            time.sleep(0.005)
            with lock:
                active -= 1
        tracker.track_processor.process_track.side_effect = store
        class Recognizer:
            async def recognize(self, path):
                return {"track": {"title": path, "subtitle": "artist"}}
        stations = [recognizer.StationConfig(str(i), "url") for i in range(8)]
        with patch.object(recognizer, "SongRecognizer", Recognizer):
            await run_bounded(stations, tracker.process_station, 3)
        self.assertEqual(peak, 1)
        self.assertEqual(tracker.config_manager.update_last_song_recorded.call_count, 8)
        tracker.logger.error.assert_not_called()

    async def test_failed_station_does_not_block_others(self):
        tracker = recognizer.RadioPlaysTracker.__new__(recognizer.RadioPlaysTracker)
        tracker.write_lock = asyncio.Lock()
        tracker.logger = Mock()
        def capture(url, name, **kw):
            if name == "bad":
                raise ConnectionError("stream unavailable")
            return name
        tracker.stream_capture = SimpleNamespace(capture=capture)
        tracker.spotify_client = Mock()
        tracker.spotify_client.search_track.side_effect = lambda title, artist: ({"id": title}, 1)
        tracker.config_manager = Mock()
        tracker.track_processor = Mock()
        class Recognizer:
            async def recognize(self, path):
                return {"track": {"title": path, "subtitle": "artist"}}
        stations = [recognizer.StationConfig(n, "url") for n in ["a", "bad", "b"]]
        with patch.object(recognizer, "SongRecognizer", Recognizer):
            await run_bounded(stations, tracker.process_station, 3)
        self.assertEqual(tracker.track_processor.process_track.call_count, 2)
        self.assertEqual(tracker.config_manager.update_last_song_recorded.call_count, 2)
        tracker.logger.error.assert_called_once()

    async def test_duplicate_not_stored(self):
        tracker = recognizer.RadioPlaysTracker.__new__(recognizer.RadioPlaysTracker)
        tracker.write_lock = asyncio.Lock()
        tracker.logger = Mock()
        tracker.stream_capture = SimpleNamespace(capture=lambda *a, **kw: "sample")
        tracker.spotify_client = Mock()
        tracker.spotify_client.search_track.return_value = ({"id": "same"}, 1)
        tracker.config_manager = Mock()
        tracker.track_processor = Mock()
        class Recognizer:
            async def recognize(self, path):
                return {"track": {"title": "song", "subtitle": "artist"}}
        with patch.object(recognizer, "SongRecognizer", Recognizer):
            await tracker.process_station(recognizer.StationConfig("test", "url", "same"))
        tracker.track_processor.process_track.assert_not_called()
        tracker.config_manager.update_last_song_recorded.assert_not_called()


if __name__ == "__main__":
    unittest.main()
