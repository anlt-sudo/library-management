---
name: lite-plan
description: Choose the stack and design the app in one file, specs/architecture.md (stack + rationale, real folder tree, data model, interfaces, run/verify, decisions log).
---

## User Input

```text
$ARGUMENTS
```

The text above holds the user's technical preferences (stack, hosting, constraints) —
possibly "you choose". Use it; do not ask them to repeat it.

## Goal

Write `specs/architecture.md`: HOW the app in `specs/product.md` gets built. One file
covers stack research, data model, interface contracts and the run guide.

## Preconditions

- `specs/product.md` must exist. If missing → stop and suggest `/lite-spec`.
- If product.md still contains `[NEEDS CLARIFICATION` → list them and ask whether to
  proceed with assumptions or run `/lite-spec` again first.

## Mode

- File missing → **create** from `.lite/templates/architecture.md`.
- File exists → **update**: change only what the input or new stories require, and append
  every stack/structure change to §11 Decisions Log. Never silently rewrite past decisions.

## Steps

1. Read `specs/principles.md`, `specs/product.md`, the template.
2. **Stack** (§2) — honour user preferences and principle constraints first. Where the user
   left it open, choose for a greenfield project:
   - mainstream, well-documented, actively maintained tools the agent writes well;
   - the fewest moving parts that satisfy the P1 stories (one deployable unless the spec
     clearly needs more; no microservices, queues or caches without a stated need);
   - an **official scaffolder** for Phase 0 (e.g. `npm create vite@latest`, `uv init`,
     `cargo new`, `dotnet new`, `npx create-expo-app`) — record the exact command.
   - Versions: if you have web/docs access, verify current stable versions and the
     scaffolder's flags; otherwise write major versions only (e.g. "Node 22 LTS") and
     add "verify versions at scaffold time" to §12. Never invent version numbers or flags.
   - For every choice give *Why* and at least one rejected alternative.
3. **Structure** (§3) — the concrete tree that will exist after scaffolding. No options,
   no placeholders. Keep it shallow.
4. **Data model** (§4) — from product.md Key Entities: fields, types, rules
   (required, unique, length, enum values), relations, state transitions. This is the
   canonical place for field rules.
5. **Interfaces** (§5) — every endpoint / screen / CLI command / event needed by the
   stories, with input, output, error cases and the story it serves.
   Include empty/loading/error states for screens.
6. **Cross-cutting, Testing, Run & Verify** (§7–9) — only what this app needs.
   Run & Verify must list real commands and the expected observable result.
7. **Principles check** (§10) — one row per principle. A ⚠️ needs a written justification;
   if it cannot be justified, change the design instead.
8. Remove unused optional sections and all template comments. No bracket tokens remain.
9. Write `specs/architecture.md`.

## Report

- Stack in one line per concern, the scaffold command, number of entities/interfaces.
- Any ⚠️ principle deviations and open risks.
- **Next**: `/lite-tasks`.
