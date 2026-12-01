# [APP_NAME] — Product Spec

**Status**: Draft | **Created**: [DATE] | **Updated**: [DATE]
**Input**: "[ORIGINAL IDEA FROM USER]"

<!--
  WHAT and WHY only. No frameworks, languages, databases or APIs here —
  those belong in architecture.md. Write for someone non-technical.
  Remove any optional section that does not apply (do not leave "N/A").
-->

## 1. Vision

[2–4 sentences: what problem, for whom, and what changes for them when this exists.]

## 2. Users

| Persona | Goal | Notes |
|---------|------|-------|
| [Who] | [What they want to get done] | [Context, skill level, device] |

## 3. User Stories

<!--
  Ordered by priority. Each story is a vertical slice that can be built,
  tested and demoed ON ITS OWN. P1 stories together = the MVP.
  IDs are permanent: never renumber, only append (US4, US5…).
-->

### US1 — [Title] (P1 · MVP)

[The journey in plain language.]

**Why P1**: [value]
**Independent test**: [how to verify this story alone delivers value]

**Acceptance**:
1. **Given** [state], **When** [action], **Then** [outcome]
2. **Given** [state], **When** [action], **Then** [outcome]

### US2 — [Title] (P2)

[…]

**Independent test**: […]

**Acceptance**:
1. **Given** […], **When** […], **Then** […]

### Edge cases

- What happens when [boundary condition]?
- How does the app behave when [error / empty / offline / concurrent edit]?

## 4. Functional Requirements

<!-- Testable, one behaviour each. Link to stories. -->

- **FR-001** (US1): The app MUST [capability]
- **FR-002** (US1): Users MUST be able to [action]
- **FR-003** (US2): The app MUST [capability]

## 5. Key Entities *(optional — only if the app stores data)*

- **[Entity]**: [what it represents, key attributes, relations — no types/tables]

## 6. Success Criteria

<!-- Measurable and technology-agnostic. "Users find X in < 10s", not "API < 200ms". -->

- **SC-001**: [metric]
- **SC-002**: [metric]

## 7. Scope

**In (MVP)**: [bullets]
**Out (not now)**: [bullets — explicit non-goals stop scope creep]

## 8. Assumptions

- [Default chosen because the idea did not say otherwise]

## 9. Clarifications

<!-- Appended by /lite.spec when questions are answered. -->

- [DATE] Q: [question] → A: [answer]
