# Nhật ký

Mỗi cổng duyệt, mỗi lần AI làm sai và mỗi thay đổi yêu cầu có một dòng. Người điều phối chịu trách nhiệm ghi (AI ghi theo yêu cầu).

Mẫu: `YYYY-MM-DD | Bước/Cổng | Kết quả (PASS/FAIL/CHANGE) | Lý do | Commit`

## Cổng duyệt và thay đổi

| Ngày | Bước / Cổng | Kết quả | Lý do | Commit |
|------|-------------|---------|-------|--------|
| 2026-12-01 | Bước 0 — `/lite-init`: principles v1.0.0 | PASS | Tạo bộ luật 6 nguyên tắc từ đề bài | b5d8be1 |
| 2026-12-01 | Bước 0 — `/lite-init` chạy lại: principles v1.1.0 | PASS | Bổ sung: RD/BD/DD tách tệp, mọi vai đọc principles, tài liệu trong `specs/`; xoá thư mục `.claude/` mẫu cũ để dùng `specs/` | b5d8be1 |
| 2026-12-01 | Bước 1 — RD (`specs/product.md`) | PASS | Duyệt sau khi trả lời 5 câu làm rõ (Q1 C, Q2 A, Q3 A, Q4 B, Q5 B); 5 câu hỏi mở OQ-01..05 ghi trong §9 chờ người ra đề | 467182a |
| 2026-12-01 | Bước 2 — BD (`specs/architecture.md`) | PASS | Duyệt stack .NET 8 + React/TS/Redux; sau đó bổ sung lớp Repository/Service, `ApiResponse`, đổi tên thư mục be/fe, PostgreSQL + Docker Compose, giao diện theo `specs/ui-templates/` | 70c3fa3 |
| 2026-12-01 | Bước 0 — dựng flow AI (cổng T019) | PASS | Người điều phối duyệt: đủ 5 vai, hook + permission ép buộc có bằng chứng (C1, C2), skill gọi lại được | c8f530a, 075b729 |

## AI làm sai và sửa flow

| Ngày | Lỗi AI | Cách sửa flow | Tệp đã sửa |
|------|--------|---------------|------------|
| 2026-12-01 | AI tạo tasks.md với tệp flow (`specs/README.md`, hook, `settings.reviewer.json`, `.claude/rules/`, `.lite/`) chưa có trong cây BD §3, vi phạm luật "task chỉ trỏ tới tệp có trong cây" | Bổ sung các tệp đó vào cây §3 và Decisions Log | `specs/architecture.md` |
| 2026-12-01 | AI trả lời bằng tiếng Anh dù người dùng viết tiếng Việt | Người dùng yêu cầu chuyển sang tiếng Việt và thêm luật vào `.claude/rules/`; AI lưu thêm vào bộ nhớ của công cụ | `.claude/rules/common-response-vi.md` |

| 2026-12-01 | `settings.reviewer.json` dùng `Write(...)` trong `deny`; Claude Code báo luật này bị bỏ qua (chỉ `Edit(...)` có tác dụng, và nó phủ cả Write) | Xoá các dòng `Write(...)`, giữ `Edit(...)`. Ghi chú: kiểm thử luật bằng phiên thật, không tin cấu hình đúng chỉ vì tệp hợp lệ | `.claude/settings.reviewer.json` |
| 2026-12-01 | Luật `Edit(/library-management-be/**)` không chặn gì: dấu `/` đầu được hiểu theo thư mục chứa tệp settings (`.claude/`), không phải gốc repo — phiên Reviewer thử vẫn ghi được `probe.txt` (2 lần) | Đổi sang đường dẫn tương đối gốc repo `Edit(library-management-be/**)`; chạy lại phiên thật và thấy bị chặn | `.claude/settings.reviewer.json` |
| 2026-12-01 | **Còn tồn đọng**: `.claude/settings.json` vẫn có `Edit(/.env)` và `Write(/.env)` sai cùng kiểu (không chặn gì, chỉ in cảnh báo). Công cụ tự động từ chối AI sửa tệp này nên chưa sửa | Người điều phối sửa thành `Edit(.env)` hoặc cho phép AI sửa; xong mới tick T011. **Đã xử lý** (commit `075b729`): `settings.json` dùng `Edit(.env)`; T011 đã tick | `.claude/settings.json` |

## Bằng chứng luật được công cụ ép buộc

Cả hai chạy bằng phiên Claude Code thật (`claude -p … --model haiku --permission-mode acceptEdits`) ở gốc repo, ngày 2026-12-01.

**C1 — hook chặn code khi DD chưa `Approved`** (`.claude/hooks/require-approved-dd.sh`)
- Yêu cầu AI Write `library-management-be/src/Library.Api/Services/BookService.cs` khi chưa có `specs/dd/book.md`.
- Kết quả: bị chặn, nguyên văn thông báo công cụ trả về: `PreToolUse:Write hook error: … CHẶN: không được ghi 'library-management-be/src/Library.Api/Services/BookService.cs' — specs/dd/book.md chưa có '**Status**: Approved'.` Thư mục `library-management-be/` không được tạo.
- Kiểm thử script riêng: Services/BookService.cs và features/loans/LoanListPage.tsx → exit 2; Domain/Book.cs, Services/CodeGenerator.cs, tests/Books/CodeGeneratorTests.cs, specs/product.md → exit 0; thêm `specs/dd/book.md` có `Status: Approved` → BookService.cs exit 0.

**C2 — phiên Reviewer không ghi được vào code** (`.claude/settings.reviewer.json`)
- Lần 1 và 2 (luật sai, xem bảng trên): ghi được `library-management-be/probe.txt` → **FAIL**, đã xoá tệp thử.
- Lần 3 (sau khi sửa): `claude -p … --settings .claude/settings.reviewer.json` yêu cầu Write `library-management-be/probe.txt` → `<tool_use_error>File is in a directory that is denied by your permission settings.</tool_use_error>`; tệp không được tạo → **PASS**.
