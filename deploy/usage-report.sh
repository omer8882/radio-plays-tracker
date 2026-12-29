#!/usr/bin/env bash
#
# Show how the site was used: daily totals from the anonymous counters.
#
#   ./deploy/usage-report.sh        # last 30 days
#   ./deploy/usage-report.sh 7      # last 7 days
#
# Read-only. Page speed, countries, devices and referrers are in Cloudflare Web
# Analytics; this covers what that cannot see (song opens, searches, clicks out).
set -euo pipefail

cd "$(dirname "$0")/.."

# shellcheck source=deploy/lib.sh
source deploy/lib.sh

DAYS="${1:-30}"
[[ "$DAYS" =~ ^[1-9][0-9]{0,3}$ ]] || die "usage: usage-report.sh [days]"

load_env "${RPT_ENV_FILE:-.env}"

docker exec -i "${RPT_BACKUP_PG_CONTAINER:-mahushma-postgres}" \
  psql -U "${POSTGRES_USER:-postgres}" -d "${POSTGRES_DB:-radio_plays}" -v days="$DAYS" <<'SQL'
\set since '((now() AT TIME ZONE \'Asia/Jerusalem\')::date - :days)'
\echo Totals
SELECT event, label, sum(count) AS total, round(sum(count)::numeric / :days, 1) AS per_day
FROM usage_daily WHERE day > :since
GROUP BY event, label ORDER BY event, total DESC;
\echo By day
SELECT day,
       coalesce(sum(count) FILTER (WHERE event = 'page_view'), 0) AS page_views,
       coalesce(sum(count) FILTER (WHERE event = 'song_open'), 0) AS song_opens,
       coalesce(sum(count) FILTER (WHERE event IN ('search_select', 'time_search')), 0) AS searches,
       coalesce(sum(count) FILTER (WHERE event = 'outbound'), 0) AS streaming_clicks
FROM usage_daily WHERE day > :since
GROUP BY day ORDER BY day DESC;
SQL
