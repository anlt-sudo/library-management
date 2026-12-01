# [APP_NAME] — Tasks

**Based on**: specs/product.md, specs/architecture.md | **Updated**: [DATE]

<!--
  Format (strict):  - [ ] T001 [P] [US1] Verb + what — path/to/file
    [P]    = can run in parallel (different files, no dependency on open tasks)
    [USn]  = only inside user-story phases
  Task IDs are permanent. When appending later, continue from the highest ID.
  Each phase ends with a Checkpoint that a human can run in < 2 minutes.
  Replace every sample line below.
-->

## Phase 0 — Walking Skeleton

**Goal**: an empty app that builds, runs, tests and has the final folder layout.

- [ ] T001 Scaffold project with `[generator command]` — ./
- [ ] T002 Create folder layout from architecture §3 — src/, tests/
- [ ] T003 [P] Add lint + format config — [files]
- [ ] T004 [P] Add test runner with one passing smoke test — tests/smoke.[ext]
- [ ] T005 [P] Add `.gitignore`, `.env.example` — ./
- [ ] T006 Add a health route / hello screen — [path]
- [ ] T007 Write run/test commands into AGENTS.md "Commands" section — AGENTS.md

**Checkpoint**: `[run cmd]` starts the app and shows [X]; `[test cmd]` is green.

---

## Phase 1 — Foundation

**Goal**: shared pieces every story needs (only what is truly shared).

- [ ] T008 [Storage setup / migrations] — [path]
- [ ] T009 [P] [Config loader] — [path]
- [ ] T010 [P] [Error handling + logging] — [path]

**Checkpoint**: [how to verify]

---

## Phase 2 — US1: [Title] (P1 · MVP) 🎯

**Goal**: [what the user can do after this phase]
**Independent test**: [from product.md]

- [ ] T011 [P] [US1] Create [Entity] model (data-model `Entity.field1`, `Entity.field2`) — [path]
- [ ] T012 [US1] Implement [service] — [path]
- [ ] T013 [US1] Implement [endpoint/screen] — [path]
- [ ] T014 [US1] Test acceptance scenario 1–2 — [path]

**Checkpoint**: [demo steps]. ✅ MVP is shippable here.

---

## Phase 3 — US2: [Title] (P2)

- [ ] T015 [US2] […] — [path]

**Checkpoint**: […]

---

## Phase N — Polish

- [ ] T0xx [P] README with setup + run — README.md
- [ ] T0xx [P] Empty / loading / error states review — [paths]
- [ ] T0xx Run every Checkpoint above once more — —

---

## Dependencies

Phase 0 → Phase 1 → US1 (MVP) → { US2, US3 … in any order unless noted }

## Progress

<!-- Updated by /lite.build -->
- Done: 0 / [total]
