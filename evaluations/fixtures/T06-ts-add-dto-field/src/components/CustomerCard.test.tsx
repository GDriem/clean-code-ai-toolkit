import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import type { Customer } from "../api/customer";
import { CustomerCard } from "./CustomerCard";

const customer: Customer = { id: "c-1", name: "Ada Lovelace", email: "ada@example.com" };

describe("CustomerCard", () => {
  it("shows the customer's name", () => {
    render(<CustomerCard customer={customer} />);

    expect(screen.getByRole("heading", { name: "Ada Lovelace" })).toBeTruthy();
  });

  it("shows the customer's email as a mailto link", () => {
    render(<CustomerCard customer={customer} />);

    const link = screen.getByRole("link", { name: "ada@example.com" });
    expect(link.getAttribute("href")).toBe("mailto:ada@example.com");
  });
});
