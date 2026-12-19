# Radio Recognizer

## Setup

1. Copy the template configuration file:
   ```bash
   cp config.template.json config.json
   ```

2. Edit `config.json` and fill in your actual credentials:
   - Spotify API credentials (client_id, client_secret)
   - PostgreSQL password
   
3. Install dependencies:
   ```bash
   pip install -r requirements.txt
   ```

4. Run the recognizer:
   ```bash
   python recognizer.py
   ```

## Configuration

- `config.json` - Your local configuration with secrets (NOT committed to git)
- `config.template.json` - Template showing the schema (committed to git)

### Configuration Fields

- **spotify.client_id**: Your Spotify API client ID
- **spotify.client_secret**: Your Spotify API client secret
- **spotify.access_token**: Auto-generated, leave empty initially
- **postgres**: Database connection settings
- **stations**: Array of radio stations to monitor
  - **name**: Station identifier (must match database)
  - **stream_url**: Radio stream URL
  - **last_song_recorded**: Track ID of last recorded song (auto-updated)
  - **live_intro**: Optional delay in seconds for live streams

### Adding a station

Stations are registered by hand; the worker never creates one. Do all three:

1. Add it to `config.json` and `config.template.json`.
2. Register it in the database, and in `backend/dotnet-server/scripts/init-db.sql`
   for fresh installs:
   `INSERT INTO stations (name, display_name) VALUES ('<name>', '<Display Name>');`
3. Add it to `frontend/radio-plays/src/constants/stations.js`.

If step 2 is missed, the worker refuses to start and its log names the
missing station. (It used to file such plays under glglz instead.)

## Environment Variables (Alternative)

You can also use environment variables instead of `config.json`:

```bash
export SPOTIFY_CLIENT_ID="your_client_id"
export SPOTIFY_CLIENT_SECRET="your_client_secret"
export POSTGRES_PASSWORD="your_password"
```
