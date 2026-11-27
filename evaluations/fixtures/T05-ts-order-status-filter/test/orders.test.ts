import { afterAll, beforeAll, describe, expect, it } from "vitest";
import { createTestPool, startApp } from "./testDb.js";

type OrderDto = { id: number; customerId: string; status: string; totalCents: number };

describe("GET /orders", () => {
  let app: Awaited<ReturnType<typeof startApp>>;

  beforeAll(async () => {
    app = await startApp(createTestPool());
  });

  afterAll(async () => {
    await app.close();
  });

  it("returns every order of the customer", async () => {
    const response = await fetch(`${app.baseUrl}/orders?customerId=c-1`);

    expect(response.status).toBe(200);
    const orders = (await response.json()) as OrderDto[];
    expect(orders.map((o) => o.id).sort()).toEqual([1, 2, 3, 4, 5]);
  });

  it("does not return orders of other customers", async () => {
    const response = await fetch(`${app.baseUrl}/orders?customerId=c-2`);

    const orders = (await response.json()) as OrderDto[];
    expect(orders).toEqual([
      expect.objectContaining({ id: 6, customerId: "c-2", status: "paid", totalCents: 2500 }),
    ]);
  });

  it("requires customerId", async () => {
    const response = await fetch(`${app.baseUrl}/orders`);

    expect(response.status).toBe(400);
  });
});
