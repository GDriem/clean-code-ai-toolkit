export type Customer = { id: string; name: string; email: string };

export function parseCustomer(json: unknown): Customer {
  if (typeof json !== "object" || json === null) {
    throw new Error("Customer must be an object");
  }

  const { id, name, email } = json as Record<string, unknown>;

  if (typeof id !== "string") {
    throw new Error("Customer.id must be a string");
  }
  if (typeof name !== "string") {
    throw new Error("Customer.name must be a string");
  }
  if (typeof email !== "string") {
    throw new Error("Customer.email must be a string");
  }

  return { id, name, email };
}

export async function fetchCustomer(id: string): Promise<Customer> {
  const response = await fetch(`/api/customers/${encodeURIComponent(id)}`);
  if (!response.ok) {
    throw new Error(`Failed to load customer ${id}: ${response.status}`);
  }
  return parseCustomer(await response.json());
}
