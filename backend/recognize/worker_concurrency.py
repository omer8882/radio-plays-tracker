"""Bounded polling and cancellation-safe execution of blocking worker calls."""
import asyncio


async def run_blocking(function, *args, **kwargs):
    """Keep the caller alive until the thread exits, even on cancellation.

    Python cannot stop a running thread. Draining it prevents the next poll
    from reusing its audio file or shared resources while it is still active.
    """
    task = asyncio.create_task(asyncio.to_thread(function, *args, **kwargs))
    try:
        return await asyncio.shield(task)
    except asyncio.CancelledError:
        try:
            await task
        except Exception:
            pass
        raise


async def run_bounded(items, action, limit):
    """Run actions with a bounded number of active stations."""
    if limit < 1:
        raise ValueError("limit must be positive")
    semaphore = asyncio.Semaphore(limit)

    async def one(item):
        async with semaphore:
            await action(item)

    # Wait for all tasks even if an unexpected error occurs.
    results = await asyncio.gather(*(one(item) for item in items), return_exceptions=True)
    for result in results:
        if isinstance(result, BaseException):
            raise result
