# Thư viện Sách Mini — Tasks

**Based on**: specs/product.md, specs/architecture.md | **Updated**: 2026-12-09 (Phase 8: CR năm xuất bản + bỏ phân trang)

**Viết tắt đường dẫn**:
- `API/` = `library-management-be/src/Library.Api/`
- `TEST/` = `library-management-be/tests/Library.Tests/`
- `FE/` = `library-management-fe/src/`

**Cổng duyệt** (theo đề và principles.md): mỗi phase của một entity đi theo thứ tự DD (duyệt) → Code + UT (test xanh) → Review (APPROVE, phiên riêng) → QA (đủ test, coverage ≥ 80%) → Nghiệm thu (commit). Task đánh dấu 🚦 là cổng: chỉ làm task sau khi cổng đạt, và mỗi cổng có một dòng trong `specs/logs/journal.md`.

---

## Phase 0 — Dựng flow AI (Bước 0 của đề)

**Goal**: đủ 5 vai, workflow/skill gọi lại được, ít nhất 2 luật được công cụ ép buộc, nhật ký có dấu vết các cổng đã qua. Không có code ứng dụng.

- [X] T001 Ghi nhật ký các cổng đã qua: principles 1.1.0, RD (`467182a`), BD (`70c3fa3`), theo mẫu `YYYY-MM-DD | Bước/Cổng | PASS/FAIL/CHANGE | Lý do | Commit` — specs/logs/journal.md
- [X] T002 [P] Tạo khung tệp so sánh: cùng một yêu cầu giao cho AI không có flow và có flow; tiêu chí so sánh (đúng BR, mã lỗi, test, phạm vi, số lần sửa) — specs/logs/comparison.md
- [X] T003 [P] Tạo thư mục chat log kèm hướng dẫn export và quy ước tên tệp theo phiên — _chat/README.md
- [X] T004 Cài speckit-lite cho Claude Code bằng `speckit-lite/install.sh . --agent claude`, giữ nguyên `specs/` đã có — .claude/skills/lite-*/, .lite/
- [X] T005 [P] Viết vai BA: đọc principles + đề; được làm / không được làm / đầu vào / đầu ra; chỉ ghi `specs/product.md` — .claude/agents/ba.md
- [X] T006 [P] Viết vai Architect: chỉ ghi `specs/architecture.md`; không viết code — .claude/agents/architect.md
- [X] T007 [P] Viết vai Dev: viết DD và code của đúng một entity; không sửa RD/BD; phải chạy test thật trước khi báo xong — .claude/agents/dev.md
- [X] T008 [P] Viết vai Reviewer: chỉ đọc code và tài liệu, chỉ ghi `specs/review/<entity>.md`, kết luận APPROVE hoặc REQUEST CHANGES kèm danh sách lỗi; checklist gồm khớp BD/DD, sửa ngoài phạm vi, không dùng `DateTime.Now` trong `Services/`/`Domain/` (FR-032), tên test có mã — .claude/agents/reviewer.md
- [X] T009 [P] Viết vai QA: lập ma trận kịch bản chấp nhận ↔ test, chạy test + coverage thật, chỉ ghi `specs/ut/` — .claude/agents/qa.md
- [X] T010 Viết hook chặn Edit/Write vào tệp code của một entity (nhận diện theo `Book`/`Member`/`Loan` trong đường dẫn) khi `specs/dd/<entity>.md` chưa có `**Status**: Approved` — .claude/hooks/require-approved-dd.sh
- [X] T011 Đăng ký hook ở `PreToolUse` cho `Edit|Write`; thêm `permissions.deny` cho lệnh nguy hiểm (`rm -rf`, `git push --force`, `git reset --hard`) và cho việc sửa `.env` — .claude/settings.json
- [X] T012 Viết cấu hình cho phiên Reviewer: deny `Edit`/`Write` trên `library-management-be/**`, `library-management-fe/**`, `specs/product.md`, `specs/architecture.md`, `specs/dd/**`, `specs/ut/**` — .claude/settings.reviewer.json
- [X] T013 Viết skill thêm entity: chạy lần lượt Bước 3–7 cho một entity truyền vào (DD → code + UT → nhắc mở phiên Reviewer → QA → nghiệm thu), dừng ở mỗi cổng — .claude/skills/add-entity/SKILL.md
- [X] T014 [P] Viết skill review: Reviewer đọc DD + diff của entity, ghi báo cáo theo mẫu cố định — .claude/skills/review-entity/SKILL.md
- [X] T015 [P] Viết skill xử lý yêu cầu thay đổi: sửa RD → BD → DD, ghi CHANGE vào nhật ký, commit tài liệu, rồi mới sửa code và test — .claude/skills/change-request/SKILL.md
- [X] T016 Viết README cho người đọc: sơ đồ flow, cách gọi từng skill/vai, cách mở phiên Reviewer (`claude --settings .claude/settings.reviewer.json`), bảng các luật được ép buộc — specs/README.md
- [X] T017 Cập nhật AGENTS.md: thêm 5 vai, thứ tự cổng duyệt, vị trí `dd/`, `review/`, `ut/`, `logs/`; giữ CLAUDE.md một dòng — AGENTS.md
- [X] T018 Thử và ghi bằng chứng 2 luật ép buộc: (1) ghi `API/Services/BookService.cs` khi chưa có DD → hook chặn; (2) phiên Reviewer sửa một tệp trong `library-management-be/` → bị từ chối — specs/logs/journal.md
- [X] T019 🚦 Cổng Bước 0: người điều phối duyệt flow, ghi nhật ký, commit — specs/logs/journal.md

**Checkpoint**: `/agents` liệt kê đủ 5 vai; gõ `/add-entity`, `/review-entity`, `/change-request`, `/lite-build` đều nhận lệnh; nhật ký có 4 dòng cổng (Bước 0, principles, RD, BD) và 2 dòng bằng chứng bị chặn.

---

## Phase 1 — Walking Skeleton

**Goal**: CSDL chạy trong Docker; backend và frontend khởi động được, có một test xanh mỗi bên, đúng cây thư mục §3.

- [X] T020 Tạo `docker-compose.yml` theo architecture §7, `.env.example` và `.gitignore` (bỏ `.env`, `bin/`, `obj/`, `node_modules/`, `TestResults/`, coverage tạm) — docker-compose.yml, .env.example, .gitignore
- [X] T021 Scaffold backend bằng các lệnh `dotnet new` ở architecture §2 — library-management-be/
- [X] T022 Thêm gói NuGet theo §2; xoá mẫu WeatherForecast; cố định `http://localhost:5080` — API/Library.Api.csproj, TEST/Library.Tests.csproj, API/Properties/launchSettings.json
- [X] T023 Tạo `BaseDto`, `ApiResponse<T>`, `ApiError` (architecture §3.1) — API/Dtos/Common/
- [X] T024 Tạo `GET /api/health` trả `ApiResponse` với `{ status: "ok" }` — API/Controllers/HealthController.cs
- [X] T025 Đọc chuỗi kết nối `ConnectionStrings:Library`, đăng ký `TimeProvider.System` — API/Program.cs, API/appsettings.json, API/appsettings.Development.json
- [X] T026 Tạo `PostgresFixture` (Testcontainers, `postgres:16`) và smoke test gọi `/api/health` qua `WebApplicationFactory` — TEST/TestSupport/PostgresFixture.cs, TEST/Api/ApiTests.cs
- [X] T027 [P] Tạo tool manifest và cài `dotnet-reportgenerator-globaltool` — .config/dotnet-tools.json
- [X] T028 Scaffold frontend bằng `npm create vite@latest library-management-fe -- --template react-ts`, cài các gói npm ở §2 — library-management-fe/
- [X] T029 Cấu hình proxy `/api` → `http://localhost:5080`, Vitest (jsdom) và smoke test render `App` — library-management-fe/vite.config.ts, FE/App.test.tsx
- [X] T030 [P] Tạo `config/env.ts` đọc `VITE_API_BASE_URL` và `.env.example` của frontend — FE/config/env.ts, library-management-fe/.env.example
- [X] T031 Tạo Redux store, `baseApi` RTK Query rỗng, `useAppDispatch`/`useAppSelector` — FE/app/store.ts, FE/api/baseApi.ts, FE/hooks/
- [X] T032 Dựng `AppLayout` (Sidebar + Header) theo §5.2 với biến CSS ở `:root`; 3 route trống `/books`, `/members`, `/loans`; `/` chuyển tới `/books` — FE/components/layout/, FE/styles.css, FE/App.tsx, FE/constants/routes.ts
- [X] T033 Ghi lệnh chạy, test, lint thật (`docker compose up -d db`, `dotnet run`, `dotnet test …`, `dotnet format --verify-no-changes`, `npm run dev`, `npm test`, `npm run lint`) vào mục Commands — AGENTS.md

**Checkpoint**: `docker compose up -d db` → `docker compose ps` báo `healthy`; `dotnet run --project src/Library.Api` → `curl localhost:5080/api/health` trả `{"success":true,...}`; `npm run dev` → `localhost:5173` hiện sidebar 3 mục; `dotnet test` và `npm test` đều xanh.

---

## Phase 2 — Foundation

**Goal**: phần dùng chung cho cả 4 story: 3 entity và DbContext, lớp nền repository/service, xử lý lỗi, sinh mã, "hôm nay", và các thành phần UI dùng chung.

- [X] T034 Tạo `BaseEntity` và 3 entity (data-model `Book.*`, `Member.*`, `Loan.*`), enum `LoanStatus` — API/Domain/
- [X] T035 Tạo `LibraryDbContext`: 3 `DbSet`, index unique `Book.Code`, `Member.Code`, `Loan.Code`, index unique có điều kiện `Member.Email` (chưa xoá), khoá ngoại không cascade; gọi `EnsureCreated()` khi khởi động — API/Data/LibraryDbContext.cs, API/Program.cs
- [X] T036 Tạo `ErrorCodes` và `ErrorMessages` với đủ 25 mã của bảng §5.3 — API/Errors/ErrorCodes.cs, API/Errors/ErrorMessages.cs
- [X] T037 Tạo `BusinessException` và `ErrorHandlingMiddleware` (map HTTP status theo §5.3, `INTERNAL_ERROR` cho lỗi lạ); trả `INVALID_REQUEST` khi model binding/JSON sai — API/Errors/, API/Program.cs
- [X] T038 Tạo `IBaseRepository<TEntity>` và `BaseRepository<TEntity>` (architecture §3.1) — API/Repositories/Interfaces/IBaseRepository.cs, API/Repositories/BaseRepository.cs
- [X] T039 [P] Tạo `IBaseService<TDto, TCreateRequest, TUpdateRequest>` — API/Services/Interfaces/IBaseService.cs
- [X] T040 Tạo `CodeGenerator` (mã kế tiếp theo tiền tố, tính cả bản ghi đã xoá, `CODE_EXHAUSTED` khi vượt 9999) — API/Services/CodeGenerator.cs
- [X] T041 Tạo `TestDb` (mỗi test một database riêng trên `PostgresFixture`) và helper `FakeTimeProvider` đặt "hôm nay" — TEST/TestSupport/
- [X] T042 Test `CodeGenerator`: mã đầu tiên, mã kế tiếp sau mã đã xoá, `CODE_EXHAUSTED` — TEST/Books/CodeGeneratorTests.cs
- [X] T043 Test xử lý lỗi qua API: dạng `ApiResponse` khi lỗi, `INVALID_REQUEST` với JSON sai kiểu, `INTERNAL_ERROR` không lộ chi tiết (FR030) — TEST/Api/ApiTests.cs
- [X] T044 [P] Tạo kiểu TS `ApiResponse`, `ApiError`, DTO; `baseApi` bóc `data`/`error`; hook `useApiError` — FE/api/types.ts, FE/api/baseApi.ts, FE/hooks/useApiError.ts
- [X] T045 [P] Tạo `uiSlice` (thông báo) và `ErrorBanner` hiện `[MÃ_LỖI] thông báo` — FE/app/uiSlice.ts, FE/components/ErrorBanner.tsx
- [X] T046 [P] Tạo `Modal`, `ConfirmDialog`, `FormField` (lỗi dưới ô nhập), `EmptyState`, `Pagination` (10 dòng/trang), `useDebounce`, `constants/messages.ts` — FE/components/, FE/hooks/useDebounce.ts, FE/constants/messages.ts
- [X] T047 Test FE: `ErrorBanner` hiện mã lỗi; `Pagination` chuyển trang — FE/components/ErrorBanner.test.tsx, FE/components/Pagination.test.tsx

**Checkpoint**: `dotnet run` tạo được 3 bảng trong PostgreSQL (`docker compose exec db psql -U library -c '\dt'`); `dotnet test` xanh gồm test CodeGenerator và test xử lý lỗi; `npm test` xanh.

---

## Phase 3 — US1: Quản lý sách (P1 · MVP) 🎯

**Goal**: thủ thư xem, tìm, lọc, thêm, sửa, xoá sách.
**Independent test**: chỉ với màn hình Sách, thêm một sách, tìm thấy nó, sửa số lượng rồi xoá nó.

- [X] T048 [US1] Viết DD Sách: luồng xử lý từng API, validate từng trường, thứ tự kiểm tra luật, danh sách tệp code và test sẽ tạo — specs/dd/book.md
- [X] T049 [US1] 🚦 Cổng DD: người điều phối duyệt, đặt `**Status**: Approved`, ghi nhật ký, commit — specs/dd/book.md, specs/logs/journal.md
- [X] T050 [P] [US1] Tạo `BookDto`, `CreateBookRequest`, `UpdateBookRequest` — API/Dtos/BookDtos.cs
- [X] T051 [US1] Tạo `IBookRepository` + `BookRepository`: `SearchAsync` (ILIKE tên/tác giả + thể loại, bỏ bản ghi đã xoá), `GetCategoriesAsync`, `CountActiveLoansAsync` — API/Repositories/Interfaces/IBookRepository.cs, API/Repositories/BookRepository.cs
- [X] T052 [US1] Tạo `IBookService` + `BookService` cho FR-001..FR-009 theo thứ tự trong DD (data-model `Book.Code`, `Book.Title`, `Book.Author`, `Book.Category`, `Book.Quantity`, `Book.IsDeleted`) — API/Services/Interfaces/IBookService.cs, API/Services/BookService.cs
- [X] T053 [US1] Tạo `BooksController` với 7 API sách ở §5.1; đăng ký DI — API/Controllers/BooksController.cs, API/Program.cs
- [X] T054 [US1] Test danh sách/tìm/lọc: `FR001_lists_books_with_available`, `FR002_*`, `FR003_*` — TEST/Books/BookServiceTests.cs
- [X] T055 [US1] Test thêm/sửa: `FR004_*` (mã điền sẵn, sai định dạng, trùng kể cả đã xoá), `FR005_*`, `FR006_code_not_editable`, `FR007_rejects_quantity_below_active_loans` — TEST/Books/BookServiceTests.cs
- [X] T056 [US1] Test xoá: `BR04_FR008_rejects_delete_book_with_active_loan`, `FR009_soft_deleted_book_hidden_but_kept_on_loans` — TEST/Books/BookServiceTests.cs
- [X] T057 [US1] Test API sách: mã HTTP 201/200/404/409 và `error.code` đúng §5.3 — TEST/Api/ApiTests.cs
- [X] T058 [US1] Seed khoảng 10 sách, 4 thể loại — API/Data/SeedData.cs, API/Program.cs
- [X] T059 [P] [US1] Tạo `booksApi` (list, categories, next-code, create, update, delete; tag `Books`) — FE/features/books/booksApi.ts
- [X] T060 [US1] Tạo `BookListPage`: bảng, ô tìm trên header (debounce), lọc thể loại, phân trang, trạng thái loading/rỗng/lỗi — FE/features/books/BookListPage.tsx
- [X] T061 [US1] Tạo `BookForm` (dialog 2 cột; mã điền sẵn, khoá khi sửa; lỗi theo trường) và nối nút Thêm/Sửa — FE/features/books/BookForm.tsx, FE/features/books/BookListPage.tsx
- [X] T062 [US1] Nối Xoá qua `ConfirmDialog`, hiện lỗi `BOOK_HAS_ACTIVE_LOANS` — FE/features/books/BookListPage.tsx
- [X] T063 [US1] Test FE: `BookListPage` hiện dòng sách và hiện ErrorBanner khi API lỗi — FE/features/books/BookListPage.test.tsx
- [X] T064 [US1] 🚦 Cổng Code + UT: chạy `dotnet test` (kèm coverage) và `npm test` thật, dán kết quả vào nhật ký — specs/logs/journal.md
- [X] T065 [US1] 🚦 Cổng Review: mở phiên Reviewer riêng, chạy `/review-entity book`; nếu REQUEST CHANGES thì Dev sửa và review lại tới khi APPROVE — specs/review/book.md
- [X] T066 [US1] 🚦 Cổng QA: ma trận 10 kịch bản chấp nhận US1 ↔ test, báo cáo coverage HTML — specs/ut/book.md, specs/ut/coverage/
- [X] T067 [US1] 🚦 Nghiệm thu: người điều phối kiểm checkpoint, ghi nhật ký, commit — specs/logs/journal.md

**Checkpoint**: mở `/books` thấy sách seed kèm số còn lại; tìm "tô hoài" ra đúng sách; lọc một thể loại; thêm sách với mã điền sẵn; sửa số lượng; xoá sách đó thì nó biến mất. ✅ MVP bắt đầu demo được từ đây.

---

## Phase 4 — US2: Quản lý thành viên (P1 · MVP) 🎯

**Goal**: thủ thư xem, tìm, thêm, sửa, xoá thành viên.
**Independent test**: chỉ với màn hình Thành viên, thêm một thành viên, tìm theo email, sửa họ tên rồi xoá.

- [X] T068 [US2] Viết DD Thành viên (luồng, validate, thứ tự kiểm tra luật, tệp và test sẽ tạo) — specs/dd/member.md
- [X] T069 [US2] 🚦 Cổng DD: duyệt, `**Status**: Approved`, ghi nhật ký, commit — specs/dd/member.md, specs/logs/journal.md
- [X] T070 [P] [US2] Tạo `MemberDto`, `CreateMemberRequest`, `UpdateMemberRequest` — API/Dtos/MemberDtos.cs
- [X] T071 [US2] Tạo `IMemberRepository` + `MemberRepository`: `SearchAsync` (ILIKE họ tên/email), `EmailExistsAsync`, `CountActiveLoansAsync` — API/Repositories/Interfaces/IMemberRepository.cs, API/Repositories/MemberRepository.cs
- [X] T072 [US2] Tạo `IMemberService` + `MemberService` cho FR-010..FR-016 theo DD (data-model `Member.Code`, `Member.FullName`, `Member.Email`, `Member.RegisteredDate`, `Member.IsDeleted`) — API/Services/Interfaces/IMemberService.cs, API/Services/MemberService.cs
- [X] T073 [US2] Tạo `MembersController` với 6 API thành viên ở §5.1; đăng ký DI — API/Controllers/MembersController.cs, API/Program.cs
- [X] T074 [US2] Test danh sách/tìm/thêm: `FR010_*`, `FR011_*`, `FR012_registered_date_is_today` (dùng FakeTimeProvider), `FR013_*` (email sai định dạng, trùng, chữ hoa/thường) — TEST/Members/MemberServiceTests.cs
- [X] T075 [US2] Test sửa/xoá: `FR014_*`, `BR04_FR015_rejects_delete_member_with_active_loan`, `FR016_*` — TEST/Members/MemberServiceTests.cs
- [X] T076 [US2] Test API thành viên: mã HTTP và `error.code` — TEST/Api/ApiTests.cs
- [X] T077 [US2] Seed khoảng 6 thành viên — API/Data/SeedData.cs
- [X] T078 [P] [US2] Tạo `membersApi` (tag `Members`) — FE/features/members/membersApi.ts
- [X] T079 [US2] Tạo `MemberListPage`: bảng, ô tìm trên header, phân trang, loading/rỗng/lỗi; Xoá qua `ConfirmDialog` — FE/features/members/MemberListPage.tsx
- [X] T080 [US2] Tạo `MemberForm` (dialog 2 cột; mã điền sẵn, khoá khi sửa; lỗi theo trường) — FE/features/members/MemberForm.tsx
- [X] T081 [US2] Test FE: `MemberForm` hiện lỗi `MEMBER_EMAIL_DUPLICATE` dưới ô email — FE/features/members/MemberForm.test.tsx
- [X] T082 [US2] 🚦 Cổng Code + UT: chạy test thật, dán kết quả — specs/logs/journal.md
- [X] T083 [US2] 🚦 Cổng Review: phiên Reviewer riêng, `/review-entity member`, lặp tới APPROVE — specs/review/member.md
- [X] T084 [US2] 🚦 Cổng QA: ma trận 8 kịch bản US2 ↔ test, coverage — specs/ut/member.md, specs/ut/coverage/
- [X] T085 [US2] 🚦 Nghiệm thu: ghi nhật ký, commit — specs/logs/journal.md

**Checkpoint**: mở `/members` thấy thành viên seed; tìm theo một phần email; thêm thành viên (ngày đăng ký là hôm nay); thử email trùng thì thấy `[MEMBER_EMAIL_DUPLICATE] …`; xoá thành viên mới thêm.

---

## Phase 5 — US3: Mượn và trả sách (P1 · MVP) 🎯

**Goal**: lập phiếu mượn với đủ BR-01..BR-03, ghi nhận trả sách.
**Independent test**: với một sách và một thành viên, lập phiếu (số còn lại giảm 1), ghi nhận trả (tăng lại); mọi vi phạm luật bị từ chối.

> DD Phiếu mượn viết một lần ở phase này và bao cả US3 lẫn US4. Review, QA và nghiệm thu của entity Phiếu mượn làm ở cuối Phase 6.

- [X] T086 [US3] Viết DD Phiếu mượn cho US3 + US4: luồng lập/trả/liệt kê, validate, **thứ tự kiểm tra luật khi lập phiếu** (vd. tồn tại → ngày → BR-03 → BR-01 → còn sách), tệp và test sẽ tạo — specs/dd/loan.md
- [X] T087 [US3] 🚦 Cổng DD: duyệt, `**Status**: Approved`, ghi nhật ký, commit — specs/dd/loan.md, specs/logs/journal.md
- [X] T088 [P] [US3] Tạo `LoanDto`, `CreateLoanRequest`, `ReturnLoanRequest` — API/Dtos/LoanDtos.cs
- [X] T089 [US3] Tạo `ILoanRepository` + `LoanRepository`: `ListAsync` (chưa lọc), `CountActiveByMemberAsync`, `HasOverdueAsync` — API/Repositories/Interfaces/ILoanRepository.cs, API/Repositories/LoanRepository.cs
- [X] T090 [US3] Cài cách tính trạng thái theo FR-027 với `today` truyền vào (data-model `Loan.Status`) — API/Domain/Loan.cs
- [X] T091 [US3] Tạo `ILoanService` + `LoanService.CreateAsync` cho FR-017..FR-023 theo thứ tự trong DD (data-model `Loan.LoanDate`, `Loan.DueDate`) — API/Services/Interfaces/ILoanService.cs, API/Services/LoanService.cs
- [X] T092 [US3] Cài `LoanService.ReturnAsync` cho FR-024, FR-025 (data-model `Loan.ReturnDate`) và `ListAsync` chưa lọc — API/Services/LoanService.cs
- [X] T093 [US3] Tạo `LoansController`: `GET /api/loans`, `POST /api/loans`, `POST /api/loans/{code}/return`; đăng ký DI — API/Controllers/LoansController.cs, API/Program.cs
- [X] T094 [US3] Test lập phiếu: `BR01_FR020_rejects_fourth_loan`, `BR02_FR019_due_date_is_loan_date_plus_14`, `BR03_FR021_rejects_when_member_has_overdue`, `FR017_default_loan_date_is_today`, `FR018_rejects_future_loan_date`, `FR022_rejects_when_no_copy_left`, `FR023_allows_second_copy_of_same_book` — TEST/Loans/LoanServiceTests.cs
- [X] T095 [US3] Test thứ tự kiểm tra luật khi vi phạm nhiều luật cùng lúc, đúng như DD — TEST/Loans/LoanServiceTests.cs
- [X] T096 [US3] Test trả sách: `FR024_*` (mặc định hôm nay, trước ngày mượn, sau hôm nay; số còn lại tăng lại), `FR025_rejects_return_twice` — TEST/Loans/LoanServiceTests.cs
- [X] T097 [US3] Test API phiếu: 201/200/404/409 và `error.code` — TEST/Api/ApiTests.cs
- [X] T098 [US3] Seed phiếu tính lùi từ `today`: 1 thành viên có 3 phiếu chưa trả (BR-01), 1 thành viên khác có phiếu quá hạn (BR-03), 1 sách hết cuốn, phiếu đã trả; 1 sách + 1 thành viên đã xoá mềm có phiếu đã trả — API/Data/SeedData.cs
- [X] T099 [P] [US3] Tạo `loansApi` (list, create, return); create/return làm mới tag `Loans`, `Books`, `Members` — FE/features/loans/loansApi.ts
- [X] T100 [US3] Tạo `LoanListPage` bản đầu: bảng tất cả phiếu, nút "+ Lập phiếu", nút "Trả sách" trên phiếu chưa trả, phân trang, loading/rỗng/lỗi — FE/features/loans/LoanListPage.tsx
- [X] T101 [US3] Tạo `LoanForm` (chọn thành viên, chọn sách kèm số còn lại, ngày mượn điền sẵn hôm nay; ErrorBanner trong dialog) — FE/features/loans/LoanForm.tsx
- [X] T102 [US3] Tạo `ReturnDialog` (ngày trả điền sẵn hôm nay) — FE/features/loans/ReturnDialog.tsx
- [X] T103 [US3] Test FE: `LoanForm` hiện `[LOAN_LIMIT_REACHED] …` khi API trả lỗi — FE/features/loans/LoanForm.test.tsx
- [X] T104 [US3] 🚦 Cổng Code + UT: chạy test thật, dán kết quả — specs/logs/journal.md

**Checkpoint**: trên `/loans`, lập phiếu cho thành viên chưa có phiếu → hạn trả = ngày mượn + 14, số còn lại của sách giảm 1; lập phiếu cho thành viên seed đã có 3 phiếu → `[LOAN_LIMIT_REACHED]`; cho thành viên có phiếu quá hạn → `[LOAN_MEMBER_HAS_OVERDUE]`; bấm "Trả sách" → phiếu thành Đã trả.

---

## Phase 6 — US4: Danh sách phiếu và theo dõi quá hạn (P2)

**Goal**: lọc phiếu theo trạng thái, phiếu quá hạn nổi bật; hoàn tất entity Phiếu mượn qua review, QA, nghiệm thu.
**Independent test**: với dữ liệu seed, lọc từng trạng thái và nhận ra ngay phiếu quá hạn.

- [X] T105 [US4] Thêm lọc `status` vào `LoanRepository.ListAsync` và `LoanService.ListAsync`; status lạ → `INVALID_REQUEST`; sắp mới nhất trước — API/Repositories/LoanRepository.cs, API/Services/LoanService.cs, API/Controllers/LoansController.cs
- [X] T106 [US4] Test trạng thái: `FR027_overdue_when_today_after_due_date`, `FR027_borrowing_on_due_date`, `FR027_returned_late_is_returned` — TEST/Loans/LoanStatusTests.cs
- [X] T107 [US4] Test lọc và seed: `FR028_filters_by_status`, `FR031_seed_has_overdue_loan` — TEST/Loans/LoanServiceTests.cs
- [X] T108 [P] [US4] Tạo `Tabs`, `StatusBadge`, nhãn và kiểu hiển thị trạng thái — FE/components/Tabs.tsx, FE/components/StatusBadge.tsx, FE/constants/loanStatus.ts
- [X] T109 [US4] Thêm hàng tab Tất cả / Đang mượn / Quá hạn / Đã trả, cột trạng thái, tô nổi bật dòng Quá hạn (FR-029) — FE/features/loans/LoanListPage.tsx, FE/features/loans/loansApi.ts
- [X] T110 [US4] Test FE: dòng Overdue có lớp nổi bật; đổi tab gọi API với đúng `status` — FE/features/loans/LoanListPage.test.tsx
- [X] T111 [US4] 🚦 Cổng Code + UT: chạy test thật, dán kết quả — specs/logs/journal.md
- [X] T112 [US4] 🚦 Cổng Review entity Phiếu mượn (US3 + US4): phiên Reviewer riêng, `/review-entity loan`, lặp tới APPROVE — specs/review/loan.md
- [X] T113 [US4] 🚦 Cổng QA: ma trận 15 kịch bản US3 + US4 ↔ test, coverage ≥ 80% — specs/ut/loan.md, specs/ut/coverage/
- [X] T114 [US4] 🚦 Nghiệm thu entity Phiếu mượn: ghi nhật ký, commit — specs/logs/journal.md

**Checkpoint**: mở `/loans` thấy ít nhất 1 dòng tô đỏ mà không cần lọc; tab Quá hạn chỉ còn phiếu quá hạn; tab Đã trả có phiếu đã trả của sách/thành viên đã xoá, vẫn hiện đủ tên.

---

## Phase 7 — Yêu cầu thay đổi: frontend chạy bằng Docker Compose

**Goal**: `docker compose up -d --build` bật cả `db`, `api` và `web`; người chấm chỉ cần Docker để dùng app (architecture §2, §7, §9; nhật ký 2026-12-02). Không sửa code trong `FE/`.

- [X] T121 🚦 Cổng duyệt BD (architecture §2, §3, §7, §9–§11): người điều phối duyệt, ghi nhật ký, commit chỉ tài liệu `docs:` — specs/architecture.md, specs/tasks.md, specs/logs/journal.md
- [X] T122 [P] Tạo Dockerfile hai tầng (`node:22-alpine` → `npm ci` → `npm run build`; `nginx:alpine` copy `dist/` và `nginx.conf`) và `.dockerignore` (bỏ `node_modules/`, `dist/`, `.env`) theo architecture §7 — library-management-fe/Dockerfile, library-management-fe/.dockerignore
- [X] T123 [P] Viết cấu hình nginx: phục vụ `/usr/share/nginx/html`, proxy `/api/` → `http://api:5080`, `try_files $uri /index.html` theo architecture §7 — library-management-fe/nginx.conf
- [X] T124 Thêm dịch vụ `web` (`build: ./library-management-fe`, `container_name: library-web`, `depends_on: api`, cổng `${WEB_PORT:-8080}:80`) và `WEB_PORT=8080` — docker-compose.yml, .env.example
- [X] T125 [P] Cập nhật README: Docker là yêu cầu duy nhất để chạy app, cách chạy cả app bằng compose (`http://localhost:8080`), Node chỉ cần khi sửa/test FE, `docker compose up -d --build web` sau khi sửa FE — README.md
- [X] T126 Chạy thật `docker compose up -d --build`, kiểm Checkpoint bên dưới, dán kết quả; commit code riêng sau commit tài liệu — specs/logs/journal.md

**Checkpoint**: `docker compose up -d --build` → `docker compose ps` báo `library-db` healthy, `library-api` và `library-web` đang chạy; `curl localhost:8080/api/health` trả `{"success":true,...}`; mở `http://localhost:8080/loans` rồi tải lại trang vẫn thấy màn hình Phiếu mượn với dữ liệu seed; `npm run dev` vẫn chạy song song ở 5173.

---

## Phase 8 — Yêu cầu thay đổi: năm xuất bản của sách và bỏ phân trang

**Goal**: sách có năm xuất bản không bắt buộc (FR-033), danh sách sách hiển thị và sắp được theo năm (FR-034), cả 3 màn hình không còn phân trang (product.md §7, OQ-12). Theo DD `book.md` (§1–§7), `member.md` §5, `loan.md` §5 đã duyệt; architecture §4, §5.1–§5.3, §9, §11 ngày 2026-12-09; nhật ký 2026-12-09.
**Independent test**: chỉ với màn hình Sách, thêm sách có năm 1952, thêm sách không có năm, thử năm "abc" thấy `[BOOK_PUBLISHED_YEAR_INVALID]` dưới ô năm, bấm tiêu đề "Năm XB" thấy sách không có năm luôn ở cuối.

- [X] T127 [US1] 🚦 Cổng tài liệu CR: RD → BD → DD book/member/loan, người điều phối duyệt, DD `Approved`, ghi nhật ký, commit chỉ tài liệu `3e005df` — specs/product.md, specs/architecture.md, specs/dd/, specs/logs/journal.md
- [X] T128 [P] [US1] Thêm `int? PublishedYear` vào `Book` (data-model `Book.PublishedYear`) và enum `BookSort { Code, YearAsc, YearDesc }` — API/Domain/Book.cs, API/Domain/BookSort.cs
- [X] T129 [P] [US1] Thêm mã `BOOK_PUBLISHED_YEAR_INVALID` và thông báo (`{n}` = năm hiện tại) theo architecture §5.3 — API/Errors/ErrorCodes.cs, API/Errors/ErrorMessages.cs
- [X] T130 [US1] Thêm `PublishedYear` vào `BookDto` (`int?`) và `CreateBookRequest`/`UpdateBookRequest` (`JsonElement?`) theo DD §1.1 — API/Dtos/BookDtos.cs
- [X] T131 [US1] Thêm tham số `BookSort sort` vào `SearchAsync`, sắp trong SQL theo DD §1.2 (không có năm cuối, cùng năm theo mã) — API/Repositories/Interfaces/IBookRepository.cs, API/Repositories/BookRepository.cs
- [X] T132 [US1] `BookService`: thêm `TimeProvider`; phân tích và kiểm tra `publishedYear` theo DD §2 (thứ tự trường `… category → publishedYear → quantity`); gán năm ở Create/Update (null = xoá năm); đổi `sort` chuỗi → `BookSort`, sort lạ → `INVALID_REQUEST`; sửa chỗ dựng `BookService` trong test — API/Services/Interfaces/IBookService.cs, API/Services/BookService.cs, TEST/Books/BookServiceTests.cs
- [X] T133 [US1] `BooksController`: nhận query `sort` cho `GET /api/books` theo architecture §5.1 — API/Controllers/BooksController.cs
- [X] T134 [US1] Test năm xuất bản: `FR033_*` (8 test ở DD §7: số và chuỗi, không bắt buộc, biên 1900/năm hiện tại, ngoài khoảng, không phải số nguyên, cận trên theo `FakeTimeProvider`, sửa/xoá năm, thứ tự lỗi) — TEST/Books/BookServiceTests.cs
- [X] T135 [US1] Test sắp xếp: `FR034_*` (5 test ở DD §7: mặc định theo mã, tăng/giảm có không năm cuối, kết hợp tìm + lọc, sort lạ) — TEST/Books/BookServiceTests.cs
- [X] T136 [US1] Test API: `Books_post_invalid_year_returns_400_with_field`, `Books_get_with_sort_returns_ordered` — TEST/Api/ApiTests.cs
- [X] T137 [US1] Seed năm xuất bản cho `B0001..B0010` theo bảng DD §4 (B0004, B0009 để trống) — API/Data/SeedData.cs
- [X] T138 [P] [US1] Thêm `publishedYear` vào kiểu `BookDto` và tham số `sort` vào `getBooks` (bỏ khi sắp theo mã) — FE/api/types.ts, FE/features/books/booksApi.ts
- [X] T139 [US1] `BookListPage`: cột "Năm XB" (`—` khi không có), tiêu đề cột là nút đổi vòng mã → ▲ → ▼ (`aria-sort`), giữ tìm/lọc; bỏ `Pagination` — FE/features/books/BookListPage.tsx, FE/constants/messages.ts
- [X] T140 [US1] `BookForm`: ô "Năm xuất bản" `type="number"`, `validity.badInput` → gửi `"invalid"`, rỗng → `null`, sửa thì điền sẵn năm theo DD §5 — FE/features/books/BookForm.tsx
- [X] T141 [US1] Test FE: cột Năm XB, bấm tiêu đề đổi `sort`, hiện đủ 12 dòng không phân trang, gõ chữ ở ô năm báo lỗi dưới ô (DD §7) — FE/features/books/BookListPage.test.tsx
- [X] T142 [P] [US2] Bỏ phân trang ở `MemberListPage`, hiện toàn bộ kết quả (DD member §5) — FE/features/members/MemberListPage.tsx
- [X] T143 [P] [US4] Bỏ phân trang ở `LoanListPage`, giữ tab trạng thái (DD loan §5) — FE/features/loans/LoanListPage.tsx
- [X] T144 [US1] Xoá `Pagination` và test của nó khi không còn nơi dùng; bỏ lớp CSS chỉ dùng cho phân trang — FE/components/Pagination.tsx, FE/components/Pagination.test.tsx, FE/styles.css
- [X] T145 [P] [US1] README: sau khi đổi schema chạy `docker compose down -v` rồi `up -d --build` (architecture §9) — README.md
- [X] T146 [US1] 🚦 Cổng Code + UT: chạy thật `dotnet test` (kèm coverage ≥ 80%) và `npm test`; `docker compose down -v && docker compose up -d --build` rồi kiểm Checkpoint; dán kết quả vào nhật ký — specs/logs/journal.md
- [ ] T147 [US1] 🚦 Cổng Review Sách: phiên Reviewer riêng (`--settings .claude/settings.reviewer.json`), `/review-entity book`; REQUEST CHANGES thì Dev sửa và review lại tới khi APPROVE — specs/review/book.md
- [ ] T148 [US2] 🚦 Cổng Review Thành viên và Phiếu mượn (phần bỏ phân trang): `/review-entity member`, `/review-entity loan` ở phiên riêng — specs/review/member.md, specs/review/loan.md
- [ ] T149 [US1] 🚦 Cổng QA: ma trận 14 kịch bản chấp nhận US1 ↔ test, coverage HTML mới; cập nhật UT member/loan nếu test FE đổi — specs/ut/book.md, specs/ut/member.md, specs/ut/loan.md, specs/ut/coverage/
- [ ] T150 [US1] 🚦 Nghiệm thu: người điều phối kiểm Checkpoint, ghi nhật ký, commit code riêng sau commit tài liệu `3e005df` — specs/logs/journal.md

**Checkpoint**: `docker compose down -v && docker compose up -d --build`, mở `http://localhost:8080/books` → cột "Năm XB" hiện năm, B0004 và B0009 hiện `—`, cả 10+ sách trên một trang không có nút trang; bấm "Năm XB" một lần → 1936, 1941, 1943, 1952 (B0002 trước B0006)…, B0004/B0009 ở cuối; bấm lần nữa → 1988 (B0005 trước B0008) đầu, B0004/B0009 vẫn cuối; tìm "tô hoài" rồi sắp → chỉ 2 sách, đúng thứ tự; thêm sách năm "abc" hoặc 1899 → `[BOOK_PUBLISHED_YEAR_INVALID] Năm xuất bản phải là số nguyên từ 1900 đến 2026.` dưới ô năm; sửa sách xoá trắng năm → lưu được, hiện `—`; `/members` và `/loans` không còn phân trang. `dotnet test` và `npm test` xanh.

---

## Phase 9 — Polish

- [X] T115 [P] Viết README: yêu cầu (Docker, .NET 8 SDK, Node 20+), cài, chạy app, chạy test và coverage, xoá dữ liệu — README.md
- [X] T116 [P] Rà trạng thái loading/rỗng/lỗi trên 3 màn hình và 4 dialog; menu ngang khi màn hình < 768px — FE/features/, FE/components/layout/, FE/styles.css
- [ ] T117 Chạy thí nghiệm so sánh không flow vs có flow, ghi kết quả và chỉ ra flow đã giúp gì — specs/logs/comparison.md
- [ ] T118 Chạy `/lite-check include code`, sửa lệch (qua `/change-request` nếu đụng RD/BD/DD) — —
- [ ] T119 Chạy lại toàn bộ Checkpoint ở trên và lệnh coverage cuối; cập nhật báo cáo coverage — specs/ut/coverage/
- [ ] T120 Export chat log của mọi phiên vào thư mục `_chat/` — _chat/

---

## Dependencies

Phase 0 (flow) → Phase 1 (skeleton) → Phase 2 (foundation) → US1 → US2 → US3 → US4 → Phase 7 (CR frontend trong compose) → Phase 8 (CR năm xuất bản + bỏ phân trang) → Polish.

- Phase 7: T121 (cổng BD + commit tài liệu) phải xong trước T122–T126. T122, T123, T125 làm song song được; T124 cần T122 (thư mục build có Dockerfile); T126 cần T122–T125. T118 (lite-check) và T119 (chạy lại checkpoint) của Polish chạy sau Phase 7 để phủ cả dịch vụ `web`.
- Phase 8: T127 (cổng tài liệu, đã commit `3e005df`) xong trước mọi task code. T128, T129 song song; T130 cần T128; T131 cần T128; T132 cần T129–T131; T133 cần T132; T134–T136 cần T132–T133; T137 cần T128. FE: T138 song song với BE; T139, T140 cần T138; T141 cần T139–T140; T142, T143 song song; T144 cần T139, T142, T143. Cổng: T146 cần T128–T145 → T147, T148 (phiên Reviewer riêng) → T149 → T150. Polish (T117–T120) chạy sau Phase 8 để số test và coverage cuối phủ cả CR này.

- Thứ tự entity Sách → Thành viên → Phiếu mượn là bắt buộc theo đề, nên US1–US4 làm tuần tự dù về kỹ thuật US1 và US2 độc lập.
- US3 cần sách và thành viên có thật để demo (US1, US2). US4 dùng `LoansController` và `LoanListPage` của US3.
- **Yêu cầu thay đổi** của người ra đề (đã nhận 2026-12-09, xử lý ở Phase 8): chạy `/change-request` → sửa product.md → architecture.md → `specs/dd/*.md` → commit tài liệu → `/lite-tasks` nối thêm task → `/lite-build`.
- **Câu hỏi mở OQ-01..OQ-05** (product.md §9): nếu có câu trả lời khác giả định thì cũng đi qua `/change-request`.

## Progress

- Done: 142 / 150 (Phase 0–7 xong; Phase 8 CR năm xuất bản + bỏ phân trang: T127–T146 xong (code BE + FE, cổng Code + UT PASS: 183/183 BE, 16/16 FE, coverage 97.73%); còn T147–T150 (Review, QA, nghiệm thu); Phase 9 Polish: T115 README, T116 rà UI xong; còn T117 thí nghiệm so sánh → T118 lite-check → T119 chạy lại checkpoint + coverage → T120 export chat)
