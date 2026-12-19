import unittest
from unittest.mock import Mock

from watchdog import ProgressWatchdog


class WatchdogTests(unittest.TestCase):
    def make(self):
        self.now = 0.0
        self.exit = Mock()
        return ProgressWatchdog(600, Mock(), exit_fn=self.exit, clock=lambda: self.now)

    def test_healthy_while_progressing(self):
        dog = self.make()
        for _ in range(5):
            self.now += 500
            dog.progress()
            self.assertTrue(dog.check())
        self.exit.assert_not_called()

    def test_exits_when_stalled(self):
        dog = self.make()
        self.now = 601
        self.assertFalse(dog.check())
        self.exit.assert_called_once_with(1)

    def test_progress_resets_the_clock(self):
        dog = self.make()
        self.now = 590
        dog.progress()
        self.now = 1000
        self.assertTrue(dog.check())
        self.exit.assert_not_called()


if __name__ == "__main__":
    unittest.main()
