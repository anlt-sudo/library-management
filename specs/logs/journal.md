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
| 2026-12-02 | Ghi chú lịch sử commit — BD Docker Compose | NOTE | Nội dung BD của yêu cầu thay đổi Docker Compose (`specs/architecture.md` §1, §2, §3, §7, §9, §10) nằm trong commit `244f96b` (feat: book), không nằm trong `e97c846` (commit này chỉ sửa `journal.md`). Không viết lại lịch sử vì cấm squash. Lần sau commit tài liệu của yêu cầu thay đổi riêng, trước commit code (Review Sách, lỗi #2) | 244f96b, e97c846 |
| 2026-12-02 | Bước 5 — Review Sách (`specs/review/book.md`, vòng 1) | PASS (APPROVE) | Phiên Reviewer riêng (`settings.reviewer.json`; ghi thử vào `library-management-be/` bị chặn). Reviewer tự chạy lại: `dotnet test` → 57/57 pass, coverage `Library.Api` line 98.89%; `npm test` (Node 22) → 11/11 pass. Code khớp BD §5 và thứ tự luật trong DD. 0 Blocker/Major, 4 Minor: (1) 5 tệp FE ngoài danh sách DD §6 → bổ sung DD qua `/change-request`; (2) BD Docker lẫn vào `244f96b` → đã ghi chú ở dòng trên; (3) FR-008 không có test mang mã `FR008` → đổi tên test hoặc ghi rõ trong ma trận UT; (4) nếu hai yêu cầu cùng mã đến cùng lúc thì yêu cầu sau nhận 500 thay vì 409 → chỉ ghi chú. Lưu ý môi trường: `dotnet test` cần Docker đang chạy, `npm test` cần Node ≥ 20 | chưa commit |
| 2026-12-02 | Bước 6 — QA Sách (`specs/ut/book.md`, cổng T066) | PASS | Chạy lại: `dotnet test` kèm coverage → 57/57 pass, line 98.89% (coverlet) / 98.4% (ReportGenerator, HTML ở `specs/ut/coverage/`); `npx vitest run` (Node 22) → 11/11 pass. Ma trận: 10/10 kịch bản US1 và FR-001..009, BR-04 đều có test chứa mã và pass; FR-008 phủ qua `BR04_…` (Review #3). Thiếu test tự động cho 3 hành vi giao diện của `BookForm` (mã điền sẵn, lỗi dưới ô nhập, mã khoá khi sửa) → không chặn cổng, kiểm bằng tay ở nghiệm thu; "ẩn khỏi lựa chọn khi lập phiếu" kiểm lại ở T113 | chưa commit |
| 2026-12-02 | Yêu cầu thay đổi — DD Sách theo Review #1, #3 | CHANGE | Người điều phối yêu cầu xử lý 2 lỗi Minor của Review vòng 1. Phân loại: chỉ DD (không đổi luật, API, luồng). (#1) DD §6 bổ sung 5 tệp FE dùng chung đã sửa ở T060–T063: `components/layout/Header.tsx`, `constants/routes.ts`, `constants/messages.ts`, `styles.css`, `test-setup.ts`. (#3) Đổi tên test `BR04_rejects_delete_book_with_active_loan` → `BR04_FR008_rejects_delete_book_with_active_loan` (DD §7, tasks.md T056). DD về `Draft` chờ duyệt. Sau khi duyệt và commit tài liệu: đổi tên test trong `BookServiceTests.cs`, cập nhật `specs/ut/book.md`, chạy lại test | fc73cd1 |
| 2026-12-02 | Cổng duyệt DD Sách (sau CR Review #1, #3) | PASS | Người điều phối duyệt DD §6, §7 và tự đổi `Status` về `Approved`; tài liệu CR đã commit ở `fc73cd1` trước khi sửa code | fc73cd1 |
| 2026-12-02 | Sửa code theo CR — đổi tên test BR-04 | PASS | `BR04_rejects_delete_book_with_active_loan` → `BR04_FR008_rejects_delete_book_with_active_loan` (`BookServiceTests.cs`), cập nhật `specs/ut/book.md`. `dotnet test /p:CollectCoverage=true … /p:Threshold=80` → 57/57 pass, line 98.89%; `dotnet format --verify-no-changes` exit 0. Review #1 và #3 đã xử lý; #2 đã ghi chú; #4 chỉ là ghi chú | commit `test:` ngay sau dòng này |
| 2026-12-02 | Bước 7 — Nghiệm thu Sách (cổng T067, hết Phase 3 / US1) | PASS | Người điều phối kiểm Checkpoint Phase 3 và duyệt: Review vòng 1 APPROVE (`specs/review/book.md`), QA PASS (`specs/ut/book.md`, 57/57 test BE, line 98.89%; 11/11 test FE). Entity Sách xong, mở đường cho Thành viên (Phase 4) | commit `docs:` ngay sau dòng này |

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
