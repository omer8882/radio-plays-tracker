import unittest
from types import SimpleNamespace
from unittest.mock import MagicMock

import recognizer
from postgres_connector import PostgresConnector, UnknownStationError


def connector_with_stations(stations):
    """A connector over a fake connection whose stations table is `stations`."""
    connector = PostgresConnector.__new__(PostgresConnector)
    connector.logger = MagicMock()
    connector.station_name = 'glglz'
    connector.station_id = stations['glglz']
    connector.plays = []
    connector.created_stations = []
    cursor = MagicMock()
    state = {'rows': []}

    def execute(sql, params):
        if sql.startswith('SELECT id FROM stations'):
            state['rows'] = [(stations[params[0]],)] if params[0] in stations else []
        elif sql.startswith('SELECT name FROM stations'):
            state['rows'] = [(name,) for name in params[0] if name in stations]
        elif sql.startswith('INSERT INTO stations'):
            connector.created_stations.append(params[0])
        elif 'INSERT INTO plays' in sql:
            connector.plays.append(params)

    cursor.execute.side_effect = execute
    cursor.fetchone.side_effect = lambda: state['rows'][0] if state['rows'] else None
    cursor.fetchall.side_effect = lambda: list(state['rows'])
    connector.conn = MagicMock()
    connector.conn.cursor.return_value.__enter__.return_value = cursor
    return connector


class IndexPlayTests(unittest.TestCase):
    RECORD = {'id': 'song1', 'played_at': '2026-12-19T15:36:30Z'}

    def test_unregistered_station_raises_and_stores_nothing(self):
        connector = connector_with_stations({'glglz': 1, 'kan88': 2})

        with self.assertRaises(UnknownStationError) as caught:
            connector.index_play(self.RECORD, 'kan_gimel')

        self.assertEqual(caught.exception.names, ['kan_gimel'])
        self.assertEqual(connector.plays, [])             # not filed under glglz
        self.assertEqual(connector.created_stations, [])  # and not auto-created

    def test_registered_station_keeps_its_id(self):
        connector = connector_with_stations({'glglz': 1, 'kan88': 2})

        connector.index_play(self.RECORD, 'kan88')

        self.assertEqual(connector.plays[0][1], 2)


class StartupTests(unittest.TestCase):
    def tracker_with_config(self, names):
        tracker = recognizer.RadioPlaysTracker.__new__(recognizer.RadioPlaysTracker)
        tracker.logger = MagicMock()
        tracker.config_manager = SimpleNamespace(
            get_stations=lambda: [SimpleNamespace(name=name) for name in names]
        )
        return tracker

    def test_refuses_to_start_and_names_every_missing_station(self):
        tracker = self.tracker_with_config(['glglz', 'kan_gimel', '102fm'])

        with self.assertRaises(UnknownStationError) as caught:
            tracker._require_registered_stations(connector_with_stations({'glglz': 1}))

        self.assertEqual(caught.exception.names, ['102fm', 'kan_gimel'])
        tracker.logger.critical.assert_called_once()

    def test_starts_when_every_station_is_registered(self):
        tracker = self.tracker_with_config(['glglz', 'kan88'])
        tracker._require_registered_stations(connector_with_stations({'glglz': 1, 'kan88': 2}))
        tracker.logger.critical.assert_not_called()


if __name__ == '__main__':
    unittest.main()
