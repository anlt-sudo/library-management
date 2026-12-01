## Spec-driven workflow (speckit-lite)

Source of truth lives in `specs/`:
- `principles.md` — rules every change must respect
- `product.md` — what & why (user stories US1…, requirements FR-…) — **RD**
- `architecture.md` — stack, structure, data model, interfaces, decisions log — **BD**
- `dd/<entity>.md` — **DD**, one file per entity (`book`, `member`, `loan`)
- `review/`, `ut/`, `logs/` — review reports, test matrix + coverage, journal
- `tasks.md` — ordered checklist; mark `[X]` when done
- `README.md` — how the flow works (read this first if new)

Before coding, read principles.md, architecture.md and the current phase in tasks.md.
If you must deviate from architecture.md, record it in its Decisions Log.

## Roles and gates

Roles live in `.claude/agents/`: `ba`, `architect`, `dev`, `reviewer`, `qa`. Read your role file and `specs/principles.md` before acting.
Order: RD → BD → per entity (Sách → Thành viên → Phiếu mượn): DD → code + UT → Review → QA → sign-off. Never skip a gate; log each one in `specs/logs/journal.md`.
Reuse skills: `/add-entity <entity>`, `/review-entity <entity>` (separate session: `claude --settings .claude/settings.reviewer.json`), `/change-request <text>`.
Bugs or new requirements: update RD/BD/DD first, get approval, commit docs, then code.

## Commands
<!-- filled in during Phase 1 of tasks.md (T033) -->
