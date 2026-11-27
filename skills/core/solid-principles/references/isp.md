# Interface Segregation Principle (ISP)

## Intent

Clients should not be forced to depend on operations they do not use. Shape contracts around
**what each client needs**, so changes to unrelated operations do not ripple to them, and
implementers do not have to stub out methods they cannot support.

"Interface" here means any contract: an explicit interface, an abstract class, a module's public
surface, an API endpoint, or a function parameter type.

## When to apply

- Implementers leave methods empty or throw `NotSupported` (often also an LSP violation).
- Different clients use disjoint subsets of a wide contract (e.g. reporting reads, the importer
  writes, the admin deletes).
- Changes to one group of operations force recompilation/redeploy/retesting of unrelated clients.
- Test doubles must implement a dozen methods to test one behavior.

## When not to apply

- The contract is small and cohesive, and all clients use most of it.
- Splitting would produce many one-method interfaces that are always used together — more names,
  no benefit.
- There is a single client and a single implementation; consider whether an interface is needed at
  all (see DIP).
- Language features already solve it (structural typing in TypeScript lets a function accept
  `Pick<Repo, "get">` or a minimal shape without a new named interface).

## Frequent violations

- "Fat" repository/service interfaces with 20+ methods used partially by each consumer.
- Base classes forcing subclasses to implement hooks they do not need.
- Functions that take a whole large object when they need two fields (couples them to the whole).

## Incorrect example

```csharp
public interface IDocumentStore
{
    Document Get(Guid id);
    IReadOnlyList<Document> Search(string query);
    void Save(Document doc);
    void Delete(Guid id);
    void Reindex();
    Stream Export(ExportFormat format);
}

// The report generator only reads, yet depends on (and must be tested with) all six operations.
public class MonthlyReport(IDocumentStore store) { /* uses Search only */ }
```

## Correct example

```csharp
public interface IDocumentSearch { IReadOnlyList<Document> Search(string query); }
public interface IDocumentWriter { void Save(Document doc); void Delete(Guid id); }

public class DocumentStore : IDocumentSearch, IDocumentWriter { /* one implementation */ }
public class MonthlyReport(IDocumentSearch search) { /* depends only on what it uses */ }
```

```python
# Python: depend on a minimal structural protocol, not the full class
from typing import Protocol

class DocumentSearch(Protocol):
    def search(self, query: str) -> list["Document"]: ...

def monthly_report(search: DocumentSearch) -> "Report": ...
```

## Trade-offs

- **Gain:** narrower coupling, simpler test doubles, safer changes.
- **Cost:** more named contracts to discover; risk of fragmentation.
- Group operations by **client need** (role), not mechanically one method per interface.

## Overengineering risks

- One interface per method by default.
- Creating role interfaces for a class that has only one client.
- Splitting interfaces of third-party SDKs instead of wrapping them once at the boundary.

## Review criteria

- Does every client use most of the contract it depends on?
- Do implementers stub or throw for any member?
- Do test doubles implement members irrelevant to the test?
- If a split is proposed: are the resulting contracts each used by a real client today?
