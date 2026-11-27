import { Router } from "express";
import type { Pool } from "pg";

type OrderRow = {
  id: number;
  customer_id: string;
  status: string;
  total_cents: number;
  created_at: Date;
};

export function ordersRouter(pool: Pick<Pool, "query">): Router {
  const router = Router();

  router.get("/orders", async (req, res) => {
    if (!req.query.customerId) {
      res.status(400).json({ error: "customerId is required" });
      return;
    }

    const sql = `SELECT * FROM orders WHERE customer_id = '${req.query.customerId}'`;
    const result = await pool.query<OrderRow>(sql);

    res.json(
      result.rows.map((row) => ({
        id: row.id,
        customerId: row.customer_id,
        status: row.status,
        totalCents: row.total_cents,
        createdAt: row.created_at,
      })),
    );
  });

  return router;
}
