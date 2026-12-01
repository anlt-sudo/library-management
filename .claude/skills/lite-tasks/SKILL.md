---
name: lite-tasks
description: Break the spec + architecture into specs/tasks.md — Phase 0 walking skeleton, foundation, one phase per user story (MVP first), polish. Re-run to append new stories.
---

## User Input

```text
$ARGUMENTS
```

Optional extra guidance (e.g. "include TDD tests", "only MVP", "add US4"). Use it if present.

## Goal

Write `specs/tasks.md`: an ordered, dependency-aware checklist that a coding agent can
execute task by task with no context beyond `specs/`.

## Preconditions

`specs/product.md` and `specs/architecture.md` must exist; otherwise stop and name the
missing command (`/lite-spec` or `/lite-plan`).

## Mode

- File missing → **create** from `.lite/templates/tasks.md`.
- File exists → **append**: keep all existing tasks and their `[X]` marks untouched.
  Add phases only for stories/requirements not yet covered, continuing from the highest
  task ID. Insert them before the Polish phase. Update Dependencies and Progress.

## Phase layout

1. **Phase 0 — Walking Skeleton** (always, in create mode): run the scaffold command from
   architecture §2, create the §3 tree, lint/format, test runner with one passing smoke test,
   `.gitignore` + `.env.example`, a health route or hello screen, and write the real run/test
   commands into the `## Commands` section of `AGENTS.md`.
2. **Phase 1 — Foundation**: only things ≥ 2 stories need (storage/migrations, config,
   error handling, auth if shared). If it is empty, omit the phase.
3. **One phase per user story**, in priority order. P1 phases are marked `(P1 · MVP) 🎯`.
   Order inside a phase: tests (if requested) → models → services → interfaces → wiring.
   Each story phase must make that story demoable on its own.
4. **Polish**: README, empty/loading/error states, re-run all checkpoints.

## Task rules

- Format exactly: `- [ ] T001 [P] [US1] Verb + object — path/to/file`
  - `[P]` only if it touches different files and depends on no open task.
  - `[USn]` required in story phases, forbidden elsewhere.
  - Always end with the file path(s) (use `—` if no file, e.g. a manual check).
- Size: one task ≈ one focused commit (≈ 15–60 min of human work). Split bigger ones.
- When a task implements entity fields with rules, cite them as
  `(data-model Entity.field)` instead of copying the rules.
- Tests: write test tasks for every P1 acceptance scenario and for business-rule logic
  (per the default principles). Write tests for everything only if the user or
  principles ask for TDD — then put test tasks before the code they cover.
- Every phase ends with a **Checkpoint**: concrete steps a human can run in < 2 minutes,
  with the expected result.

## Validate before writing

- Every FR in product.md is covered by ≥ 1 task (list any intentionally deferred).
- Every interface in architecture §5 has an implementing task.
- No task references a file outside the architecture §3 tree without adding it to the tree.
- IDs are unique and sequential; format is valid on every line; no sample lines remain.

## Report

- Path, total tasks, tasks per phase, number of `[P]` tasks.
- MVP scope = which phases.
- Any FR not covered (and why).
- **Next**: `/lite-build` (runs Phase 0), or `/lite-check` first for a consistency pass.
