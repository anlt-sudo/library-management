# Thư viện Sách Mini — Hướng dẫn flow AI

Tài liệu cho **người đọc** (người điều phối, người chấm, người mới). Mô tả flow làm việc với Claude Code, ai làm gì, và luật nào được công cụ ép buộc.

## 1. Bản đồ thư mục

| Đường dẫn | Là gì |
|-----------|-------|
| `CLAUDE.md` → `AGENTS.md` | Tệp tự nạp, ngắn, trỏ về `specs/` |
| `specs/principles.md` | **Luật cứng**, nguồn sự thật duy nhất. Mọi vai đọc trước tiên |
| `specs/product.md` | **RD** — chức năng, luật nghiệp vụ, kịch bản chấp nhận, câu hỏi mở |
| `specs/architecture.md` | **BD** — kiến trúc, DB, API, màn hình, bảng mã lỗi |
| `specs/dd/<entity>.md` | **DD** — mỗi entity một tệp: `book`, `member`, `loan` |
| `specs/review/<entity>.md` | **Code Review Report** của Reviewer |
| `specs/ut/<entity>.md`, `specs/ut/coverage/` | **UT**: ma trận kịch bản ↔ test, báo cáo coverage |
| `specs/tasks.md` | Danh sách task theo phase, tick `[X]` khi xong |
| `specs/logs/journal.md` | Nhật ký: cổng duyệt, lần AI sai, thay đổi yêu cầu |
| `specs/logs/comparison.md` | So sánh không flow vs có flow |
| `_chat/` (gốc repo) | Export chat log mọi phiên, kể cả subagent và phiên "không flow" |
| `.claude/agents/` | 5 vai: `ba`, `architect`, `dev`, `reviewer`, `qa` |
| `.claude/skills/` | `add-entity`, `review-entity`, `change-request`, và `lite-*` (speckit-lite) |
| `.claude/settings.json`, `.claude/hooks/` | Luật **ép buộc bằng công cụ** |
| `.claude/settings.reviewer.json` | Quyền cho phiên Reviewer |
| `speckit-lite/`, `.lite/` | Bộ lệnh `/lite-*` và template |

## 2. Flow

Đầu ra bước trước là đầu vào bước sau. Mỗi bước chỉ đi tiếp khi qua cổng 🚦.

```text
Bước 0  Dựng flow ─────────────► .claude/, principles          🚦 người điều phối duyệt
Bước 1  BA        ─► specs/product.md   (RD)                    🚦 duyệt
Bước 2  Architect ─► specs/architecture.md (BD)                 🚦 duyệt

   lặp cho Sách → Thành viên → Phiếu mượn  (skill /add-entity <entity>)
Bước 3  Dev       ─► specs/dd/<entity>.md   (DD)                🚦 duyệt, Status: Approved
Bước 4  Dev       ─► code + unit test                           🚦 test xanh (chạy thật)
Bước 5  Reviewer  ─► specs/review/<entity>.md  (phiên riêng)    🚦 APPROVE
Bước 6  QA        ─► specs/ut/<entity>.md + coverage            🚦 đủ test, BE ≥ 80%
Bước 7  Người điều phối nghiệm thu ─► commit                    🚦 đồng ý
```

Lỗi logic hoặc yêu cầu thay đổi **không sửa ngầm trong code**: dùng `/change-request` — sửa RD → BD → DD, duyệt, **commit tài liệu trước**, rồi mới sửa code.

## 3. Cách dùng

| Việc | Lệnh |
|------|------|
| Làm một entity từ DD tới nghiệm thu | `/add-entity book` (rồi `member`, `loan`) |
| Review một entity (phiên riêng) | mở `claude --settings .claude/settings.reviewer.json` → `/review-entity book` |
| Xử lý yêu cầu thay đổi / trả lời OQ | `/change-request <mô tả>` |
| Code theo task | `/lite-build` (một phase mỗi lần) |
| Rà chéo tài liệu và code | `/lite-check include code` |
| Thêm story mới | `/lite-spec` → `/lite-plan` → `/lite-tasks` |

Cách mở phiên Reviewer: một cửa sổ terminal **khác** với phiên Dev, chạy `claude --settings .claude/settings.reviewer.json` ở gốc repo.

## 4. Điểm kiểm soát AI

| # | Luật | Cách ép buộc | Tệp | Bằng chứng |
|---|------|--------------|-----|------------|
| C1 | Không code entity khi DD chưa `Approved` | Hook `PreToolUse` cho Edit/Write/MultiEdit, thoát mã 2 | `.claude/hooks/require-approved-dd.sh`, `.claude/settings.json` | `specs/logs/journal.md` mục "Bằng chứng" |
| C2 | Reviewer không sửa được code, test, tài liệu thiết kế | `permissions.deny` cho Edit/Write trên `library-management-*`, `product.md`, `architecture.md`, `dd/`, `ut/`, `.claude/` | `.claude/settings.reviewer.json` | như trên |
| C3 | Không `rm -rf`, `git push --force`, `git reset --hard`; không sửa `.env` | `permissions.deny` | `.claude/settings.json` | — |
| C4 | Coverage backend ≥ 80% | `dotnet test` thất bại dưới ngưỡng (coverlet `Threshold=80`) | lệnh ở `specs/architecture.md` §9 | `specs/ut/` (từ Phase 3) |

**Giới hạn cần biết**: hook C1 chỉ xét đường dẫn Controllers/Services/Repositories/Dtos, test và `features/` của frontend; phần nền (Domain, Data, Common, CodeGenerator) không bị chặn. Phiên Reviewer vẫn có công cụ Bash để chạy test và `git diff`; deny chặn được các lệnh ghi phổ biến (`sed -i`, `git commit`…) nhưng không chặn mọi cách ghi qua shell — vì vậy luật "không sửa code" của Reviewer dựa thêm vào vai (`.claude/agents/reviewer.md`) và Reviewer phải đối chiếu `git status` cuối phiên.

## 5. Quy ước

- Không tự sửa tay code. Nếu buộc phải sửa tay, ghi vào `specs/logs/journal.md`.
- RD, BD, DD là các tệp riêng, không gộp.
- Code khớp BD/DD; AI không tự đoán API hay cấu trúc dữ liệu.
- "Test đã pass" chỉ tính khi đã chạy thật và có output.
- AI sai thì sửa `.claude/` hoặc `specs/principles.md`, rồi ghi nhật ký.
- Tên test chứa mã: `BR01_rejects_fourth_loan`, `FR007_rejects_quantity_below_active_loans`.
