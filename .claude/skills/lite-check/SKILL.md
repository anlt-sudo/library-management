---
name: lite-check
description: Read-only consistency check across principles, product, architecture, tasks (and optionally code) — reports gaps, conflicts and drift. Changes nothing.
---

## User Input

```text
$ARGUMENTS
```

Optional focus (e.g. "security", "only US2", "include code"). Use it if present.

## Goal

Find problems before (or during) building. **Strictly read-only**: do not edit any file.
Offer fixes; apply them only if the user asks afterwards.

## Load

Whatever exists of: `specs/principles.md`, `specs/product.md`, `specs/architecture.md`,
`specs/tasks.md`. If input says "include code" (or tasks are ≥ 50% ticked), also skim the
source tree for drift against architecture §3–5.

## Checks

| # | Check | Severity if failed |
|---|-------|--------------------|
| A | Design or task violates a principle (MUST) | CRITICAL |
| B | P1 story or FR has no implementing task | CRITICAL |
| C | Contradiction between files (e.g. entity/field/interface differs, story in tasks not in product) | HIGH |
| D | Stack/tech detail leaked into product.md | MEDIUM |
| E | Vague or unmeasurable requirement / success criterion ("fast", "intuitive") | MEDIUM |
| F | Interface in architecture §5 with no task, or task path outside the §3 tree | MEDIUM |
| G | Leftover `[PLACEHOLDER]`, `TODO`, `NEEDS CLARIFICATION` | MEDIUM |
| H | Terminology drift (same thing, different names) | LOW |
| I | Duplicate or overlapping requirements / tasks | LOW |
| J | Code drift: files, dependencies or endpoints not reflected in specs ("include code" only) | HIGH |
| K | Ticked `[X]` task whose file/feature does not exist ("include code" only) | HIGH |

## Output

```markdown
## Consistency report

| ID | Sev | Where | Finding | Suggested fix |
|----|-----|-------|---------|---------------|
| C1 | CRITICAL | product.md FR-004 | No task implements it | Add task to Phase 2 (US1) |

**Coverage**: FR covered X/Y · Stories with tasks X/Y · Interfaces with tasks X/Y
**Verdict**: ✅ ready to build | ⚠️ build with care | ⛔ fix CRITICAL first
```

- Max 30 rows; if more, summarise the rest by category.
- Order by severity. Be specific (file + ID/section).
- End with: "Want me to apply the fixes for [IDs]?"
