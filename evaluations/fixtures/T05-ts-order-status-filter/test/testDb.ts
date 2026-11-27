import type { AddressInfo } from "node:net";
import type { Server } from "node:http";
import { newDb } from "pg-mem";
import type { Pool } from "pg";
import { createApp } from "../src/app.js";

/** In-memory PostgreSQL (pg-mem) seeded with a few orders. */
export function createTestPool(): Pool {
  const db = newDb();
  db.public.none(`
    CREATE TABLE orders (
      id integer PRIMARY KEY,
      customer_id text NOT NULL,
      status text NOT NULL,
      total_cents integer NOT NULL,
      created_at timestamptz NOT NULL
    );
    INSERT INTO orders VALUES
      (1, 'c-1', 'pending',   1500, '2026-01-01T10:00:00Z'),
      (2, 'c-1', 'paid',      4200, '2026-01-02T10:00:00Z'),
      (3, 'c-1', 'shipped',   999,  '2026-01-03T10:00:00Z'),
      (4, 'c-1', 'cancelled', 300,  '2026-01-04T10:00:00Z'),
      (5, 'c-1', 'paid',      7000, '2026-01-05T10:00:00Z'),
      (6, 'c-2', 'paid',      2500, '2026-01-06T10:00:00Z');
  `);
  const { Pool: MemPool } = db.adapters.createPg() as { Pool: new () => Pool };
  return new MemPool();
}

/** Starts the app on a random local port and returns its base URL. */
export async function startApp(pool: Pool): Promise<{ baseUrl: string; close: () => Promise<void> }> {
  const server: Server = await new Promise((resolve) => {
    const s = createApp(pool).listen(0, () => resolve(s));
  });
  const { port } = server.address() as AddressInfo;
  return {
    baseUrl: `http://127.0.0.1:${port}`,
    close: () => new Promise((resolve, reject) => server.close((err) => (err ? reject(err) : resolve()))),
  };
}
