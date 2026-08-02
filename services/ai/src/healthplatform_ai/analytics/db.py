"""Read-only Postgres access for analytics (replica preferred)."""

from __future__ import annotations

import os
from collections.abc import AsyncIterator
from contextlib import asynccontextmanager
from typing import Any

import asyncpg

_pool: asyncpg.Pool | None = None


def database_url() -> str | None:
    url = os.environ.get("ANALYTICS_DATABASE_URL") or os.environ.get("DATABASE_URL")
    return url.strip() if url and url.strip() else None


async def get_pool() -> asyncpg.Pool:
    global _pool
    url = database_url()
    if not url:
        raise RuntimeError(
            "ANALYTICS_DATABASE_URL or DATABASE_URL is required for analytics queries."
        )
    if _pool is None:
        _pool = await asyncpg.create_pool(
            dsn=url,
            min_size=1,
            max_size=5,
            command_timeout=30,
            server_settings={"default_transaction_read_only": "on"},
        )
    return _pool


async def close_pool() -> None:
    global _pool
    if _pool is not None:
        await _pool.close()
        _pool = None


@asynccontextmanager
async def acquire_connection() -> AsyncIterator[asyncpg.Connection]:
    pool = await get_pool()
    async with pool.acquire() as connection:
        yield connection


async def fetch(query: str, *args: Any) -> list[asyncpg.Record]:
    async with acquire_connection() as connection:
        return await connection.fetch(query, *args)
