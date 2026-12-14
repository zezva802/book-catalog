# Book Catalog Platform — Design Note

*Living document. Weeks 2–3.*

## What it is
- REST API for a library catalog: books, authors, physical copies, users, lending.
- Books: CRUD + paged, filtered list. Lending: borrow, return, history.
- SQL Server via EF Core, schema from migrations, runs with one `docker compose up`.
- Validation, logging, one error format (ProblemDetails), Swagger (Development only).

## Structure
| Project | Job |
|---|---|
| Api | HTTP ↔ use cases: routes, DTOs, request validation, status codes, error handler |
| Application | Use cases (services), business rules, repository interfaces, application exceptions |
| Domain | Entities (`Book`, `Author`, `BookAuthor`, `Copy`, `User`, `Loan`). References nothing |
| Infrastructure | EF Core: `DbContext`, entity configurations, migrations, repositories |

- Dependencies point inward: Api → Application → Domain; Infrastructure → Application.
- Projects, not folders → compiler enforces direction, cycles are build errors.
- `Program.cs` = only place that knows concrete types.

## Data model
```
Book >──< Author        (via BookAuthor: BookId, AuthorId, Position)
Book 1──< Copy 1──< Loan >──1 User
```
- **Book ↔ Author M:N** — co-written books exist (D1). Explicit `BookAuthor` with `Position`, because author order matters (D1b).
- **Zero authors allowed** — anonymous works exist (D4).
- **Copy** — a library owns several copies of one title; loans are per copy (L1).
- **Loan** — `ReturnedAt` null = active. Never deleted → history is just all loan rows.
- **Only the FK side has navigations** (`Loan.Copy`, `Copy.Book`, …); no `Book.Copies`/`User.Loans` → nothing needed them.

### Integrity in the database, not only in C#
| Rule | Enforced by |
|---|---|
| Links point at real rows | FKs |
| Author linked to a book once | PK `(BookId, AuthorId)` |
| One author per position | unique `(BookId, Position)` |
| One **active** loan per copy | unique filtered index `IX_Loans_CopyId_Active` (`WHERE ReturnedAt IS NULL`) |
| Email unique (case-insensitive via CI collation) | unique index `IX_Users_Email` |
| Title not empty, year ≥ −3500, author name ≥ 2, returned ≥ borrowed | CHECK constraints |

### Delete rules
- Book → BookAuthor **Cascade** — links mean nothing without the book.
- Author → BookAuthor **Restrict** — deleting an author would silently leave books with gaps or no authors.
- Book → Copy, Copy → Loan, User → Loan **Restrict** — loans are history; nothing deletes it by accident.

### Indexes
- EF adds an index per FK unless an existing index **starts with** that column. `BookAuthors` PK `(AuthorId, BookId)` covers `AuthorId`, unique `(BookId, Position)` covers `BookId` → no extra indexes.
- `Loans.CopyId` has **two** indexes, both named: plain (history, FK checks) + filtered unique (the rule). Unnamed, EF merged them into one filtered index → history queries would scan. Found by reading the migration.

## Data access abstraction
- One repository interface per aggregate (`IBookRepository`, `IAuthorRepository`, `ICopyRepository`, `IUserRepository`, `ILoanRepository`), defined in Application, implemented with EF in Infrastructure.
- Hides: EF, SQL, SQL Server error numbers, transactions, how relations are loaded.
- Contract: missing row → `null` / `false`; known database rejections → application exceptions (see Errors); reads return fully loaded objects (books with authors).
- Reads `AsNoTracking`; reads go through one place (`BooksWithAuthors`) so "how a book is loaded" is defined once.
- No `IQueryable` leaves a repository → filtering, paging, counting always run in SQL.
- Against it: `DbContext` already is a repository/unit of work → duplication. Kept: storage stayed swappable (proved in week 3) + DB-free unit tests.

## Validation rules
- **Title** — required, 1–200.
- **AuthorIds** — optional (default `[]`), no duplicates, all > 0 (request); must exist (service → 400). List order = `Position`.
- **Year** — optional, negative = BCE, min −3500, max next year (`TimeProvider`).
- **Author name** — required, 2–200, not only whitespace.
- **User** — name 2–200; email valid format, ≤ 200 (request limits match column limits → too-long input is a 400, not a SQL error).
- **Loan** — `copyId`, `userId` ≥ 1; both must exist (service → 400).
- Fixed limits = attributes; logic rules = `IValidatableObject.Validate`; rules needing the database = service.
- List request: page ≥ 1, pageSize 1–100, yearFrom ≤ yearTo.

## HTTP behaviour
| Endpoint | Responses |
|---|---|
| `GET /api/books` | 200, 400 |
| `GET /api/books/{id}` | 200, 404 |
| `POST /api/books` | 201 + `Location`, 400 (incl. unknown author ids) |
| `PUT /api/books/{id}` | 200, 400, 404 |
| `DELETE /api/books/{id}` | 204, 409 (book has copies) |
| `POST /api/authors` · `GET /api/authors/{id}` | 201, 400 · 200, 404 |
| `POST /api/users` · `GET /api/users/{id}` | 201, 400, 409 (email taken) · 200, 404 |
| `GET/POST /api/books/{bookId}/copies` | 200 / 201, 404 (no such book) |
| `POST /api/loans` | 201, 400 (unknown copy/user), 409 (copy already borrowed) |
| `GET /api/loans/{id}` | 200, 404 |
| `POST /api/loans/{id}/return` | 200, 404, 409 (already returned) |
| `GET /api/users/{id}/loans` · `GET /api/copies/{id}/loans` | 200 (newest first), 404 |

- 404 for "no such parent", `[]` for "exists, nothing in it".
- DELETE book idempotent → 204 even if it didn't exist.
- PUT = full replacement incl. authors; id from route only.
- 400 vs 409: 400 = the request is wrong; 409 = the request is fine but conflicts with current data.
- Responses are built from **what was saved** (re-read), never from the request-built entity.

## Decisions
### Week 2 (still valid)
- **Async interfaces + `CancellationToken` last** — every repository call is real I/O now.
- **Service layer** — use cases, rules, business logging, no HTTP.
- **DTOs in Api, manual mapping** — no over-posting, JSON decoupled from entities.
- **Pagination** — offset (page + size), sort Title then Id, filter → count → sort → skip/take — now all in SQL.
- **`TimeProvider`** — "next year" rule, `BorrowedAt`, `ReturnedAt` all testable with a frozen clock; one clock instead of app + DB clocks.
- **Logging** — message templates; business events at Information; client errors at Information; unexpected errors logged once at Error.
- **Swagger Development only**; no HTTPS redirection (proxy handles HTTPS).

### Week 3
- **Database: SQL Server** — the .NET roles I target (Tbilisi banks) list MS SQL Server; I already know PostgreSQL, so this adds a skill.
- **D1 — Book–Author M:N** — co-written books. Cost: `authors` is a list in the API (breaking change); list query joins a collection.
- **D1b — explicit `BookAuthor` + `Position`** — only an explicit entity can store order. Cost: no `book.Authors` shortcut; positions maintained on create/update.
- **D2 — authors referenced by id** — names create duplicates (spelling variants, shared names). Cost: new author = two calls; unknown ids must be handled.
- **D3 — wiped existing author strings** — test data, reseeded by script. Cost: no practice of a data-preserving migration.
- **D4 — zero authors allowed** — anonymous works. Cost: every consumer handles an empty list; no "at least one author" rule.
- **L1 — copies** — real libraries own several copies. Cost: extra table/endpoint; "is the book available?" = "is any copy free?".
- **Response for author = `{id, name}`** — client needs ids to send `authorIds` back.
- **Expected failures = exceptions with a kind** — `AppException(ErrorKind.Validation | Conflict, field?)`. Application says *what* went wrong, Api maps it to HTTP (400 / 409). One handler branch for all; a new error = one new class, handler unchanged. "Not found" stays `null` → 404.
- **Database rejections translated in repositories** — SQL error numbers (2601/2627 unique, 547 FK) are caught in Infrastructure and rethrown as application exceptions; services never see SQL.
- **Lifetimes** — `DbContext`, repositories, services Scoped (one change tracker per request). `TimeProvider` Singleton.
- **M1 — migrations as a separate job** — EF migration bundle in its own container, runs before the API. Migrating is a deployment step, not app behaviour; migrating at startup races between instances, needs schema rights in the app, and crash-loops on failure. Cost: extra Dockerfile stage + Compose service; API can't start until the job succeeds.

## Concurrency and transactions
- **Create book + links** — one `SaveChanges` = one transaction → never a book without its links.
- **Update book + authors** — `ExecuteUpdate` + `ExecuteDelete` + insert are separate statements → explicit transaction. Without it: old links deleted, insert fails, book left with no authors. Delete-then-insert also avoids a unique `(BookId, Position)` clash when reordering.
- **Borrow** — no "is it available?" check in C#; insert and let `IX_Loans_CopyId_Active` decide. Two concurrent borrows of one copy: exactly one insert succeeds, the other gets 2601 → 409. No gap between check and insert.
- **Return** — one `UPDATE … WHERE Id = @id AND ReturnedAt IS NULL`. Two concurrent returns: the first matches, the second updates 0 rows → 409. No transaction needed (single statement).
- **Duplicate email** — insert and translate 2601 → 409, instead of check-then-insert.
- **Unknown author/copy/user ids** — checked in the service for a clear 400; the FK still guarantees it if a row disappears between check and insert (rare 500).

## Docker
- `docker compose up` on a clean machine: SQL Server → migration job → API on `localhost:8080`.
- `.env` (gitignored) holds the SA password; `.env.example` is committed. Nothing secret in the image or the repo.

### Dockerfile
| Line(s) | Why |
|---|---|
| `FROM sdk:10.0 AS build` | Compiler + tools; a temporary workshop, never shipped |
| `COPY *.csproj` (4 projects) → `RUN dotnet restore` | Dependencies change rarely → this layer stays cached; code edits don't re-download packages |
| `COPY src/ src/` → `RUN dotnet publish -c Release -o /app --no-restore` | Code changes often → only these layers rebuild. Publish = Release build + every dependency in one folder |
| `FROM build AS migrator-build` → `dotnet tool restore` → `ef migrations bundle` | Packs all migrations into one executable. Fake connection string at build time: EF boots the app host to find the `DbContext`; it never connects here |
| `FROM aspnet:10.0 AS migrator` → `COPY efbundle` | Small runtime image that only applies migrations |
| `FROM aspnet:10.0 AS runtime` → `COPY --from=build /app .` | Small runtime image: only published output, no SDK, no source |
| `USER $APP_UID` | Non-root inside the container |
| `EXPOSE 8080` | Documents the port .NET images listen on (`ASPNETCORE_HTTP_PORTS`) |
| `ENTRYPOINT ["dotnet", "BookCatalog.Api.dll"]` | Start command |

- `runtime` is the last stage → plain `docker build .` builds the API; Compose picks stages with `target:`.
- `.dockerignore`: `bin`, `obj`, `.git`, `tests` → small, clean build context.

### Compose
- `db` — healthcheck (`SELECT 1`) so "started" means "ready"; data in volume `db-data` (survives container removal; `down -v` deletes it); no published port.
- `migrate` — runs `efbundle` once; `depends_on: db healthy`.
- `api` — `depends_on: migrate completed successfully`; port `8080:8080`.
- Connection string from env var `ConnectionStrings__BookCatalog` (`__` = nested config section).
- `Server=db,1433` — every container has its own `localhost`; services reach each other by service name on Compose's network.

## Testing
- Application.Tests: `BookService` (incl. unknown authors → throws, nothing saved), `PagedResult`.
- Api.Tests: `BookRequest` (incl. duplicate / non-positive author ids), `BookListRequest`, mappings (incl. authors sorted by `Position`, ids → `Position`).
- Week 2 tests still pass and still don't touch a database (services mocked).
- In-memory repository and its tests deleted with the swap → Infrastructure.Tests is empty.
- Coverage: **TODO — rerun and record**. Dropped because the in-memory repo tests went and the new services/repositories are untested.
- Bugs below were invisible to unit tests (EF loading, routing) → week 4 integration tests.

## Bugs found
- **500 after commit (create and update)** — response mapped from the request-built `Book`; its `BookAuthor.Author` navigations were never loaded → `NullReferenceException` *after* the data was committed. Client saw "failed" for something that succeeded; a retry would duplicate it. Fix: eager loading (`Include`/`ThenInclude`) + respond with what was saved (re-read).
- **`CreatedAtAction` → 500** — action named `GetByIdAsync`; MVC strips `Async` from action names, so `nameof()` didn't match. Renamed to `Get`.
- **Stale reads risk** — `ExecuteUpdate` bypasses the change tracker; tracked copies of the row keep old values → reads that follow use `AsNoTracking`.

## Where performance breaks first
At 10 million books, `GET /api/books` dies first:
- `Contains` → `LIKE '%text%'`. A leading `%` can't use an index → every title/author search scans the table (author search also joins BookAuthors + Authors per book).
- `COUNT(*)` runs on every request over all matches.
- Sort by `Title` has no index → SQL Server sorts all matches before paging.
- `OFFSET` on deep pages reads and throws away every skipped row.
- Fixes, in order: index on `Title` (sort + prefix search), full-text index for "contains", keyset pagination, estimated or cached counts.
- Next: loan history isn't paginated and grows without limit.

## Painful to change
### From week 1 (week 2)
- Hardest: dependency inversion. One project, no business layer → ownership of the storage interface never decided.
- Entity = API contract → DTOs touched controller, validation, entity.
- Sync storage interface → every signature changed.
- Lesson: one thing doing several jobs. Since splitting, each change touches one layer.

### Storage swap (week 2 → 3)
- In-memory → EF: **one new repository class + 2 registration lines**. Services, controllers, DTOs untouched; week 2 tests unchanged. The abstraction did its job.
- What changed a lot was **new domain**, not storage: authors broke the API contract (`author` → `authorIds` / `authors`), DTOs, mappings, tests. That's a model change, and no storage abstraction hides those.
- `ExecuteUpdate` can't update related rows → update moved from one statement to a transaction; the abstraction kept that inside the repository.
- Lesson: the abstraction protects against *how* data is stored, not against *what* the data is.

## Known limitations
- API connects as `sa`. With M1, it could use a login with no schema rights — next step.
- New services (authors, users, copies, loans) and all EF repositories have no tests yet.
- Infrastructure.Tests empty until week 4.
- `Contains` search and deep offset pages scan (see performance).
- Loan history not paginated.
- Offset drift between pages.
- Delete endpoints only for books.
- Template comments left in `Program.cs`.
