# [APP_NAME] — Architecture

**Status**: Draft | **Created**: [DATE] | **Updated**: [DATE]
**Based on**: specs/product.md, specs/principles.md

<!--
  HOW. One file replaces upstream spec-kit's plan.md + research.md +
  data-model.md + contracts/ + quickstart.md. Keep each section tight;
  delete sections that do not apply.
-->

## 1. Summary

[3–5 sentences: what gets built, the shape of the system, the key choices.]

## 2. Stack

| Concern | Choice (version) | Why | Rejected alternatives |
|---------|------------------|-----|------------------------|
| Language / runtime | [e.g. TypeScript 5.x on Node 22] | [reason] | [x — because] |
| Framework | | | |
| Storage | | | |
| Auth | | | |
| Testing | | | |
| Hosting / deploy | | | |
| Package manager | | | |

**Scaffold with**: `[official generator command, e.g. npm create vite@latest app -- --template react-ts]`

## 3. Project Structure

<!-- The REAL tree that will exist. No "Option 1/2/3". -->

```text
[repo-root]/
├── specs/              # this spec set
├── src/
│   └── …
├── tests/
└── …
```

## 4. Data Model

<!-- Canonical source for field rules. Tasks cite `Entity.field` instead of copying rules. -->

### [Entity]
| Field | Type | Rules |
|-------|------|-------|
| id | [uuid] | required, unique |
| [field] | [type] | [required? max length? enum values?] |

Relations: [Entity] 1—N [Other]
States: [draft → published → archived] *(if any)*

## 5. Interfaces

<!-- What the app exposes. Pick what fits: HTTP endpoints, screens/routes, CLI
     commands, events. Enough detail to write a contract test. -->

| Interface | Input | Output | Errors | Story |
|-----------|-------|--------|--------|-------|
| `POST /api/[x]` | `{…}` | `201 {…}` | 400 validation, 401 | US1 |
| Screen `/[route]` | — | [what it shows] | empty / loading / error state | US1 |

## 6. Key Flows *(optional)*

1. [User does X] → [component] → [component] → [result]

## 7. Cross-cutting

- **Config & secrets**: [env vars, `.env.example`]
- **Errors & logging**: [approach]
- **Security**: [authN/Z, input validation, data protection]
- **Performance**: [only targets the spec actually needs]

## 8. Testing Strategy

- **Unit**: [what, tool]
- **Integration / contract**: [what, tool]
- **E2E / manual check**: [which acceptance scenarios]

## 9. Run & Verify

```bash
[install]
[run dev]
[run tests]
```

Expected: [what you should see — URL, output, screen]

## 10. Principles Check

| Principle | Status | Note |
|-----------|--------|------|
| [1. name] | ✅ / ⚠️ | [if ⚠️: why the deviation is justified] |

## 11. Decisions Log

<!-- Append-only. Any later change to the stack or structure goes here. -->

- [DATE] **[Decision]** — [why] (alternatives: […])

## 12. Risks & Open Questions

- [Risk] → [mitigation]
