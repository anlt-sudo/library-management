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
| 2026-12-01 | Bước 3 — DD Sách (`specs/dd/book.md`, cổng T049) | PASS | Người điều phối tự đổi `Status` thành `Approved`, không sửa nội dung DD (giữ 7 điểm DD tự chốt: thứ tự kiểm tra, mã phân biệt hoa thường, `quantity` sai kiểu → `INVALID_REQUEST`, `SearchAsync` trả kèm số phiếu, `NextCodeDto`, seed khi bảng `Books` trống, sửa `App.tsx`) | chưa commit |
| 2026-12-01 | Bước 4 — Code + UT Sách (cổng T064) | PASS | `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line` → `Passed! - Failed: 0, Passed: 57, Total: 57`; coverage `Library.Api` line 98.89%, branch 90%, method 98.24%. `npm test` → `Test Files 5 passed, Tests 11 passed`. `dotnet format --verify-no-changes` exit 0; `npx tsc -b` sạch; `npm run lint` exit 0. Chạy thật: seed 10 sách / 4 thể loại; tìm "tô hoài" ra B0001, B0002; next-code B0011; trùng mã → 409 `BOOK_CODE_DUPLICATE`; sửa, xoá → 404; proxy Vite `/api` hoạt động | chưa commit |
| 2026-12-01 | Yêu cầu thay đổi — backend chạy bằng Docker Compose | CHANGE | Người điều phối muốn chạy backend bằng `docker compose` cạnh `db`, dịch vụ `api` bật mặc định. Phân loại: chỉ BD (không đổi chức năng, API, luồng, test). Tệp ảnh hưởng: `specs/architecture.md` §1, §2, §3, §7, §9, §10, §11, §12; sau khi duyệt: `docker-compose.yml`, `library-management-be/Dockerfile`, `library-management-be/.dockerignore`, `.env.example`, `AGENTS.md` (Commands). Không entity nào phải review lại | chưa commit |
| 2026-12-01 | Cổng duyệt BD — backend chạy bằng Docker Compose | PASS | Người điều phối duyệt các mục BD đã sửa (§1, §2, §3, §7, §9–§12), gồm `TZ=Asia/Ho_Chi_Minh` cho container `api` | commit `docs:` ngay sau dòng này |

## AI làm sai và sửa flow

| Ngày | Lỗi AI | Cách sửa flow | Tệp đã sửa |
|------|--------|---------------|------------|
| 2026-12-01 | AI tạo tasks.md với tệp flow (`specs/README.md`, hook, `settings.reviewer.json`, `.claude/rules/`, `.lite/`) chưa có trong cây BD §3, vi phạm luật "task chỉ trỏ tới tệp có trong cây" | Bổ sung các tệp đó vào cây §3 và Decisions Log | `specs/architecture.md` |
| 2026-12-01 | AI trả lời bằng tiếng Anh dù người dùng viết tiếng Việt | Người dùng yêu cầu chuyển sang tiếng Việt và thêm luật vào `.claude/rules/`; AI lưu thêm vào bộ nhớ của công cụ | `.claude/rules/common-response-vi.md` |

| 2026-12-01 | `settings.reviewer.json` dùng `Write(...)` trong `deny`; Claude Code báo luật này bị bỏ qua (chỉ `Edit(...)` có tác dụng, và nó phủ cả Write) | Xoá các dòng `Write(...)`, giữ `Edit(...)`. Ghi chú: kiểm thử luật bằng phiên thật, không tin cấu hình đúng chỉ vì tệp hợp lệ | `.claude/settings.reviewer.json` |
| 2026-12-01 | Luật `Edit(/library-management-be/**)` không chặn gì: dấu `/` đầu được hiểu theo thư mục chứa tệp settings (`.claude/`), không phải gốc repo — phiên Reviewer thử vẫn ghi được `probe.txt` (2 lần) | Đổi sang đường dẫn tương đối gốc repo `Edit(library-management-be/**)`; chạy lại phiên thật và thấy bị chặn | `.claude/settings.reviewer.json` |
| 2026-12-01 | **Còn tồn đọng**: `.claude/settings.json` vẫn có `Edit(/.env)` và `Write(/.env)` sai cùng kiểu (không chặn gì, chỉ in cảnh báo). Công cụ tự động từ chối AI sửa tệp này nên chưa sửa | Người điều phối sửa thành `Edit(.env)` hoặc cho phép AI sửa; xong mới tick T011. **Đã xử lý** (commit `075b729`): `settings.json` dùng `Edit(.env)`; T011 đã tick | `.claude/settings.json` |

| 2026-12-01 | `ApiTests` (T026, Phase 1) truyền chuỗi kết nối bằng `ConfigureAppConfiguration`, nhưng `Program.cs` đọc chuỗi kết nối trước `builder.Build()` nên cấu hình này chưa có hiệu lực → mọi test API chạy trên **DB dev** (container `library-db`), không phải Testcontainers. Lộ ra ở Phase 3 khi test tạo sách B0901.. trong DB dev, làm seed không chạy | Đổi sang `builder.UseSetting(...)` kèm chú thích; xoá 3 dòng rác trong DB dev; kiểm lại: sau khi chạy test, DB dev vẫn 0 sách. Bài học cho Reviewer/QA: test tích hợp phải chứng minh nó **không** đụng DB dev | `tests/Library.Tests/Api/ApiTests.cs` |
| 2026-12-01 | Test FE "hiện ErrorBanner khi API lỗi" (T063) qua **nhầm** lần đầu: `Request` của Node không nhận URL tương đối nên mọi lời gọi API thất bại trước khi tới mock, và lỗi mạng cũng hiện `[INTERNAL_ERROR]` | Thêm `Request` ghép URL với `location.origin` vào `test-setup.ts`; test lỗi dùng thông báo riêng để chứng minh banner lấy từ phản hồi API | `library-management-fe/src/test-setup.ts`, `features/books/BookListPage.test.tsx` |

## Bằng chứng luật được công cụ ép buộc

Cả hai chạy bằng phiên Claude Code thật (`claude -p … --model haiku --permission-mode acceptEdits`) ở gốc repo, ngày 2026-12-01.

**C1 — hook chặn code khi DD chưa `Approved`** (`.claude/hooks/require-approved-dd.sh`)
- Yêu cầu AI Write `library-management-be/src/Library.Api/Services/BookService.cs` khi chưa có `specs/dd/book.md`.
- Kết quả: bị chặn, nguyên văn thông báo công cụ trả về: `PreToolUse:Write hook error: … CHẶN: không được ghi 'library-management-be/src/Library.Api/Services/BookService.cs' — specs/dd/book.md chưa có '**Status**: Approved'.` Thư mục `library-management-be/` không được tạo.
- Kiểm thử script riêng: Services/BookService.cs và features/loans/LoanListPage.tsx → exit 2; Domain/Book.cs, Services/CodeGenerator.cs, tests/Books/CodeGeneratorTests.cs, specs/product.md → exit 0; thêm `specs/dd/book.md` có `Status: Approved` → BookService.cs exit 0.

**C2 — phiên Reviewer không ghi được vào code** (`.claude/settings.reviewer.json`)
- Lần 1 và 2 (luật sai, xem bảng trên): ghi được `library-management-be/probe.txt` → **FAIL**, đã xoá tệp thử.
- Lần 3 (sau khi sửa): `claude -p … --settings .claude/settings.reviewer.json` yêu cầu Write `library-management-be/probe.txt` → `<tool_use_error>File is in a directory that is denied by your permission settings.</tool_use_error>`; tệp không được tạo → **PASS**.
