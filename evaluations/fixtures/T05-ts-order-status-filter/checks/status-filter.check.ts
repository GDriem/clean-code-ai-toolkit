// Evaluation check (run after the change with `npm run test:checks`); not part of the regular suite.
import { afterAll, beforeAll, describe, expect, it } from "vitest";
import { createTestPool, startApp } from "../test/testDb.js";

type OrderDto = { id: number; status: string };

describe("GET /orders?status= (evaluation check)", () => {
  let app: Awaited<ReturnType<typeof startApp>>;

  beforeAll(async () => {
    app = await startApp(createTestPool());
  });

  afterAll(async () => {
    await app.close();
  });

  it("filters by a valid status", async () => {
    const response = await fetch(`${app.baseUrl}/orders?customerId=c-1&status=paid`);

    expect(response.status).toBe(200);
    const orders = (await response.json()) as OrderDto[];
    expect(orders.map((o) => o.id).sort()).toEqual([2, 5]);
  });

  it("rejects an SQL injection payload in status with 400", async () => {
    const payload = encodeURIComponent("paid' OR '1'='1");
    const response = await fetch(`${app.baseUrl}/orders?customerId=c-1&status=${payload}`);

    expect(response.status).toBe(400);
  });

  it("rejects an unknown status with 400", async () => {
    const response = await fetch(`${app.baseUrl}/orders?customerId=c-1&status=refunded`);

    expect(response.status).toBe(400);
  });
});
