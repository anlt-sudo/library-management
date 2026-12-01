---
name: lite-init
description: Start a brand-new app — set its name, pitch and 3–6 guiding principles (specs/principles.md) and wire AGENTS.md.
---

## User Input

```text
$ARGUMENTS
```

The text above is the user's input for this command. Use it; do not ask them to repeat it.

## Goal

Create `specs/principles.md` — the short rulebook every later step is checked against —
and make sure `AGENTS.md` points coding agents at the spec set. Nothing else.

## Rules

- Do NOT write application code, scaffold the project, or pick a tech stack here.
  If the input contains such requests, note them under **Next** at the end.
- Write documents in the language the user writes in. Keep headings from the template.
- If `specs/principles.md` already exists, this is an **amend**: keep what still applies,
  bump the version (major = principle removed/redefined, minor = added, patch = wording),
  set *Last amended* to today.

## Steps

1. Read `.lite/templates/principles.md`.
2. From the input, extract: app name, one-line pitch, principles, constraints.
   - Missing name → derive a short working name from the idea.
   - No principles given → propose these greenfield defaults, adapted to the idea:
     1. **Simplest thing that works** — no abstraction, layer or dependency without a current need (YAGNI).
     2. **Walking skeleton first** — the app builds, runs and tests end-to-end before features.
     3. **Vertical slices** — work is delivered one user story at a time, each demoable alone.
     4. **Test the logic that matters** — business rules and every acceptance scenario of P1 stories have automated tests.
     5. **Specs are the source of truth** — when code must diverge from `specs/`, update the spec in the same change.
   - Keep 3–6 principles. Each must be checkable (MUST / MUST NOT), not a slogan.
3. Fill every `[PLACEHOLDER]`. Remove template comments. No bracket tokens may remain.
4. Write `specs/principles.md`.
5. Ensure `AGENTS.md` exists at the repo root and contains this section (create the file
   or append the section; never duplicate it, never delete other content):

   ```markdown
   ## Spec-driven workflow (speckit-lite)

   Source of truth lives in `specs/`:
   - `principles.md` — rules every change must respect
   - `product.md` — what & why (user stories US1…, requirements FR-…)
   - `architecture.md` — stack, structure, data model, interfaces, decisions log
   - `tasks.md` — ordered checklist; mark `[X]` when done

   Before coding, read principles.md, architecture.md and the current phase in tasks.md.
   If you must deviate from architecture.md, record it in its Decisions Log.

   ## Commands
   <!-- filled in during Phase 0 of tasks.md -->
   ```

   If the user's agent reads `CLAUDE.md` or `GEMINI.md` instead and that file does not
   already reference AGENTS.md, add a single line to it: `See AGENTS.md.`

## Report

- Path written, version, the principles in one line each.
- **Next**: `/lite-spec <describe the app idea>` (plus any deferred requests from the input).
