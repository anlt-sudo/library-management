---
name: lite-build
description: Implement specs/tasks.md one phase at a time — code, run checks, tick [X], stop at each checkpoint. Args - empty/"next", a phase ("phase 2"), a task ID ("T014"), or "all".
---

## User Input

```text
$ARGUMENTS
```

Scope selector:
- empty or `next` → the first phase that still has open tasks (default)
- `phase N` / `US2` → that phase only
- `T014` or `T014-T018` → those tasks only
- `all` → keep going phase after phase until done or blocked
Anything else in the input is extra instruction for this run.

## Preconditions

- `specs/tasks.md` must exist → otherwise suggest `/lite-tasks` and stop.
- Read before coding: `specs/principles.md`, `specs/architecture.md`, the selected part of
  `specs/tasks.md`, and the stories in `specs/product.md` that the selected tasks reference.

## Execute

For the selected scope, in order:

1. **Respect order**: phases run in sequence; within a phase run tasks in ID order.
   `[P]` tasks may be done together. Tasks touching the same file run sequentially.
   Never start a story phase before Phase 0 (and Phase 1 if present) is complete.
2. **Implement** each task exactly as described, at the given path, following the stack,
   structure, data-model rules and interfaces in architecture.md.
   - Use the scaffold command from architecture §2 for Phase 0; don't hand-write what a
     generator produces.
   - New dependencies: only if architecture.md lists them or the task needs them; add any
     new one to architecture §2 and log it in §11.
   - Ignore files: create/extend `.gitignore` (and `.dockerignore` etc. when that tool is
     used) with the stack's standard patterns plus `.env*` (keep `.env.example`).
3. **Verify** after each task where possible (build/type-check/lint/test the touched part),
   and at the end of the phase run the full test suite and the phase **Checkpoint**.
4. **Tick** each finished task: `- [ ]` → `- [X]` in `specs/tasks.md`. Update the
   `## Progress` line. Tick only what is truly done and verified.
5. **Keep specs true**: if reality forces a change (library doesn't work, structure must
   move, an interface changes), update architecture.md (and its Decisions Log) or
   product.md in the same run. Never leave code and specs disagreeing silently.

## When things go wrong

- A task fails and cannot be fixed within reason → stop, leave it unticked, report the
  error, what you tried, and options. Do not skip ahead to dependent tasks.
- A `[P]` task fails → finish the other parallel tasks, then report.
- A task is ambiguous or conflicts with the spec → ask (or, if the user is away, take the
  option most consistent with principles.md, note it in the Decisions Log, and continue).

## Stop rule

Unless the scope is `all`, **stop at the end of the phase**: the checkpoint is where the
human looks at the running app before the next slice.

## Report

- Tasks completed (IDs), checkpoint result (commands run + outcome), tests status.
- Spec files changed and why.
- Progress `done / total`, and **Next**: `/lite-build` for the next phase
  (name it), or "MVP complete" after the last P1 phase.
