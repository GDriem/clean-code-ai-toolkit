import type { Customer } from "../api/customer";

type CustomerCardProps = {
  customer: Customer;
};

export function CustomerCard({ customer }: CustomerCardProps) {
  return (
    <article aria-label="Customer details">
      <h2>{customer.name}</h2>
      <p>
        <a href={`mailto:${customer.email}`}>{customer.email}</a>
      </p>
    </article>
  );
}
