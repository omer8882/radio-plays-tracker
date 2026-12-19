FROM python:3.11-slim AS base

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends ffmpeg \
    && rm -rf /var/lib/apt/lists/*

COPY requirements.txt ./
RUN pip install --no-cache-dir -r requirements.txt

COPY . .

# The worker touches this file after each station it processes successfully,
# and exits by itself after WORKER_STALL_SECONDS without one (see watchdog.py)
# so `restart: unless-stopped` recovers it. The healthcheck only makes the
# state visible in `docker ps`: Docker does not restart unhealthy containers.
ENV WORKER_HEARTBEAT_PATH=/tmp/recognizer.heartbeat
HEALTHCHECK --interval=1m --timeout=10s --start-period=10m --retries=3 \
    CMD python -c "import os,sys,time; sys.exit(time.time() - os.path.getmtime(os.environ['WORKER_HEARTBEAT_PATH']) > 900)"

CMD ["python", "recognizer.py"]
