"""Exit the worker when it stops making progress, so Docker restarts it.

After the Pi's WiFi drops, a blocking network call can hang in a way no
timeout catches, and the polling loop then waits on it forever. Docker's
restart policy only acts on a process that exits, so a background thread
watches for progress and exits the process when there has been none for too
long. `restart: unless-stopped` then brings up a fresh worker.
"""
import logging
import os
import sys
import threading
import time


class ProgressWatchdog:
    def __init__(self, stall_seconds, logger=None, check_every=30, exit_fn=None, clock=time.monotonic):
        self.stall_seconds = stall_seconds
        self.check_every = check_every
        self.logger = logger or logging.getLogger(__name__)
        self._exit = exit_fn or _hard_exit
        self._clock = clock
        self._last_progress = clock()
        self._lock = threading.Lock()

    def progress(self):
        with self._lock:
            self._last_progress = self._clock()

    def stalled_for(self):
        with self._lock:
            return self._clock() - self._last_progress

    def check(self):
        """Exit if stalled. Returns True while the worker is healthy."""
        idle = self.stalled_for()
        if idle < self.stall_seconds:
            return True
        self.logger.critical(
            f"No station processed successfully for {idle:.0f}s; exiting so Docker restarts the worker",
            extra={'station': 'system'}
        )
        self._exit(1)
        return False

    def start(self):
        def loop():
            while self.check():
                time.sleep(self.check_every)
        threading.Thread(target=loop, name='progress-watchdog', daemon=True).start()


def _hard_exit(code):
    # sys.exit from a thread only ends that thread, and the main thread may be
    # the one that is stuck, so leave via os._exit after flushing the logs.
    loggers = [logging.root] + [
        logger for logger in logging.Logger.manager.loggerDict.values()
        if isinstance(logger, logging.Logger)
    ]
    for logger in loggers:
        for handler in logger.handlers:
            try:
                handler.flush()
            except Exception:
                pass
    sys.stdout.flush()
    sys.stderr.flush()
    os._exit(code)
