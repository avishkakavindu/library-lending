# CLAUDE.md

## What this project is

A learning project for a complete .NET Core beginner. Building a small
**Library Lending System** to learn .NET Core, MediatR, CQRS, DDD, and
(later) Wolverine. Full plan and decisions log: `plan.md`.

## How to work in this repo (read before doing anything)

- **The user drives Visual Studio, not Claude.** Give exact step-by-step
  instructions (menu paths, exact names/values to type) and explain *why*
  each step matters. Wait for the user to perform the action and report back
  before moving to the next step. Do not use Write/Edit to scaffold app code
  on the user's behalf — the IDE walkthrough is the point.
- **Exception:** creating/updating `plan.md` (or other project-tracking docs)
  is fine for Claude to do directly, since that's tracking, not the learning
  exercise itself.
- Comment density in code: moderate — explain the WHY behind non-obvious
  DDD/CQRS choices, not a running tutorial.
- No automated tests until M6 (see plan) — don't add test projects
  unprompted.
- Follow the milestone order in `plan.md` (M0 → M5). Don't skip ahead or
  introduce scope (e.g. reservations, fines) that plan explicitly deferred.
- Never add "Co-Authored-By: Claude" (or any Claude/Anthropic attribution) to
  commit messages or any document in this repo.

## Current state

Milestone: **M0 not started.**

The repo currently still has the original placeholder `Domain.csproj` /
`Domain.slnx` (empty .NET 9 class library) — these are slated for deletion as
the first step of M0, to be replaced by a fresh `LibraryLending.slnx`
solution with 4 projects. If you're picking this up in a new session and
these files are gone and `LibraryLending.slnx` exists instead, M0 is at least
partially done — check `plan.md`'s "Current status" section (update it
as milestones complete) and recent git log for the real state.

## Target architecture

```
LibraryLending.slnx
├── LibraryLending.Domain          (entities, value objects, domain events — no dependencies)
├── LibraryLending.Application     (MediatR commands/queries/handlers — depends on Domain)
├── LibraryLending.Infrastructure  (EF Core + SQLite — depends on Domain, implements Application interfaces)
└── LibraryLending.Api             (Controllers, dispatches via MediatR ISender — depends on Application, Infrastructure)
```

## Key decisions (see plan.md for full rationale)

- MediatR only for v1; Wolverine swap is a deferred v2 exercise
- SQLite + EF Core
- Controllers, not minimal APIs
- FluentValidation + MediatR pipeline behavior for validation
- v1 domain scope: Book/Member/Loan, checkout+return only, no fines/reservations

## Next action

Start M0: guide the user through deleting the existing `Domain.csproj` /
`Domain.slnx`, then creating a new `LibraryLending.slnx` solution with the 4
projects in Visual Studio, wiring project references, and initializing git.
See `plan.md` → Milestones → M0 for the full checklist.
