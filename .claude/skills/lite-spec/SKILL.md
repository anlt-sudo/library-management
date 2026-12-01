---
name: lite-spec
description: Turn an app idea into specs/product.md (vision, prioritized user stories, requirements, success criteria) with at most 5 clarifying questions. Re-run to add features.
---

## User Input

```text
$ARGUMENTS
```

The text above is the app idea (or, in update mode, the new feature / change).
Use it; do not ask the user to repeat it. If it is empty, ask for the idea and stop.

## Goal

Produce `specs/product.md`: WHAT the app does and WHY — precise enough to plan and test,
free of implementation detail. Clarification is built in (no separate step).

## Mode

- `specs/product.md` missing → **create** from `.lite/templates/product.md`.
- `specs/product.md` exists → **update**: add or change stories/requirements described in
  the input. Never renumber existing IDs; append new ones (next US*, FR-*, SC-*).
  Mark changed items with `(updated [DATE])`. Update `Updated:` date.

## Steps

1. Read `specs/principles.md` if it exists (respect its constraints) and the template.
2. Extract actors, goals, actions, data, constraints from the input.
3. **Draft the spec**:
   - Vision, Users.
   - User stories ordered by value. Each = an independently testable vertical slice with
     Given/When/Then acceptance. Tag priorities P1/P2/P3. The P1 set is the MVP: as small
     as possible while still useful — usually 1–3 stories.
   - Functional requirements: one testable behaviour each, linked to a story.
   - Key entities only if the app stores data (no types or tables).
   - Success criteria: measurable, user-facing, technology-agnostic.
   - Scope In/Out — always write explicit non-goals.
   - Fill gaps with sensible industry defaults and record them under Assumptions.
     Do not ask about things with an obvious default (standard auth, normal web
     performance, friendly error messages, common retention practices).
4. **Ambiguity scan** — check the draft against: scope boundaries, user roles/permissions,
   core data & lifecycle, critical flows incl. error/empty states, security/privacy,
   external integrations, scale assumptions, success measurability.
   Collect only questions where the answer would materially change scope, data model,
   UX or security AND no reasonable default exists. **Max 5**, ranked
   scope > security/privacy > UX > technical.
5. If there are questions, ask them **all at once**, then wait:

   ```markdown
   ### Q1 — [topic]
   [Why it matters, 1 line]

   | Option | Answer | Implication |
   |--------|--------|-------------|
   | A | … | … |
   | B | … | … |
   | C | … | … |

   **Recommended**: A — [reason]
   ```

   The user may answer like `Q1: A, Q2: B, Q3: <own text>` or `ok` (= accept all
   recommendations). Integrate each answer into the relevant section, remove any
   `[NEEDS CLARIFICATION]`, and log it under §9 Clarifications.
   If the user is not available to answer, take the recommended options and say so.
6. **Self-check** before writing (fix, up to 3 passes):
   - No frameworks, languages, DBs, API shapes or code structure in the spec.
   - Every story has an independent test and ≥ 1 acceptance scenario.
   - Every FR is testable and maps to a story; every P1 story has ≥ 1 FR.
   - Success criteria are measurable and tech-free.
   - Out-of-scope list is present. No bracket placeholders remain.
7. Write `specs/product.md` (document language = the user's language).

## Report

- Path, mode (create/update), stories with priority (mark MVP), counts of FR / SC.
- Assumptions made that the user may want to revisit (max 5 bullets).
- **Next**: `/lite-plan <tech preferences, or "you choose">`.
