# LibraryLending — Learning Plan

## Purpose

A small, from-scratch .NET project to build real working knowledge of:
- .NET Core / ASP.NET Core fundamentals (the user is a complete beginner here)
- MediatR (in-process mediator, pipeline behaviors)
- CQRS (command/query separation)
- DDD (entities, value objects, aggregates, invariants, domain events)
- Wolverine (deferred — planned as a v2 phase, swapping in for MediatR once the CQRS/MediatR fundamentals are solid)

Domain: a **Library Lending System**. Chosen over plain CRUD because it has natural
business rules (a book can't be checked out twice) that make DDD/CQRS necessary
rather than decorative.

## Ground rules for how we work

- **The user drives Visual Studio.** Claude gives step-by-step instructions
  (exact menu paths, exact things to type/click) and explains *why* each step
  matters. The user performs the action in the IDE and reports back
  (screenshot, pasted output, or "done") before we move to the next step.
- **No silent file scaffolding by Claude for app code.** Setup is done through
  the Visual Studio UI, guided step by step, not generated directly by the
  agent — the point is to learn the IDE and the "why" behind each step, not
  just to end up with working files.
- **Fresh start.** The pre-existing empty `Domain.csproj` / `Domain.slnx` will
  be deleted and the whole solution rebuilt from scratch via Visual Studio in
  M0, so the very first step (creating a solution) is part of the learning.
- **Comments:** moderate — explain WHY a non-obvious DDD/CQRS decision was
  made where it isn't obvious from the code (e.g. why a rule lives on the
  entity instead of the handler). Not a full tutorial-in-comments.
- **Git:** initialized in M0 with a standard .NET `.gitignore`. Aim for one
  commit per completed milestone as a checkpoint/rollback point.
- **Tests:** out of scope for v1. Planned as a future milestone (M6+) once the
  app works end-to-end.

## Decisions log

| Decision | Choice | Why |
|---|---|---|
| Mediator library | MediatR only for v1 | Most-documented, beginner-friendly; Wolverine swap is a planned v2 exercise once MediatR/CQRS is solid |
| Solution shape | 4-layer Clean Architecture (separate .csproj per layer) | Standard DDD/CQRS teaching structure; project references make layer boundaries real, not just folders |
| Persistence | SQLite via EF Core | Zero setup (file-based), full migrations experience |
| Domain scope (v1) | Minimal: Book, Member, Loan; checkout/return only | Enough to need DDD/CQRS without drowning a beginner in edge cases |
| API style | Controllers (`[ApiController]`) | More tutorials/reference material available than minimal APIs |
| Validation | FluentValidation + MediatR `IPipelineBehavior` | Classic, widely-taught MediatR pipeline pattern |
| Testing | None in v1 | Keep moving parts down while learning the architecture first |
| Comment density | Moderate — explain non-obvious DDD/CQRS "why" | Avoid clutter, but still teach at the decision points that matter |
| Guidance mode | User performs actions in VS; Claude instructs + explains | The IDE itself is part of what's being learned |
| Existing project | Delete `Domain.csproj`/`Domain.slnx`, rebuild from scratch | Never actually created through VS by the user; recreating teaches the real flow |
| Naming | `LibraryLending.slnx` + `LibraryLending.{Domain,Application,Infrastructure,Api}` | Standard namespace-prefixed multi-project convention |
| Git | `git init` + `.gitignore` in M0, commit per milestone | Checkpointing and standard practice |

## Milestones

### M0 — Solution setup (Visual Studio + Git)
- Delete existing `Domain.csproj` / `Domain.slnx`
- Create new solution `LibraryLending.slnx` via Visual Studio
- Add 4 class library / web API projects: `LibraryLending.Domain`,
  `LibraryLending.Application`, `LibraryLending.Infrastructure`,
  `LibraryLending.Api`
- Wire project references: Api → Application, Infrastructure → Application;
  Application → Domain; Infrastructure → Domain
- `git init`, add `.gitignore`, first commit
- **Learning focus:** what a .sln/.slnx is, project references vs NuGet
  references, why dependencies only point inward (Domain has zero references)

### M1 — Domain model
- `Book` entity, `Member` entity, `Loan` entity
- Value object(s) as needed (e.g. `ISBN`)
- Invariant: `Book.CheckOut()` throws/rejects if already on loan
- A domain event (e.g. `BookCheckedOutEvent`) raised on checkout
- **Learning focus:** entities vs value objects, where invariants should live,
  what a domain event is and why it's raised from the aggregate

### M2 — Application layer (MediatR, CQRS)
- Install MediatR
- Commands: `CheckOutBookCommand`, `ReturnBookCommand`, `RegisterMemberCommand`
- Queries: `GetOverdueLoansQuery`, `GetMemberLoansQuery`
- Handlers for each, calling into Domain
- **Learning focus:** command vs query separation, why handlers stay thin and
  delegate business rules to the domain layer

### M3 — Validation pipeline behavior
- Install FluentValidation
- One validator per command
- `IPipelineBehavior<TRequest, TResponse>` that runs validators automatically
  before a handler executes
- **Learning focus:** the MediatR pipeline/middleware concept, cross-cutting
  concerns without touching every handler

### M4 — Infrastructure (EF Core + SQLite)
- Install EF Core + SQLite provider
- `DbContext`, entity configurations
- Repository implementations for Domain repository interfaces
- First migration, create the SQLite file
- **Learning focus:** how EF Core maps entities, migrations workflow, keeping
  persistence details out of the Domain layer

### M5 — API layer + manual end-to-end test
- Controllers exposing endpoints that dispatch to MediatR (`ISender`)
- Swagger/OpenAPI enabled
- Manually exercise checkout/return flow via Swagger UI or Postman
- **Learning focus:** how a request flows Controller → MediatR → Handler →
  Domain → Infrastructure → DB and back

### Future (not v1)
- M6: Unit tests for Domain invariants (xUnit)
- M7: Swap MediatR for Wolverine, compare
- Possible: loan limits, overdue fines, reservations (deferred domain
  complexity)

## Current status

**M0, M1, and M2 complete.** M0: `LibraryLending.slnx` created with 4 projects
(`LibraryLending.Domain/Application/Infrastructure/Api`), project references
wired inward (Api → Application, Infrastructure; Application/Infrastructure →
Domain; Domain → nothing), template files removed, git initialized with
`.gitignore`, `master`/`development` branches created (push pending - see
note below). M1: `Book`, `Member`, `Loan` entities added in
`LibraryLending.Domain/Entities`; `Isbn` value object in
`LibraryLending.Domain/ValueObjects` (validates length, immutable, private
constructor + `Create` factory); `Book.CheckOut()`/`Return()` enforce the
"can't check out twice" invariant via private setters; `Loan.Create` factory
computes due date and enforces creation-time validity; `BookCheckedOutEvent`
in `LibraryLending.Domain/Events` raised from `Book.CheckOut()`. M2: MediatR
installed in `Application`/`Api`, registered in `Program.cs` via
`ApplicationAssemblyMarker`; repository interfaces (`IBookRepository`,
`IMemberRepository`, `ILoanRepository`, `IUnitOfWork`) defined in
`LibraryLending.Domain/Repositories` as ports for M4's EF Core
implementations; commands `CheckOutBookCommand`, `ReturnBookCommand`,
`RegisterMemberCommand` and queries `GetMemberLoansQuery`,
`GetOverdueLoansQuery` added under `LibraryLending.Application/Commands` and
`/Queries`, each with a thin handler delegating invariants to the domain
entities. Note: handlers can't execute end-to-end yet since no concrete
repository implementations are registered in DI - that lands in M4. Next
action is M3: FluentValidation + MediatR pipeline behavior.

**Outstanding:** local commits are ahead of `origin` on both `master` and
`development` - a `git push` failed with a 403 (repo authenticated as
`econ-dev-avishka`, which lacks write access to
`avishkakavindu/library-lending`). Needs credential fix before next push.
