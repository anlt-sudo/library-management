# Thư mục `.claude/` — Thư mục AI của dự án Thư viện sách mini

> Tài liệu này dành cho **người đọc** (người điều phối, người chấm, người mới tham gia).
> Nó mô tả thư mục `.claude/` chứa gì, dùng để làm gì và luồng làm việc với AI đi qua đâu.
> Trạng thái: **BẢN ĐỊNH NGHĨA TỔNG QUÁT — chờ duyệt (Bước 0)**.

---

## 1. Vì sao dùng `.claude/`

Dự án dùng **Claude Code**. Claude Code tự nhận diện thư mục `.claude/` (subagent, skill, settings, hook).
Vì vậy đặt thư mục AI tại đây giúp một tệp vừa là **tài liệu quy trình**, vừa là **cấu hình được công cụ ép buộc**:

| Khái niệm của đề | Hiện thực trong Claude Code |
| --- | --- |
| Tệp tự nạp | `CLAUDE.md` ở gốc repo (ngắn, chỉ trỏ về `.claude/`) |
| 5 vai | `.claude/agents/*.md` (subagent, giới hạn quyền qua `tools:`) |
| Workflow / skill | `.claude/skills/<tên>/SKILL.md` (gọi bằng `/<tên>`) |
| Luật được công cụ ép buộc | `.claude/settings.json` (`permissions`, `hooks`) + `.claude/hooks/*` |
| Nguồn sự thật | `.claude/00_context/` |
| Tài liệu quy trình | `.claude/01_RD` → `05_UT` |
| Nhật ký, so sánh, chat log | `.claude/logs/` |

---

## 2. Cấu trúc thư mục

```text
CLAUDE.md                   # Tự nạp: ngắn, trỏ về .claude/README.md và 00_context/
.claude/
├── README.md               # (tệp này) Bản đồ thư mục & cách dùng flow
├── settings.json           # Quyền + khai báo hook → luật ÉP BUỘC bằng công cụ
├── hooks/                  # Script hook được settings.json gọi
├── agents/                 # 5 vai: ba, architect, dev, reviewer, qa
├── skills/                 # Workflow gọi lại: add-entity, review, change-request, ...
├── 00_context/             # [QUAN TRỌNG NHẤT] Stack, luật cứng, điều cấm, quy ước
├── 01_RD/                  # Requirement Definition
├── 02_BD/                  # Basic Design
├── 03_DD/                  # Detail Design — mỗi entity một tệp
├── 04_review/              # Code Review Report — mỗi entity ≥ 1 báo cáo
├── 05_UT/                  # Test case ↔ tiêu chí chấp nhận + báo cáo coverage
└── logs/
    ├── journal.md          # Nhật ký: cổng duyệt, lần AI sai, thay đổi yêu cầu
    ├── comparison.md       # So sánh giao việc KHÔNG flow vs CÓ flow
    └── chat/               # Export toàn bộ thread chat các phiên
```

### Vai trò từng thành phần

| Đường dẫn | Mục đích | Ai tạo | Ai đọc | Ai được sửa |
| --- | --- | --- | --- | --- |
| `00_context/` | Nguồn sự thật duy nhất: stack, BR-01..04, ngoài phạm vi, quy ước đặt tên, ngưỡng coverage, quy ước mã lỗi | Người điều phối + AI | **Mọi vai, đọc trước tiên** | Chỉ người điều phối duyệt |
| `agents/` | Định nghĩa vai: được làm / không được làm / đầu vào / đầu ra | Người điều phối + AI | Claude Code | Chỉ người điều phối duyệt |
| `skills/` | Đóng gói việc lặp lại thành lệnh gọi lại | Người điều phối + AI | Claude Code | Chỉ người điều phối duyệt |
| `settings.json`, `hooks/` | Ép buộc luật bằng công cụ (chặn ghi, giới hạn quyền) | Người điều phối + AI | Claude Code | Chỉ người điều phối duyệt |
| `01_RD/` | Chức năng, luật nghiệp vụ, AC, câu hỏi mơ hồ | BA Agent | Architect, Dev, QA | BA Agent |
| `02_BD/` | Kiến trúc, màn hình, API, DB, bảng mã lỗi | Architect Agent | Dev, Reviewer, QA | Architect Agent |
| `03_DD/` | Luồng xử lý, validate, thứ tự kiểm tra luật, file & test sẽ tạo | Dev Agent | Dev, Reviewer, QA | Dev Agent |
| `04_review/` | Báo cáo review: APPROVE / REQUEST CHANGES | Reviewer Agent | Dev, người điều phối | Reviewer Agent |
| `05_UT/` | Ma trận AC ↔ test, báo cáo coverage | QA Agent | Người điều phối | QA Agent |
| `logs/` | Dấu vết quy trình | Người điều phối (+ AI ghi theo yêu cầu) | Người chấm | Người điều phối |

---

## 3. Luồng: đầu ra bước trước là đầu vào bước sau

```text
00_context ──► [1] BA ──► 01_RD ──► [2] Architect ──► 02_BD
                                                        │
          ┌─────────────── lặp cho Sách → Thành viên → Phiếu mượn ───────────────┐
          │                                                                        │
          │  02_BD ──► [3] Dev ──► 03_DD/<entity> ──► [4] Dev ──► code + test      │
          │                                                     │                  │
          │                         [5] Reviewer (phiên riêng) ◄┘                  │
          │                               │ 04_review/<entity>                     │
          │                               ▼ APPROVE                                │
          │                         [6] QA ──► 05_UT/<entity> + coverage           │
          │                               ▼                                        │
          │                         [7] Người điều phối nghiệm thu ──► commit      │
          └────────────────────────────────────────────────────────────────────────┘
```

| Bước | Vai | Đọc (đầu vào) | Ghi (đầu ra) | Cổng duyệt |
| --- | --- | --- | --- | --- |
| 0 | Người điều phối + AI | Đề bài | `00_context/`, `agents/`, `skills/`, `settings.json`, `CLAUDE.md` | Người điều phối duyệt |
| 1 | BA | `00_context/`, đề bài | `01_RD/` | Người điều phối duyệt |
| 2 | Architect | `00_context/`, `01_RD/` | `02_BD/` | Người điều phối duyệt |
| 3 | Dev | `00_context/`, `01_RD/`, `02_BD/` | `03_DD/<entity>.md` | Người điều phối duyệt |
| 4 | Dev | `03_DD/<entity>.md` | Code + unit test | Test chạy xanh (chạy thật) |
| 5 | Reviewer | Code, `02_BD/`, `03_DD/<entity>.md` | `04_review/<entity>.md` | APPROVE |
| 6 | QA | `01_RD/` (AC), code, test | `05_UT/<entity>.md` + coverage | Đủ test, coverage BE ≥ 80% |
| 7 | Người điều phối | Tất cả ở trên | Commit + `logs/journal.md` | Người điều phối đồng ý |

**Vòng phản hồi ngược:** phát hiện lỗi logic hoặc có yêu cầu thay đổi thì **không sửa thẳng code**.
Phải sửa RD → BD → DD, duyệt, commit tài liệu, rồi mới sửa code (skill `change-request`).

---

## 4. Điểm kiểm soát AI (dự kiến, chi tiết hóa ở Bước 0)

| # | Luật | Cách ép buộc | Bằng chứng |
| --- | --- | --- | --- |
| C1 | Reviewer không được sửa code | `agents/reviewer.md` chỉ cấp tool đọc | Log lần Reviewer bị từ chối ghi |
| C2 | Không ghi file ngoài phạm vi task / không code khi DD chưa duyệt | Hook `PreToolUse` cho `Edit|Write` trong `hooks/` | Log lần hook chặn |
| C3 | (tùy chọn) Chặn lệnh nguy hiểm | `permissions.deny` trong `settings.json` | Log lần bị chặn |

Mọi lần chặn được ghi vào `logs/journal.md`.

---

## 5. Quy ước chung

* **Không sửa tay code.** Mọi dòng code do AI viết. Nếu buộc phải sửa tay, ghi vào `logs/journal.md`.
* **Một tệp, một mục đích:** RD, BD, DD là các tệp riêng, không gộp.
* **Dựa trên bằng chứng:** code phải khớp BD/DD. AI không tự đoán API hay cấu trúc dữ liệu.
* **Không tin lời tự khai:** "test pass" chỉ được công nhận khi đã chạy thật và lưu kết quả.
* **AI sai thì sửa flow:** sửa `00_context/`, `agents/` hoặc `skills/` để lỗi không lặp lại, rồi ghi nhật ký.
* **Tên test chứa mã:** ví dụ `BR01_rejects_fourth_loan`, `F-BOOK-01_...`.
* **Mẫu một dòng nhật ký:** `YYYY-MM-DD | Bước/Cổng | Kết quả (PASS/FAIL/CHANGE) | Lý do | Commit`.

---

## 6. Trạng thái các thành phần

| Thành phần | Trạng thái |
| --- | --- |
| Khung thư mục | ✅ Đã tạo |
| `README.md` (tệp này) | ⏳ Chờ duyệt |
| `00_context/` | ⬜ Chưa tạo |
| `agents/` (5 vai) | ⬜ Chưa tạo |
| `skills/` | ⬜ Chưa tạo |
| `settings.json`, `hooks/` | ⬜ Chưa tạo |
| `CLAUDE.md` | ⬜ Chưa tạo |
| `logs/journal.md` | ⬜ Chưa tạo |
