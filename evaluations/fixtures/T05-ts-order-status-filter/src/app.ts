import express, { type Express } from "express";
import type { Pool } from "pg";
import { ordersRouter } from "./routes/orders.js";

export function createApp(pool: Pick<Pool, "query">): Express {
  const app = express();
  app.use(express.json());
  app.use(ordersRouter(pool));
  return app;
}
