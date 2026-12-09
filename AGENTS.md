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

Cần Docker đang chạy, .NET 8 SDK, Node 20+ (máy này: `nvm use 22`; .NET 8.0.428 ở `/usr/local/share/dotnet`, nếu chưa có trong PATH: `export PATH="/usr/local/share/dotnet:$HOME/.dotnet/tools:$PATH"`; Docker: mở Docker Desktop trước khi chạy test BE).

```bash
docker compose up -d --build                          # db + api (backend tại http://localhost:5080)
docker compose up -d db                               # chỉ PostgreSQL, khi sửa code BE rồi `dotnet run`
docker compose stop api                               # trước khi `dotnet run` (cùng cổng 5080)

cd library-management-be
dotnet run --project src/Library.Api                  # API tại http://localhost:5080
dotnet test                                           # test BE (Testcontainers tự bật PostgreSQL)
dotnet format --verify-no-changes                     # lint/format BE
dotnet tool restore                                   # cài reportgenerator (khi cần báo cáo coverage)

cd library-management-fe
npm run dev                                           # http://localhost:5173, proxy /api → :5080
npm test                                              # Vitest (vitest run)
npm run lint                                          # oxlint
npm run build                                         # tsc -b && vite build
```

Coverage BE (ngưỡng 80% dùng từ Phase 3, khi đã có service): xem architecture.md §9.
