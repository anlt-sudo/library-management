# Thư viện Sách Mini — Architecture

**Status**: Draft | **Created**: 2026-12-01 | **Updated**: 2026-12-09 (yêu cầu thay đổi: năm xuất bản của sách; bỏ phân trang)
**Based on**: specs/product.md, specs/principles.md

> Tệp này đóng vai trò **BD (Basic Design)**: kiến trúc (§1–3), thiết kế DB (§4), danh sách API và màn hình (§5), bảng mã lỗi (§5.3).

## 1. Summary

Ứng dụng gồm hai phần chạy cục bộ. Backend là ASP.NET Core Web API (.NET 8), lưu dữ liệu trong PostgreSQL qua EF Core. PostgreSQL, backend và frontend chạy được bằng Docker Compose (backend cũng chạy được bằng `dotnet run`, frontend bằng `npm run dev` khi phát triển). Frontend là SPA React + TypeScript dựng bằng Vite, quản lý trạng thái bằng Redux Toolkit (RTK Query cho dữ liệu từ API). Giao diện theo bộ mẫu trong `specs/ui-templates/`. Toàn bộ luật nghiệp vụ (BR-01..BR-04, FR-004..FR-025) nằm trong lớp service của backend và được unit test trực tiếp. Ngày "hôm nay" lấy từ `TimeProvider` được inject, nên test thay được. Frontend chỉ hiển thị và gửi yêu cầu, không tự kiểm tra luật nghiệp vụ.

## 2. Stack

| Concern | Choice (version) | Why | Rejected alternatives |
|---------|------------------|-----|------------------------|
| Language / runtime BE | C# trên .NET 8 (LTS) | Người dùng chọn. Có sẵn `TimeProvider` để inject "hôm nay" (FR-032) và `DateOnly` cho ngày mượn/trả | .NET 9/10 — người dùng chỉ định .NET 8 |
| Framework BE | ASP.NET Core Web API, dùng Controllers | Cấu trúc rõ Controller → Service, dễ đối chiếu với danh sách API ở §5 | Minimal API — gom route vào `Program.cs`, khó review theo entity |
| Storage | PostgreSQL 16 (image `postgres:16`) qua EF Core 8 + Npgsql | Người dùng chọn. Chạy bằng `docker compose`, không cài trực tiếp lên máy. Hỗ trợ `date`, index unique có điều kiện và `ILIKE` cho tìm kiếm không phân biệt hoa thường | SQLite — lựa chọn trước đó, đổi theo yêu cầu người dùng; SQL Server — image nặng, không có yêu cầu |
| Tạo schema | `Database.EnsureCreated()` + seed khi khởi động | Ít bước nhất: không cần công cụ `dotnet-ef`, không có thư mục migrations | EF Migrations — cần khi có dữ liệu thật phải giữ qua các phiên bản; ở đây xoá DB là tạo lại được |
| Language / runtime FE | TypeScript trên Node 20 LTS trở lên | Người dùng chọn TS. Vite hiện tại cần Node ≥ 18 | JavaScript thuần — người dùng chỉ định TS |
| Framework FE | React (bản ổn định mà `create-vite` sinh ra) + React Router | Người dùng chọn React. Router cho 3 màn hình | Next.js — có SSR/server, thừa cho SPA một người dùng |
| State FE | Redux Toolkit + RTK Query | Người dùng chọn Redux. RTK Query là cách Redux chính thức khuyến nghị để gọi API, tự cache và làm mới sau khi thêm/sửa/xoá | Redux thuần + thunk — phải tự viết loading/error/cache cho từng API |
| UI | CSS thuần trong `styles.css` (biến CSS theo §5.2), không dùng thư viện UI | Bám mẫu `specs/ui-templates/` bằng một bộ biến màu/bo góc; 3 màn hình bảng + form không cần thêm phụ thuộc | MUI/Ant Design — phải ghi đè nhiều để giống mẫu; Tailwind — thêm build step và cú pháp riêng |
| Auth | Không có | Ngoài phạm vi (product.md §7) | — |
| Testing BE | xUnit + Testcontainers (PostgreSQL thật) + coverlet.msbuild (ngưỡng 80%) + ReportGenerator | xUnit là mẫu `dotnet new xunit` chính thức. Testcontainers tự bật một container PostgreSQL khi chạy test, nên test chạy trên đúng CSDL của app (ILIKE, index có điều kiện, kiểu `date`). coverlet.msbuild làm `dotnet test` **thất bại** khi coverage < 80%, nên ngưỡng được công cụ ép buộc | coverlet.collector — chỉ đo, không chặn khi dưới ngưỡng |
| Testing FE | Vitest + React Testing Library | Chạy chung cấu hình Vite, không cần cấu hình Jest riêng | Jest — phải cấu hình thêm cho TS + Vite |
| Hosting / deploy | Chạy cục bộ: `docker compose up -d` bật PostgreSQL (`db`), backend (`api`, image build từ `library-management-be/Dockerfile`: `mcr.microsoft.com/dotnet/sdk:8.0` để publish, `mcr.microsoft.com/dotnet/aspnet:8.0` để chạy) và frontend (`web`, image build từ `library-management-fe/Dockerfile`: `node:22-alpine` để `npm run build`, `nginx:alpine` phục vụ tệp tĩnh và proxy `/api`). Khi sửa code backend vẫn dùng được `docker compose up -d db` + `dotnet run`; khi sửa code frontend vẫn dùng được `npm run dev` | Người dùng yêu cầu chạy backend (updated 2026-12-01) rồi frontend (updated 2026-12-02) bằng Docker Compose: người chấm chỉ cần Docker để chạy cả app, không cần cài .NET SDK hay Node | Chỉ đóng gói CSDL, rồi CSDL + backend — các lựa chọn trước đó, thay theo yêu cầu người dùng; Vite dev server trong container — phải sửa `vite.config.ts` để proxy tới `api`, image nặng hơn |
| Package manager | npm (FE), NuGet qua `dotnet` CLI (BE) | Đi kèm sẵn với Node và .NET SDK | pnpm/yarn — phải cài thêm |

**Scaffold with**:

```bash
# Backend
dotnet new sln -n LibraryManagement -o library-management-be
dotnet new webapi -n Library.Api -o library-management-be/src/Library.Api --use-controllers --framework net8.0
dotnet new xunit -n Library.Tests -o library-management-be/tests/Library.Tests --framework net8.0
dotnet sln library-management-be/LibraryManagement.sln add library-management-be/src/Library.Api library-management-be/tests/Library.Tests
dotnet add library-management-be/tests/Library.Tests reference library-management-be/src/Library.Api

# Frontend
npm create vite@latest library-management-fe -- --template react-ts
```

Gói NuGet thêm sau scaffold:
- `Library.Api`: `Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.11 (cùng major với EF Core 8). Gỡ `Swashbuckle.AspNetCore` mà template `webapi` thêm sẵn (không có Swagger trong phạm vi).
- `Library.Tests`: `coverlet.msbuild` (gỡ `coverlet.collector` có sẵn trong template xunit), `Microsoft.AspNetCore.Mvc.Testing` 8.0.34, `Microsoft.Extensions.TimeProvider.Testing`, `Testcontainers.PostgreSql`.

Gói npm thêm sau scaffold:
- `@reduxjs/toolkit`, `react-redux`, `react-router-dom`.
- Dev: `vitest`, `@testing-library/react`, `@testing-library/dom` (peer dependency bắt buộc của `@testing-library/react`), `@testing-library/jest-dom`, `jsdom`.
- Lint FE dùng `oxlint` (`npm run lint`) do `create-vite` hiện tại sinh sẵn; test chạy bằng `npm test` = `vitest run`.

Công cụ cục bộ: `dotnet-reportgenerator-globaltool`, khai báo trong `.config/dotnet-tools.json` (`dotnet new tool-manifest`).

## 3. Project Structure

```text
library-management/
├── AGENTS.md                      # tự nạp: trỏ về specs/
├── CLAUDE.md                      # "See @AGENTS.md."
├── README.md                      # cài, chạy app, chạy test
├── .gitignore                     # có .env
├── .env.example                   # POSTGRES_DB, POSTGRES_USER, POSTGRES_PASSWORD, POSTGRES_PORT, API_PORT, WEB_PORT, TZ
├── docker-compose.yml             # dịch vụ db (PostgreSQL), api (backend) và web (frontend), xem §7
├── .config/dotnet-tools.json      # reportgenerator (local tool)
├── .claude/                       # cấu hình công cụ (Bước 0 của flow)
│   ├── settings.json              # permissions + hooks (luật ép buộc)
│   ├── settings.reviewer.json     # quyền cho phiên Reviewer: cấm sửa code và tài liệu, chỉ ghi specs/review/
│   ├── hooks/
│   │   └── require-approved-dd.sh # chặn ghi code của entity khi DD chưa Approved
│   ├── rules/                     # luật bổ sung của người dùng (vd. trả lời tiếng Việt)
│   ├── agents/                    # ba, architect, dev, reviewer, qa
│   └── skills/                    # lite-*, add-entity, review-entity, change-request
├── .lite/                         # templates + commands do speckit-lite/install.sh cài
├── docs/
│   └── Bài_tập_sử_dụng_AI.md      # đề bài
├── specs/
│   ├── README.md                  # cho người đọc: flow, cách dùng, điểm kiểm soát AI
│   ├── principles.md              # luật cứng
│   ├── product.md                 # RD
│   ├── architecture.md            # BD (tệp này)
│   ├── tasks.md                   # danh sách task theo phase
│   ├── ui-templates/              # ảnh mẫu giao diện (tham chiếu cho §5.2)
│   ├── dd/                        # DD: book.md, member.md, loan.md
│   ├── review/                    # Code Review Report: book.md, member.md, loan.md
│   ├── ut/                        # UT: book.md, member.md, loan.md + coverage/
│   └── logs/                      # journal.md, comparison.md, evaluation.md
├── _chat/                         # chat log mọi phiên (README.md, export_chat.py, index.md, <phiên>/ = <phiên>.md + raw/)
├── scripts/
│   └── test-coverage.sh           # chạy test BE + FE, in tổng coverage ra terminal, ghi test-output.txt
├── library-management-be/
│   ├── LibraryManagement.sln
│   ├── Dockerfile                 # image backend cho dịch vụ api (build nhiều tầng: sdk:8.0 → aspnet:8.0)
│   ├── .dockerignore              # bỏ bin/, obj/, tests/, TestResults/ khỏi build context
│   ├── src/Library.Api/
│   │   ├── Program.cs             # DI (repository, service, TimeProvider), DbContext, middleware lỗi, seed
│   │   ├── appsettings.json       # không chứa chuỗi kết nối
│   │   ├── appsettings.Development.json   # ConnectionStrings:Library trỏ tới db của docker-compose
│   │   ├── Properties/launchSettings.json   # cố định http://localhost:5080
│   │   ├── Controllers/           # BooksController, MembersController, LoansController, HealthController
│   │   ├── Services/
│   │   │   ├── Interfaces/        # IBaseService, IBookService, IMemberService, ILoanService
│   │   │   ├── BookService.cs
│   │   │   ├── MemberService.cs
│   │   │   ├── LoanService.cs
│   │   │   └── CodeGenerator.cs       # Next(prefix, maxCode, kind), NextAsync(repository, prefix, kind)
│   │   ├── Repositories/
│   │   │   ├── Interfaces/        # IBaseRepository, IBookRepository, IMemberRepository, ILoanRepository
│   │   │   ├── BaseRepository.cs
│   │   │   ├── BookRepository.cs
│   │   │   ├── MemberRepository.cs
│   │   │   └── LoanRepository.cs
│   │   ├── Domain/                # BaseEntity, Book, Member, Loan, LoanStatus, BookSort
│   │   ├── Dtos/
│   │   │   ├── Common/            # BaseDto, ApiResponse, ApiError
│   │   │   ├── BookDtos.cs        # BookDto, CreateBookRequest, UpdateBookRequest
│   │   │   ├── MemberDtos.cs      # MemberDto, CreateMemberRequest, UpdateMemberRequest
│   │   │   └── LoanDtos.cs        # LoanDto, CreateLoanRequest, ReturnLoanRequest
│   │   ├── Errors/                # ErrorCodes, ErrorMessages, BusinessException, ErrorHandlingMiddleware
│   │   └── Data/                  # LibraryDbContext, SeedData
│   └── tests/Library.Tests/
│       ├── TestSupport/           # PostgresFixture (Testcontainers), TestDb (tạo DB riêng cho mỗi test), FakeTimeProvider helpers
│       ├── Books/                 # BookServiceTests
│       ├── Members/               # MemberServiceTests
│       ├── Loans/                 # LoanServiceTests, LoanStatusTests
│       └── Api/                   # ApiTests (WebApplicationFactory: mã HTTP + dạng ApiResponse)
└── library-management-fe/
    ├── package.json
    ├── Dockerfile                 # image frontend cho dịch vụ web (build nhiều tầng: node:22-alpine → nginx:alpine)
    ├── .dockerignore              # bỏ node_modules/, dist/, .env khỏi build context
    ├── nginx.conf                 # phục vụ dist/, proxy /api → http://api:5080, fallback SPA về index.html
    ├── .env.example               # VITE_API_BASE_URL=/api
    ├── vite.config.ts             # proxy /api → http://localhost:5080; cấu hình vitest
    ├── index.html
    └── src/
        ├── main.tsx
        ├── App.tsx                # layout + routes
        ├── test-setup.ts          # nạp jest-dom cho Vitest
        ├── styles.css
        ├── app/                   # store.ts, uiSlice.ts (thông báo lỗi/thành công)
        ├── config/                # env.ts: đọc VITE_API_BASE_URL (mặc định /api)
        ├── constants/             # routes.ts (đường dẫn màn hình), loanStatus.ts (nhãn tiếng Việt + kiểu hiển thị), messages.ts (chuỗi giao diện)
        ├── hooks/                 # useAppDispatch/useAppSelector (có kiểu), useDebounce (ô tìm kiếm), useApiError (lỗi RTK Query → ApiError)
        ├── api/                   # baseApi.ts (RTK Query, bóc ApiResponse), types.ts (ApiResponse, ApiError, DTO)
        ├── components/
        │   ├── layout/            # AppLayout, Sidebar, Header
        │   └── …                  # Tabs, StatusBadge, FormField, Modal, ConfirmDialog, ErrorBanner, EmptyState
        └── features/
            ├── books/             # booksApi.ts, BookListPage.tsx, BookForm.tsx
            ├── members/           # membersApi.ts, MemberListPage.tsx, MemberForm.tsx
            └── loans/             # loansApi.ts, LoanListPage.tsx, LoanForm.tsx, ReturnDialog.tsx
```

Test FE đặt cạnh tệp được test (`*.test.tsx`).

Không có thư mục `context/` ở frontend. Trạng thái dùng chung (dữ liệu API, thông báo) đã nằm trong Redux store; thêm React Context sẽ thành hai nơi giữ trạng thái.

### 3.1 Các lớp backend

```text
Controller ──► I*Service ──► I*Repository ──► LibraryDbContext (EF Core) ──► PostgreSQL
    │              │
    │              └─ luật nghiệp vụ, TimeProvider, ném BusinessException
    └─ chỉ nhận request, gọi service, trả ApiResponse<T>; không chứa luật
```

- Controller chỉ phụ thuộc interface service; service chỉ phụ thuộc interface repository. Mọi đăng ký DI là `Scoped` trong `Program.cs`.
- Luật nghiệp vụ chỉ nằm trong service. Repository chỉ truy vấn và lưu dữ liệu, không ném lỗi nghiệp vụ.

**Lớp nền**

| Kiểu | Vị trí | Nội dung |
|------|--------|----------|
| `BaseEntity` | `Domain/` | `int Id`, `string Code`. `Book`, `Member`, `Loan` kế thừa |
| `ISoftDeletable` | `Domain/` | `bool IsDeleted`. `Book`, `Member` cài đặt; `BaseRepository` dựa vào đây để lọc bản ghi đã xoá |
| `BaseDto` | `Dtos/Common/` | `string Code`. `BookDto`, `MemberDto`, `LoanDto` kế thừa |
| `ApiResponse<T>` | `Dtos/Common/` | `bool Success`, `T? Data`, `ApiError? Error`; hàm tạo nhanh `Ok(data)`, `Fail(error)` |
| `ApiError` | `Dtos/Common/` | `string Code`, `string Message`, `string? Field` |
| `IBaseRepository<TEntity>` (`where TEntity : BaseEntity`) | `Repositories/Interfaces/` | `GetByCodeAsync(code)` — bỏ qua bản ghi đã xoá mềm; `CodeExistsAsync(code)` — tính cả bản ghi đã xoá; `GetMaxCodeAsync()` — mã lớn nhất (`string?`, `null` khi chưa có), tính cả bản ghi đã xoá; `AddAsync(entity)`; `Update(entity)`; `SaveChangesAsync()` |
| `BaseRepository<TEntity>` | `Repositories/` | Cài đặt chung của `IBaseRepository` trên `LibraryDbContext` |
| `IBaseService<TDto, TCreateRequest, TUpdateRequest>` (`where TDto : BaseDto`) | `Services/Interfaces/` | `GetByCodeAsync(code)`, `GetNextCodeAsync()`, `CreateAsync(request)`, `UpdateAsync(code, request)`, `DeleteAsync(code)` |

**Interface theo entity**

| Interface | Kế thừa | Thêm |
|-----------|---------|------|
| `IBookRepository` | `IBaseRepository<Book>` | `SearchAsync(search, category, sort)`, `GetCategoriesAsync()`, `CountActiveLoansAsync(bookId)` |
| `IMemberRepository` | `IBaseRepository<Member>` | `SearchAsync(search)`, `EmailExistsAsync(email, excludeMemberId)`, `CountActiveLoansAsync(memberId)` |
| `ILoanRepository` | `IBaseRepository<Loan>` | `ListAsync(status, today)`, `CountActiveByMemberAsync(memberId)`, `HasOverdueAsync(memberId, today)` |
| `IBookService` | `IBaseService<BookDto, CreateBookRequest, UpdateBookRequest>` | `SearchAsync(search, category, sort)`, `GetCategoriesAsync()` |
| `IMemberService` | `IBaseService<MemberDto, CreateMemberRequest, UpdateMemberRequest>` | `SearchAsync(search)` |
| `ILoanService` | không kế thừa `IBaseService` | `ListAsync(status)`, `CreateAsync(CreateLoanRequest)`, `ReturnAsync(code, ReturnLoanRequest)` |

`ILoanService` không kế thừa `IBaseService` vì phiếu mượn không sửa và không xoá được (product.md §8). Kế thừa sẽ buộc phải cài `UpdateAsync`/`DeleteAsync` chỉ để ném lỗi.

## 4. Data Model

Đây là nơi chuẩn cho luật của từng trường. Task và DD trích dẫn `Entity.field` thay vì chép lại luật. Mọi chuỗi được cắt khoảng trắng hai đầu trước khi kiểm tra.

### Book

| Field | Type | Rules |
|-------|------|-------|
| Id | int | khoá chính, tự tăng; không lộ ra API |
| Code | string(5) | bắt buộc; khớp `^B\d{4}$`; unique trên **mọi** bản ghi, kể cả đã xoá (FR-004); không sửa sau khi tạo (FR-006) |
| Title | string | bắt buộc; 1–200 ký tự |
| Author | string | bắt buộc; 1–100 ký tự |
| Category | string | bắt buộc; 1–50 ký tự; chữ tự do |
| PublishedYear | int? | không bắt buộc (`null` = không có năm); nếu có: số nguyên, `1900 ≤ PublishedYear ≤ năm của today` (`today` từ `TimeProvider`, FR-032); sửa được và xoá được về `null` (FR-033). Cột `integer NULL`, không ràng buộc CHECK (cận trên thay đổi theo năm nên kiểm tra ở service) |
| Quantity | int | bắt buộc; 1–9999; không nhỏ hơn số phiếu chưa trả của sách (FR-007) |
| IsDeleted | bool | mặc định `false`; `true` khi xoá mềm (FR-009) |
| *Available* | int (tính ra) | `Quantity − count(Loan where BookId = Id and ReturnDate is null)`; không lưu |

### Member

| Field | Type | Rules |
|-------|------|-------|
| Id | int | khoá chính, tự tăng; không lộ ra API |
| Code | string(5) | bắt buộc; khớp `^M\d{4}$`; unique trên mọi bản ghi, kể cả đã xoá (FR-012); không sửa sau khi tạo (FR-014) |
| FullName | string | bắt buộc; 1–100 ký tự |
| Email | string | bắt buộc; tối đa 254 ký tự; đúng định dạng email; lưu dạng chữ thường; unique trong các thành viên `IsDeleted = false` (index unique có điều kiện) (FR-013) |
| RegisteredDate | DateOnly | hệ thống gán = hôm nay khi tạo; không sửa (FR-012, FR-014) |
| IsDeleted | bool | mặc định `false`; `true` khi xoá mềm (FR-016) |
| *ActiveLoanCount* | int (tính ra) | `count(Loan where MemberId = Id and ReturnDate is null)`; không lưu |

### Loan

| Field | Type | Rules |
|-------|------|-------|
| Id | int | khoá chính, tự tăng; không lộ ra API |
| Code | string(5) | hệ thống sinh, khớp `^L\d{4}$`; unique |
| MemberId | int | bắt buộc; khoá ngoại → Member; thành viên phải chưa xoá lúc lập phiếu |
| BookId | int | bắt buộc; khoá ngoại → Book; sách phải chưa xoá lúc lập phiếu |
| LoanDate | DateOnly | bắt buộc; mặc định hôm nay; không sau hôm nay (FR-018) |
| DueDate | DateOnly | = `LoanDate + 14 ngày` (BR-02, FR-019); lưu lại để lọc và sắp xếp |
| ReturnDate | DateOnly? | `null` khi chưa trả; khi trả: `LoanDate ≤ ReturnDate ≤ hôm nay` (FR-024) |
| *Status* | LoanStatus (tính ra) | theo FR-027 với `today` từ `TimeProvider`; không lưu |

Relations: Member 1—N Loan; Book 1—N Loan. Khoá ngoại không cascade delete (xoá là xoá mềm).

States (Loan.Status, suy ra, không lưu):

```text
Borrowing (Đang mượn) ──[today > DueDate]──► Overdue (Quá hạn)
     │                                            │
     └──────────[ghi nhận trả]──► Returned (Đã trả) ◄──[ghi nhận trả]
```

- `Returned` nếu `ReturnDate != null`.
- `Overdue` nếu `ReturnDate == null` và `today > DueDate`.
- `Borrowing` nếu `ReturnDate == null` và `today ≤ DueDate`.

**Sinh mã kế tiếp** (`CodeGenerator`): lấy số lớn nhất trong các mã cùng tiền tố (kể cả bản ghi đã xoá) + 1, định dạng 4 chữ số. Vượt `9999` thì trả lỗi `CODE_EXHAUSTED`.

## 5. Interfaces

### 5.1 HTTP API

Mọi API dưới `/api`, dữ liệu JSON. Ngày có dạng `yyyy-MM-dd`. Trạng thái phiếu là chuỗi `Borrowing` | `Overdue` | `Returned`. Sách và thành viên được định danh bằng `code` trên URL. Bản ghi đã xoá trả `404` ở mọi API.

**Dạng phản hồi**: mọi API (cả thành công lẫn lỗi) trả `ApiResponse<T>`:
- Thành công: `{ "success": true, "data": <T>, "error": null }`
- Lỗi: `{ "success": false, "data": null, "error": { "code", "message", "field" } }` (`field` là `null` nếu lỗi không gắn với một trường cụ thể)

Cột **Output** trong bảng dưới ghi mã HTTP và kiểu của `data`.

**DTO** (đều kế thừa `BaseDto { code }`)
- `BookDto`: `{ code, title, author, category, publishedYear, quantity, available }` (`publishedYear`: số hoặc `null`)
- `MemberDto`: `{ code, fullName, email, registeredDate, activeLoanCount }`
- `LoanDto`: `{ code, memberCode, memberName, bookCode, bookTitle, loanDate, dueDate, returnDate, status }`

| Interface | Input | Output | Errors | Story |
|-----------|-------|--------|--------|-------|
| `GET /api/health` | — | `200 { status: "ok" }` | — | Phase 0 |
| `GET /api/books` | query `search?`, `category?`, `sort?` = `year_asc`\|`year_desc` (bỏ trống = theo `code`) | `200 BookDto[]`: mặc định sắp theo `code` tăng dần; `year_asc`/`year_desc` sắp theo `publishedYear`, sách không có năm luôn cuối, cùng năm sắp theo `code` tăng dần; sắp trên toàn bộ kết quả sau khi tìm/lọc | 400 `INVALID_REQUEST` (sort lạ) | US1 (FR-001..003, FR-034) |
| `GET /api/books/categories` | — | `200 string[]` các thể loại đang có, sắp A→Z | — | US1 (FR-003) |
| `GET /api/books/next-code` | — | `200 { code }` | 409 `CODE_EXHAUSTED` | US1 (FR-004) |
| `GET /api/books/{code}` | — | `200 BookDto` | 404 `BOOK_NOT_FOUND` | US1 |
| `POST /api/books` | `{ code, title, author, category, publishedYear?, quantity }` (`publishedYear`: số nguyên, chuỗi chữ số, hoặc `null`/rỗng = không có năm) | `201 BookDto` | 400 `VALIDATION_REQUIRED`, `VALIDATION_MAX_LENGTH`, `BOOK_CODE_INVALID`, `BOOK_PUBLISHED_YEAR_INVALID`, `BOOK_QUANTITY_INVALID`; 409 `BOOK_CODE_DUPLICATE` | US1 (FR-004, 005, 033) |
| `PUT /api/books/{code}` | `{ title, author, category, publishedYear?, quantity }` (`publishedYear` như POST; `null`/rỗng = xoá năm) | `200 BookDto` | 404 `BOOK_NOT_FOUND`; 400 như POST (trừ mã); 409 `BOOK_QUANTITY_BELOW_ON_LOAN` | US1 (FR-005..007, 033) |
| `DELETE /api/books/{code}` | — | `200 null` | 404 `BOOK_NOT_FOUND`; 409 `BOOK_HAS_ACTIVE_LOANS` | US1 (FR-008, 009) |
| `GET /api/members` | query `search?` | `200 MemberDto[]` sắp theo `code` | — | US2 (FR-010, 011) |
| `GET /api/members/next-code` | — | `200 { code }` | 409 `CODE_EXHAUSTED` | US2 (FR-012) |
| `GET /api/members/{code}` | — | `200 MemberDto` | 404 `MEMBER_NOT_FOUND` | US2 |
| `POST /api/members` | `{ code, fullName, email }` | `201 MemberDto` | 400 `VALIDATION_REQUIRED`, `VALIDATION_MAX_LENGTH`, `MEMBER_CODE_INVALID`, `MEMBER_EMAIL_INVALID`; 409 `MEMBER_CODE_DUPLICATE`, `MEMBER_EMAIL_DUPLICATE` | US2 (FR-012, 013) |
| `PUT /api/members/{code}` | `{ fullName, email }` | `200 MemberDto` | 404 `MEMBER_NOT_FOUND`; 400 như POST (trừ mã); 409 `MEMBER_EMAIL_DUPLICATE` | US2 (FR-013, 014) |
| `DELETE /api/members/{code}` | — | `200 null` | 404 `MEMBER_NOT_FOUND`; 409 `MEMBER_HAS_ACTIVE_LOANS` | US2 (FR-015, 016) |
| `GET /api/loans` | query `status?` = `Borrowing`\|`Overdue`\|`Returned` | `200 LoanDto[]`, mới nhất trước | 400 `INVALID_REQUEST` (status lạ) | US4 (FR-026..028) |
| `POST /api/loans` | `{ memberCode, bookCode, loanDate? }` (`loanDate` bỏ trống = hôm nay) | `201 LoanDto` | 400 `VALIDATION_REQUIRED`, `LOAN_DATE_IN_FUTURE`; 404 `MEMBER_NOT_FOUND`, `BOOK_NOT_FOUND`; 409 `LOAN_LIMIT_REACHED`, `LOAN_MEMBER_HAS_OVERDUE`, `LOAN_BOOK_UNAVAILABLE` | US3 (FR-017..023) |
| `POST /api/loans/{code}/return` | `{ returnDate? }` (bỏ trống = hôm nay) | `200 LoanDto` | 404 `LOAN_NOT_FOUND`; 400 `RETURN_DATE_BEFORE_LOAN_DATE`, `RETURN_DATE_IN_FUTURE`; 409 `LOAN_ALREADY_RETURNED` | US3 (FR-024, 025) |

Một yêu cầu vi phạm nhiều luật chỉ trả **một** lỗi đầu tiên. Thứ tự kiểm tra luật chốt trong DD của từng entity (`specs/dd/*.md`).

### 5.2 Màn hình

Giao diện theo bộ ảnh mẫu trong `specs/ui-templates/` (một UI kit ngân hàng). Chỉ lấy **bố cục và phong cách**: khung sidebar + header, thẻ trắng bo góc, bảng, tab, form, nút, màu. Không lấy logo, tên thương hiệu, ảnh người hay nội dung ngân hàng.

**Ánh xạ mẫu → màn hình**

| Ảnh mẫu | Lấy gì | Dùng cho |
|---------|--------|----------|
| Mọi ảnh (vd. `Dashboard for Tab.jpg`) | Khung chung: sidebar trái nền trắng (tên app + menu; mục đang chọn có vạch dọc xanh bên trái và chữ xanh, mục khác chữ xám); header trắng (tiêu đề trang bên trái, ô tìm kiếm bo tròn bên phải); vùng nội dung nền xám nhạt | `AppLayout` (`Sidebar`, `Header`) |
| `Transaction for Tab.jpg` | Hàng tab có gạch chân xanh ở tab đang chọn; bảng trong thẻ trắng bo góc, tiêu đề cột chữ xám xanh, dòng kẻ mảnh; nút viền bo tròn ở cột cuối | `/loans` (tab trạng thái); kiểu bảng cho cả 3 bảng. **Không lấy phân trang** của mẫu (OQ-12, 2026-12-09) |
| `Loans Tab.jpg` | Bảng nhiều cột, cột cuối có nút viền "Repay"; chữ đỏ để nhấn mạnh | `/loans` (nút "Trả sách", phiếu quá hạn chữ đỏ); `/books`, `/members` (nút Sửa / Xoá dạng viền) |
| `Setting page 1 Tab.jpg` | Form 2 cột trong thẻ trắng; nhãn phía trên, ô nhập bo tròn viền nhạt; nút chính xanh đặc ở góc phải dưới | Mọi dialog: Thêm/Sửa sách, Thêm/Sửa thành viên, Lập phiếu, Trả sách |

**Không lấy từ mẫu** vì ngoài phạm vi product.md hoặc không có dữ liệu tương ứng:
- trang Dashboard, mọi biểu đồ, thẻ ngân hàng, hàng thẻ thống kê (`Accounts Tab.jpg`, `Loans Tab.jpg`);
- ảnh đại diện, nút cài đặt, chuông thông báo trên header; trang Setting; các mục menu ngân hàng.

Ô tìm kiếm trên header không tìm toàn cục. Trên `/books` và `/members` nó là ô tìm của màn hình đó (FR-002, FR-011); trên `/loans` thì ẩn.

**Bố cục chung**

```text
┌───────────────┬──────────────────────────────────────────────┐
│ Thư viện Mini │  <Tiêu đề trang>            ( Tìm kiếm…    ) │
│               ├──────────────────────────────────────────────┤
│ ▌ Sách        │  [ErrorBanner — chỉ hiện khi có lỗi]         │
│   Thành viên  │  <bộ lọc / tab>                   [+ Thêm]   │
│   Phiếu mượn  │  ╭────────────────────────────────────────╮  │
│               │  │ bảng                                   │  │
│               │  ╰────────────────────────────────────────╯  │
└───────────────┴──────────────────────────────────────────────┘
```

- **Không phân trang** (updated 2026-12-09): bảng hiện toàn bộ kết quả trả về từ API; vùng nội dung cuộn dọc khi dài. Đề không yêu cầu phân trang (product.md §7, OQ-12).
- **Lỗi**: `ErrorBanner` là thẻ nền đỏ nhạt ở đầu vùng nội dung (hoặc đầu dialog), hiện `[MÃ_LỖI] thông báo`. Lỗi gắn với một trường thì hiện thêm chữ đỏ dưới ô nhập đó.
- **Sắp xếp bảng sách** (FR-034): tiêu đề cột "Năm XB" là nút; mỗi lần bấm đổi vòng `theo mã` → `năm tăng dần` (▲) → `năm giảm dần` (▼) → `theo mã`, gửi `sort` tương ứng lên `GET /api/books`. Biểu tượng ▲/▼ cạnh tiêu đề cho biết chiều đang chọn. Tìm kiếm và thể loại giữ nguyên khi đổi sắp xếp.
- **Nhãn trạng thái phiếu** (`StatusBadge`): Đang mượn — chữ xanh chính; Quá hạn — chữ đỏ trên nền đỏ nhạt, cả dòng tô nền đỏ nhạt (FR-029); Đã trả — chữ xanh lá.
- **Kích thước màn hình**: thiết kế cho máy tính ≥ 1024px như mẫu. Dưới 768px, sidebar chuyển thành thanh menu ngang trên đầu.

**Biến giao diện** (khai báo trên `:root` trong `styles.css`; giá trị ước lượng từ ảnh mẫu, chỉnh khi dựng UI):

| Biến | Giá trị | Dùng cho |
|------|---------|----------|
| `--color-primary` | `#1814F3` | nút chính, menu/tab đang chọn, trang hiện tại, nhãn Đang mượn |
| `--color-text` | `#343C6A` | tiêu đề, chữ chính |
| `--color-text-muted` | `#718EBF` | tiêu đề cột, nhãn ô nhập, chữ phụ |
| `--color-nav-inactive` | `#B1B1B1` | mục menu chưa chọn |
| `--color-bg` | `#F5F7FA` | nền vùng nội dung |
| `--color-surface` | `#FFFFFF` | sidebar, header, thẻ, dialog |
| `--color-border` | `#DFEAF2` | viền ô nhập, dòng kẻ bảng |
| `--color-danger` | `#FE5C73` | phiếu quá hạn, lỗi, nút Xoá |
| `--color-success` | `#16DBAA` | nhãn Đã trả |
| `--radius-card` | `25px` | thẻ, dialog |
| `--radius-control` | `15px` | ô nhập, ô tìm kiếm |
| `--radius-pill` | `50px` | nút viền trong bảng, nút chính |
| `--font-family` | `Inter, system-ui, sans-serif` | toàn trang; không tải font từ ngoài |

**Danh sách màn hình**

| Interface | Input | Output | Errors | Story |
|-----------|-------|--------|--------|-------|
| Route `/` | — | chuyển tới `/books` | — | — |
| Screen `/books` — mẫu bảng `Loans Tab.jpg` | ô tìm trên header (tên/tác giả); chọn thể loại ở thanh công cụ; bấm tiêu đề cột "Năm XB" để sắp theo năm | bảng: mã, tên, tác giả, thể loại, năm XB (`—` nếu không có), số lượng, số còn lại; nút viền Sửa / Xoá mỗi dòng; nút "+ Thêm sách"; không phân trang | loading: "Đang tải…"; rỗng: "Không có sách nào"; lỗi: ErrorBanner | US1 |
| Dialog Thêm/Sửa sách — mẫu form `Setting page 1 Tab.jpg` | form 2 cột: mã (điền sẵn từ `next-code`, khoá khi sửa), tên, tác giả, thể loại, năm xuất bản (không bắt buộc), số lượng | đóng dialog, bảng làm mới | lỗi dưới ô nhập hoặc ErrorBanner trong dialog | US1 |
| Dialog Xác nhận xoá | — | xoá, bảng làm mới | ErrorBanner (vd. `BOOK_HAS_ACTIVE_LOANS`) | US1, US2 |
| Screen `/members` — mẫu bảng `Loans Tab.jpg` | ô tìm trên header (họ tên/email) | bảng: mã, họ tên, email, ngày đăng ký, số sách chưa trả; nút viền Sửa / Xoá; nút "+ Thêm thành viên"; không phân trang | loading / rỗng "Không có thành viên nào" / lỗi | US2 |
| Dialog Thêm/Sửa thành viên — mẫu form `Setting page 1 Tab.jpg` | form 2 cột: mã (điền sẵn, khoá khi sửa), họ tên, email | đóng dialog, bảng làm mới | lỗi dưới ô nhập hoặc ErrorBanner trong dialog | US2 |
| Screen `/loans` — mẫu `Transaction for Tab.jpg` | hàng tab: Tất cả / Đang mượn / Quá hạn / Đã trả | bảng: mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả, trạng thái (`StatusBadge`); dòng Quá hạn tô nổi bật; nút viền "Trả sách" trên phiếu chưa trả; nút "+ Lập phiếu"; không phân trang | loading / rỗng "Không có phiếu mượn nào" / lỗi | US3, US4 |
| Dialog Lập phiếu — mẫu form `Setting page 1 Tab.jpg` | chọn thành viên (chưa xoá), chọn sách (chưa xoá, hiện số còn lại), ngày mượn (điền sẵn hôm nay) | đóng dialog, bảng phiếu làm mới | ErrorBanner trong dialog (vd. `LOAN_LIMIT_REACHED`) | US3 |
| Dialog Trả sách | ngày trả (điền sẵn hôm nay) | đóng dialog, phiếu chuyển Đã trả | ErrorBanner trong dialog (vd. `RETURN_DATE_BEFORE_LOAN_DATE`) | US3 |

### 5.3 Bảng mã lỗi

Nguồn duy nhất trong code: `Errors/ErrorCodes.cs` (mã) và `Errors/ErrorMessages.cs` (thông báo). Lỗi trả về trong trường `error` của `ApiResponse`. Thông báo có `{…}` được thay giá trị khi trả về.

| Mã lỗi | HTTP | Thông báo tiếng Việt | Nguồn |
|--------|------|----------------------|-------|
| `INVALID_REQUEST` | 400 | Dữ liệu gửi lên không hợp lệ. | chung |
| `VALIDATION_REQUIRED` | 400 | Vui lòng nhập {tên trường}. | FR-005, 013, 017 |
| `VALIDATION_MAX_LENGTH` | 400 | {Tên trường} không được dài quá {n} ký tự. | §4 |
| `CODE_EXHAUSTED` | 409 | Đã hết mã khả dụng cho {loại}. | §4 sinh mã |
| `INTERNAL_ERROR` | 500 | Hệ thống gặp lỗi, vui lòng thử lại. | chung |
| `BOOK_NOT_FOUND` | 404 | Không tìm thấy sách. | US1, US3 |
| `BOOK_CODE_INVALID` | 400 | Mã sách phải gồm chữ B và 4 chữ số, ví dụ B0001. | FR-004 |
| `BOOK_CODE_DUPLICATE` | 409 | Mã sách {code} đã được sử dụng. | FR-004 |
| `BOOK_PUBLISHED_YEAR_INVALID` | 400 | Năm xuất bản phải là số nguyên từ 1900 đến {n}. (`{n}` = năm hiện tại; `field = publishedYear`) | FR-033 |
| `BOOK_QUANTITY_INVALID` | 400 | Số lượng phải là số nguyên từ 1 đến 9999. | FR-005 |
| `BOOK_QUANTITY_BELOW_ON_LOAN` | 409 | Số lượng không được nhỏ hơn số cuốn đang cho mượn ({n}). | FR-007 |
| `BOOK_HAS_ACTIVE_LOANS` | 409 | Không thể xoá sách vì còn phiếu mượn chưa trả. | BR-04, FR-008 |
| `MEMBER_NOT_FOUND` | 404 | Không tìm thấy thành viên. | US2, US3 |
| `MEMBER_CODE_INVALID` | 400 | Mã thành viên phải gồm chữ M và 4 chữ số, ví dụ M0001. | FR-012 |
| `MEMBER_CODE_DUPLICATE` | 409 | Mã thành viên {code} đã được sử dụng. | FR-012 |
| `MEMBER_EMAIL_INVALID` | 400 | Email không đúng định dạng. | FR-013 |
| `MEMBER_EMAIL_DUPLICATE` | 409 | Email {email} đã được thành viên khác sử dụng. | FR-013 |
| `MEMBER_HAS_ACTIVE_LOANS` | 409 | Không thể xoá thành viên vì còn phiếu mượn chưa trả. | BR-04, FR-015 |
| `LOAN_NOT_FOUND` | 404 | Không tìm thấy phiếu mượn. | US3 |
| `LOAN_DATE_IN_FUTURE` | 400 | Ngày mượn không được sau ngày hôm nay. | FR-018 |
| `LOAN_LIMIT_REACHED` | 409 | Thành viên đã mượn đủ 3 cuốn chưa trả, không thể mượn thêm. | BR-01, FR-020 |
| `LOAN_MEMBER_HAS_OVERDUE` | 409 | Thành viên đang có sách quá hạn, không thể mượn thêm. | BR-03, FR-021 |
| `LOAN_BOOK_UNAVAILABLE` | 409 | Sách {title} đã hết, không còn cuốn nào để cho mượn. | FR-022 |
| `LOAN_ALREADY_RETURNED` | 409 | Phiếu mượn này đã được trả. | FR-025 |
| `RETURN_DATE_BEFORE_LOAN_DATE` | 400 | Ngày trả không được trước ngày mượn. | FR-024 |
| `RETURN_DATE_IN_FUTURE` | 400 | Ngày trả không được sau ngày hôm nay. | FR-024 |

## 6. Key Flows

1. **Lập phiếu**: Dialog Lập phiếu → `POST /api/loans` → `LoansController` → `ILoanService.CreateAsync` lấy `today` từ `TimeProvider`, đọc dữ liệu qua `IMemberRepository`/`IBookRepository`/`ILoanRepository`, kiểm tra luật theo thứ tự trong DD, tính `DueDate = LoanDate + 14` → `ILoanRepository.AddAsync` + `SaveChangesAsync` → `201 ApiResponse<LoanDto>` → RTK Query bóc `data` và làm mới danh sách phiếu, sách, thành viên.
2. **Lỗi nghiệp vụ**: service ném `BusinessException(code, field, args)` → `ErrorHandlingMiddleware` tra HTTP status và thông báo trong bảng §5.3 → `ApiResponse.Fail(ApiError)` → FE (`useApiError`) hiện `[code] message`.
3. **Xoá mềm**: `DELETE` → service kiểm tra BR-04 qua `CountActiveLoansAsync` → đặt `IsDeleted = true` → các truy vấn danh sách, tìm kiếm và lựa chọn khi lập phiếu đều lọc `IsDeleted = false`; `LoanDto` vẫn lấy tên từ bản ghi đã xoá.

## 7. Cross-cutting

- **Config & secrets**: chuỗi kết nối đọc từ `ConnectionStrings:Library`. `appsettings.Development.json` chứa chuỗi trỏ tới db của docker-compose với mật khẩu dev mặc định (`library_dev`); đây là mật khẩu cho container cục bộ, không phải secret. Mọi giá trị ghi đè được bằng biến môi trường (`ConnectionStrings__Library`, và các biến `POSTGRES_*` trong `.env` cho docker-compose). Tệp `.env` không commit; `.env.example` thì có. Cổng backend cố định `http://localhost:5080` trong `launchSettings.json`; Vite proxy `/api` tới đó nên không cần CORS. Frontend đọc địa chỉ API qua `config/env.ts` từ `VITE_API_BASE_URL` (mặc định `/api`, mẫu trong `.env.example`).
- **"Hôm nay"**: đăng ký `TimeProvider.System` trong DI; service chỉ lấy ngày qua `TimeProvider` (giờ địa phương của máy chủ → `DateOnly`). MUST NOT gọi `DateTime.Now`/`DateTime.Today` trong `Services/` và `Domain/`. Test dùng `FakeTimeProvider`.
- **Errors & logging**: mọi lỗi trả về dạng `ApiResponse` với `error` theo bảng §5.3. Ngoại lệ không lường trước → `500 INTERNAL_ERROR` và ghi log đầy đủ bằng logger mặc định của ASP.NET Core. JSON sai kiểu → `400 INVALID_REQUEST`.
- **Security**: không xác thực (ngoài phạm vi). Validate toàn bộ đầu vào ở backend; FE không thay cho backend. EF Core tham số hoá truy vấn.
- **Seed**: khi khởi động, nếu DB trống thì `SeedData` tạo dữ liệu với ngày tính lùi từ `today`:
  - khoảng 10 sách, 4 thể loại; 1 sách có số còn lại = 0;
  - khoảng 6 thành viên; 1 thành viên đang có 3 phiếu chưa trả (để demo BR-01);
  - phiếu đủ 3 trạng thái, trong đó ≥ 1 phiếu quá hạn (FR-031) thuộc một thành viên khác (để demo BR-03);
  - 1 sách và 1 thành viên đã xoá mềm, có phiếu đã trả (để demo FR-009/016).
- **Tìm kiếm**: `SearchAsync` dùng `EF.Functions.ILike` với `%từ khoá%` (không phân biệt hoa thường, kể cả chữ có dấu tiếng Việt) (FR-002, FR-011).
- **Docker Compose** (updated 2026-12-02): `docker-compose.yml` ở gốc repo có ba dịch vụ, cùng bật bằng `docker compose up -d`:
  - `db` — PostgreSQL. `EnsureCreated()` tạo bảng khi backend khởi động lần đầu. Muốn xoá sạch dữ liệu thì chạy `docker compose down -v` để xoá volume.
  - `api` — backend, build từ `library-management-be/Dockerfile`; chỉ khởi động khi `db` đã `healthy`. Chuỗi kết nối truyền bằng biến `ConnectionStrings__Library` trỏ tới `Host=db` (tên dịch vụ trong mạng compose), dùng cùng các biến `POSTGRES_*`. Container chạy môi trường `Production` nên không đọc `appsettings.Development.json`. Lắng nghe cổng 5080 trong container (`ASPNETCORE_HTTP_PORTS=5080`), mở ra máy ở `${API_PORT:-5080}`, nên proxy Vite và `curl localhost:5080` không phải đổi.
  - **"Hôm nay" trong container**: image mặc định chạy giờ UTC, khiến ngày bị lùi 1 ngày trong khoảng 0:00–7:00 giờ Việt Nam. Vì vậy `api` đặt `TZ=${TZ:-Asia/Ho_Chi_Minh}`, và `TimeProvider.System` lấy giờ địa phương theo biến này.
  - `web` — frontend, build từ `library-management-fe/Dockerfile`; khởi động sau `api` (`depends_on: api`, không chờ healthcheck vì nginx chỉ proxy, lỗi nối sẽ hiện qua `ErrorBanner`). Nginx lắng nghe cổng 80 trong container, mở ra máy ở `${WEB_PORT:-8080}`, nên không trùng `npm run dev` (5173) và hai cách chạy được song song. `VITE_API_BASE_URL` giữ mặc định `/api` lúc build; `nginx.conf` chuyển `/api/` tới `http://api:5080` (tên dịch vụ trong mạng compose), nên trình duyệt chỉ gọi cùng origin, không cần CORS, không sửa code FE. Đường dẫn khác không có tệp tĩnh thì trả `index.html` (`try_files $uri /index.html`) để React Router xử lý khi tải lại `/members`, `/loans`.
  - Chỉ chạy một trong hai: `api` trong compose **hoặc** `dotnet run` trên máy, vì cả hai dùng cổng 5080. Khi sửa code backend thì `docker compose up -d db` rồi `dotnet run`. Sau khi sửa code mà muốn chạy bằng compose thì `docker compose up -d --build api` (frontend: `docker compose up -d --build web`).

  `library-management-be/Dockerfile` build hai tầng: tầng `build` (`mcr.microsoft.com/dotnet/sdk:8.0`) copy `src/Library.Api/*.csproj` → `dotnet restore` → copy mã nguồn → `dotnet publish -c Release -o /app`; tầng chạy (`mcr.microsoft.com/dotnet/aspnet:8.0`) chỉ copy `/app` và chạy `dotnet Library.Api.dll`. `.dockerignore` loại `bin/`, `obj/`, `tests/`, `TestResults/`.

  `library-management-fe/Dockerfile` build hai tầng: tầng `build` (`node:22-alpine`, khớp Node 22 đang dùng khi phát triển) copy `package.json` + `package-lock.json` → `npm ci` → copy mã nguồn → `npm run build`; tầng chạy (`nginx:alpine`) copy `nginx.conf` vào `/etc/nginx/conf.d/default.conf` và `dist/` vào `/usr/share/nginx/html`. `.dockerignore` loại `node_modules/`, `dist/`, `.env`.

  ```yaml
  services:
    db:
      image: postgres:16
      container_name: library-db
      environment:
        POSTGRES_DB: ${POSTGRES_DB:-library}
        POSTGRES_USER: ${POSTGRES_USER:-library}
        POSTGRES_PASSWORD: ${POSTGRES_PASSWORD:-library_dev}
      ports:
        - "${POSTGRES_PORT:-5432}:5432"
      volumes:
        - library-pgdata:/var/lib/postgresql/data
      healthcheck:
        test: ["CMD-SHELL", "pg_isready -U $${POSTGRES_USER} -d $${POSTGRES_DB}"]
        interval: 5s
        timeout: 3s
        retries: 10

    api:
      build: ./library-management-be
      container_name: library-api
      depends_on:
        db:
          condition: service_healthy
      environment:
        ASPNETCORE_HTTP_PORTS: "5080"
        TZ: ${TZ:-Asia/Ho_Chi_Minh}
        ConnectionStrings__Library: Host=db;Port=5432;Database=${POSTGRES_DB:-library};Username=${POSTGRES_USER:-library};Password=${POSTGRES_PASSWORD:-library_dev}
      ports:
        - "${API_PORT:-5080}:5080"

    web:
      build: ./library-management-fe
      container_name: library-web
      depends_on:
        - api
      ports:
        - "${WEB_PORT:-8080}:80"

  volumes:
    library-pgdata:
  ```

  Chuỗi kết nối từ máy (khi `dotnet run`): `Host=localhost;Port=5432;Database=library;Username=library;Password=library_dev`. Từ container `api`: như trên nhưng `Host=db`. `.env.example` có thêm `API_PORT=5080`, `WEB_PORT=8080` và `TZ=Asia/Ho_Chi_Minh`.
- **Performance**: không có yêu cầu riêng; dữ liệu cỡ vài trăm bản ghi.

## 8. Testing Strategy

- **Unit (backend, trọng tâm)**: xUnit test trực tiếp `BookService`, `MemberService`, `LoanService`, `LoanStatus`, `CodeGenerator` trên PostgreSQL thật do Testcontainers bật (một container cho cả lần chạy, mỗi test một database riêng tạo bằng `EnsureCreated`) với `FakeTimeProvider`. Service được dựng với repository thật (không mock), nên test phủ luôn truy vấn trong `Repositories/`. Tên test bắt đầu bằng mã luật hoặc yêu cầu: `BR01_rejects_fourth_loan`, `BR03_rejects_when_member_has_overdue`, `FR007_rejects_quantity_below_active_loans`. Mỗi BR-01..04 và mỗi FR-001..034 thuộc backend có ít nhất 1 test.
- **Integration (backend)**: `WebApplicationFactory` gọi một vài API thật để kiểm tra mã HTTP, dạng `ApiResponse` (cả thành công lẫn lỗi) và xử lý JSON sai kiểu.
- **Coverage**: `dotnet test` chạy coverlet.msbuild với ngưỡng **80% line** trên `Library.Api`; dưới ngưỡng thì lệnh thất bại. ReportGenerator xuất HTML vào `specs/ut/coverage/`.
- **Frontend**: Vitest + RTL cho vài thành phần chính (ErrorBanner hiển thị mã lỗi; LoanListPage tô nổi bật phiếu Overdue). Không đặt ngưỡng coverage FE.
- **Kiểm tra tay**: chạy lại các kịch bản chấp nhận của US1–US4 trên dữ liệu seed ở cuối mỗi entity.

## 9. Run & Verify

```bash
# Yêu cầu: Docker (có Docker Compose); Node 20 LTS trở lên chỉ cần khi chạy frontend bằng npm hoặc chạy test FE; .NET 8 SDK chỉ cần khi chạy backend bằng dotnet hoặc chạy test BE

cp .env.example .env                            # tuỳ chọn: đổi mật khẩu/cổng/múi giờ

# Cách 1 — cả app bằng Docker Compose
docker compose up -d --build                    # db ở localhost:5432, api ở http://localhost:5080, web ở http://localhost:8080

# Cách 2 — khi sửa code backend: chỉ database trong Docker, backend chạy bằng dotnet
docker compose up -d db                         # PostgreSQL ở localhost:5432
docker compose stop api                         # nếu api đang chạy (tránh trùng cổng 5080)
cd library-management-be
dotnet restore
dotnet run --project src/Library.Api            # http://localhost:5080

# Frontend khi sửa code (terminal khác; dùng cùng api của cách 1 hoặc cách 2)
cd library-management-fe
npm install
npm run dev                                     # http://localhost:5173

# Test backend + coverage (thất bại nếu < 80%; cần Docker đang chạy, Testcontainers tự bật PostgreSQL)
cd library-management-be
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line
dotnet tool restore
dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage

# Test frontend
cd library-management-fe
npm test
```

Expected:
- `docker compose ps` cho thấy `library-db` ở trạng thái `healthy`, `library-api` và `library-web` đang chạy (cách 1).
- Mở `http://localhost:8080` (cách 1) thấy cùng giao diện và dữ liệu như qua Vite; tải lại trang ở `/loans` vẫn hiện màn hình Phiếu mượn; `curl localhost:8080/api/health` trả cùng kết quả như cổng 5080.
- `GET http://localhost:5080/api/health` trả `{"success":true,"data":{"status":"ok"},"error":null}`.
- Mở `http://localhost:5173` thấy sidebar Sách / Thành viên / Phiếu mượn với dữ liệu seed, bố cục giống `specs/ui-templates/`; tab Quá hạn có ít nhất 1 phiếu tô đỏ.
- `dotnet test` xanh, in bảng coverage ≥ 80%; `specs/ut/coverage/index.html` mở được.
- **Sau khi đổi schema** (vd. thêm cột `Books.PublishedYear` ngày 2026-12-09): app dùng `EnsureCreated`, không tự thêm cột vào DB cũ → chạy `docker compose down -v` rồi `docker compose up -d --build` để tạo lại DB và seed lại. Test không bị ảnh hưởng (mỗi test một DB mới).

## 10. Principles Check

| Principle | Status | Note |
|-----------|--------|------|
| 1. Tài liệu đi trước code | ✅ | BD này viết sau RD đã commit; DD từng entity nằm ở `specs/dd/`, tách khỏi tệp này |
| 2. Đúng phạm vi, không tự thêm | ✅ | Không có auth, phạt, gia hạn, đặt trước; không thêm thư viện UI, migrations. Từ mẫu UI chỉ lấy phần phục vụ US1–US4; bỏ dashboard, biểu đồ, thẻ thống kê, thông báo (§5.2). Docker dùng cho CSDL, backend và frontend theo yêu cầu người dùng (updated 2026-12-02) |
| 3. Lát cắt dọc theo entity | ✅ | Mỗi entity có đủ bộ Controller / Service / Repository ở BE và `features/*` ở FE; làm lần lượt Sách → Thành viên → Phiếu mượn |
| 4. Code khớp thiết kế, sửa đúng chỗ | ✅ | API, DTO, `ApiResponse` và bảng mã lỗi chốt ở §5; interface service/repository chốt ở §3.1; mã lỗi và thông báo có một nguồn duy nhất trong `Errors/` |
| 5. Test luật nghiệp vụ, kiểm chứng bằng chạy thật | ✅ | `TimeProvider` + `FakeTimeProvider`; test chạy trên PostgreSQL thật (Testcontainers); ngưỡng 80% do coverlet ép buộc; quy ước tên test có mã |
| 6. AI sai thì sửa flow | ✅ | `specs/logs/` và `.claude/` có chỗ trong cấu trúc §3 |

## 11. Decisions Log

- 2026-12-01 **.NET 8 + React + TypeScript + Redux Toolkit** — người dùng chỉ định (alternatives: .NET 9/10, Vue/Angular).
- 2026-12-01 **SQLite + EF Core, `EnsureCreated` thay cho migrations** — người chấm chạy được ngay, không cài CSDL (alternatives: SQL Server, PostgreSQL, EF Migrations).
- 2026-12-01 **RTK Query cho dữ liệu API, `uiSlice` chỉ cho thông báo** — tránh tự viết cache/loading cho từng API (alternatives: Redux thuần + thunk).
- 2026-12-01 **coverlet.msbuild với `/p:Threshold=80`** — ngưỡng coverage do công cụ ép buộc (alternatives: coverlet.collector chỉ đo).
- 2026-12-01 **Định danh sách/thành viên bằng `code` trên URL, `Id` nội bộ** — mã là duy nhất và không sửa được (alternatives: lộ `Id` số ra API).
- 2026-12-01 **Bố trí tài liệu trong `specs/`**: `product.md` = RD, `architecture.md` = BD, `dd/`, `review/`, `ut/`, `logs/` — đề yêu cầu RD/BD/DD tách tệp và DD mỗi entity một tệp (alternatives: thư mục `ai/` như ví dụ của đề).
- 2026-12-01 **Email lưu chữ thường, unique trong thành viên chưa xoá** — theo OQ-03 tạm thời ở product.md §9 (alternatives: unique trên mọi bản ghi).
- 2026-12-01 **Đổi tên thư mục `backend/` → `library-management-be/`, `frontend/` → `library-management-fe/`** — theo yêu cầu người dùng; cập nhật §2, §3, §9.
- 2026-12-01 **Thêm lớp Repository và interface cho Service/Repository** (`IBaseRepository`, `IBaseService` và interface theo entity, §3.1) — theo yêu cầu người dùng; controller và service phụ thuộc interface thay vì lớp cụ thể (alternatives: service dùng thẳng `LibraryDbContext`).
- 2026-12-01 **Thêm `BaseEntity`, `BaseDto`; mọi API trả `ApiResponse<T>`** — theo yêu cầu người dùng; FE xử lý một dạng phản hồi duy nhất. Thay cho `ErrorResponse`; `DELETE` đổi từ `204` sang `200` với `data = null` vì phải có thân phản hồi (alternatives: chỉ bọc lỗi, thành công trả DTO trần).
- 2026-12-01 **`ILoanService` không kế thừa `IBaseService`** — phiếu không sửa/xoá được (product.md §8) (alternatives: kế thừa và ném lỗi ở `UpdateAsync`/`DeleteAsync`).
- 2026-12-01 **Đổi CSDL từ SQLite sang PostgreSQL 16, chạy bằng Docker Compose** — theo yêu cầu người dùng; thay quyết định "SQLite + EF Core" ở trên (vẫn giữ `EnsureCreated` thay cho migrations). Thêm `docker-compose.yml` (chỉ dịch vụ `db`), `.env.example`, `appsettings.Development.json` (alternatives: cài PostgreSQL trực tiếp; đóng gói cả BE/FE vào compose).
- 2026-12-01 **Unit test chạy trên PostgreSQL thật qua Testcontainers** — tránh khác biệt giữa CSDL test và CSDL app (ILIKE, index có điều kiện, kiểu `date`); đổi lại cần Docker khi chạy `dotnet test` (alternatives: SQLite in-memory — `lower()` của SQLite không xử lý chữ có dấu tiếng Việt; EF InMemory — không kiểm tra ràng buộc).
- 2026-12-01 **Giao diện theo `specs/ui-templates/`, chỉ lấy bố cục và phong cách** — theo yêu cầu người dùng. Ánh xạ mẫu → màn hình, biến màu và phần bỏ đi ghi ở §5.2. Thêm phân trang phía frontend 10 dòng/trang theo mẫu, API không đổi (alternatives: phân trang ở API — chưa cần với vài trăm bản ghi).
- 2026-12-01 **Bổ sung vào cây §3 các tệp của Bước 0**: `specs/README.md`, `.claude/settings.reviewer.json`, `.claude/hooks/require-approved-dd.sh`, `.claude/rules/`, `.lite/` — để mọi task trong tasks.md trỏ tới tệp có trong cây (alternatives: để tệp flow ngoài BD).
- 2026-12-01 **Frontend thêm `config/`, `constants/`, `hooks/`; không thêm `context/`** — theo yêu cầu người dùng; trạng thái dùng chung đã nằm trong Redux store, Context là thừa (alternatives: React Context cho thông báo).
- 2026-12-01 **Phase 1: giữ mặc định của `create-vite` (oxlint, TypeScript 7, Vite 8, Vitest 5) thay cho ESLint; gỡ Swashbuckle và `coverlet.collector`; thêm `@testing-library/dom`** — dùng đúng bản scaffold sinh ra, không tự thêm Swagger (ngoài phạm vi); `coverlet.collector` trùng chức năng với `coverlet.msbuild` đã chọn ở trên (alternatives: cài ESLint thay oxlint — thêm phụ thuộc không cần).
- 2026-12-01 **Phase 2: thêm `ISoftDeletable`; `ErrorMessages` dùng chỗ giữ `{field}`, `{n}`, `{kind}`, `{code}`, `{email}`, `{title}`; test lỗi dùng `ProbeController` chỉ có trong test** — `IBaseRepository.GetByCodeAsync` phải bỏ qua bản ghi xoá mềm nhưng `Loan` không xoá mềm, nên cần một dấu hiệu chung; chỗ giữ viết bằng ASCII để `BusinessException` truyền `args` theo tên; chưa có API nghiệp vụ nên cần một endpoint ném lỗi để test `ErrorHandlingMiddleware` (alternatives: thêm `IsDeleted` vào `BaseEntity` — ép `Loan` có trường không dùng).
- 2026-12-01 **Bảng §5.3 có 25 mã lỗi (tasks.md T036 ghi nhầm 26)** — đếm lại theo bảng, sửa số trong T036; code và bảng khớp 25/25 về mã, thông báo, HTTP status.
- 2026-12-01 **`launchSettings.json` chỉ giữ profile `http` cổng 5080, không mở trình duyệt** — khớp proxy của Vite; bỏ profile https/IIS Express của template.
- 2026-12-01 **Phase 3: ô tìm trên `Header` ghi từ khoá vào tham số URL `?q=` (`SEARCH_PARAM` trong `constants/routes.ts`); màn hình đọc bằng `useSearchParams` + `useDebounce`** — `Header` nằm ngoài trang nên cần một chỗ chung; URL không thêm nơi giữ trạng thái và tự xoá khi đổi màn hình; `/members` dùng lại (alternatives: đưa từ khoá vào `uiSlice` — trái mục đích "chỉ cho thông báo"; React Context — đã loại ở §3).
- 2026-12-01 **Phase 3: test API truyền chuỗi kết nối bằng `UseSetting`, không bằng `ConfigureAppConfiguration`** — `Program.cs` đọc `ConnectionStrings:Library` trước `builder.Build()`; với minimal hosting, cấu hình thêm bằng `ConfigureAppConfiguration` chỉ có hiệu lực sau `Build`, khiến test chạy nhầm trên DB dev (xem journal) (alternatives: đọc chuỗi kết nối trong lambda của `AddDbContext` — sửa code app chỉ vì test).
- 2026-12-01 **Phase 3: `test-setup.ts` thay `Request` bằng bản ghép URL tương đối với `location.origin`** — `Request` của Node không nhận `/api/...` như trình duyệt, nên test trang gọi API qua RTK Query không chạy được (alternatives: đặt `VITE_API_BASE_URL` tuyệt đối khi test — khác cấu hình thật). Lớp CSS mới cho bảng/form (`.toolbar`, `.card`, `.table`, `.input`, `.form-grid`, `.btn--sm`, `.btn--outline-danger`) dùng các biến ở §5.2.
- 2026-12-01 **Backend chạy được bằng Docker Compose (dịch vụ `api`, bật mặc định cùng `db`)** — yêu cầu thay đổi của người điều phối; thay quyết định "chỉ đóng gói CSDL" ở §2. Thêm `library-management-be/Dockerfile` (sdk:8.0 → aspnet:8.0), `.dockerignore`, biến `API_PORT`, `TZ` trong `.env.example`. `TZ=Asia/Ho_Chi_Minh` để "hôm nay" (FR-032) trong container khớp giờ Việt Nam. Vẫn giữ cách `dotnet run` cho lúc sửa code (alternatives: đặt `api` trong profile riêng — người điều phối chọn bật mặc định; đóng gói cả frontend — không có yêu cầu).
- 2026-12-02 **Frontend chạy được bằng Docker Compose (dịch vụ `web`, bật mặc định cùng `db`, `api`)** — yêu cầu thay đổi của người điều phối; thay quyết định "frontend chạy bằng Vite, không đóng gói" ở §2. Build tĩnh bằng `node:22-alpine`, phục vụ bằng `nginx:alpine`; nginx proxy `/api` tới `api:5080` nên giữ `VITE_API_BASE_URL=/api`, không sửa code FE. Cổng `${WEB_PORT:-8080}` để chạy song song được với `npm run dev`. Thêm `library-management-fe/Dockerfile`, `.dockerignore`, `nginx.conf`, biến `WEB_PORT` trong `.env.example` (alternatives: Vite dev server trong container — phải sửa `vite.config.ts`; cổng 5173 — trùng `npm run dev`; đặt `web` trong profile riêng — người điều phối chọn bật mặc định).
- 2026-12-03 **Chat log chuyển từ `specs/logs/chat/` ra `_chat/` ở gốc repo** — yêu cầu nộp bài của người điều phối (chat log của mọi phiên, kể cả subagent, nằm trong `_chat/`). Chỉ đổi vị trí thư mục tài liệu, không đổi chức năng, luật, API hay DB. `export_chat.py` đọc thêm phiên "không flow" (`~/library-noflow`, vào `_chat/raw/noflow/`) và transcript subagent (`<phiên>/subagents/*.jsonl`). Đường dẫn cũ trong các dòng nhật ký và tệp export cũ là lịch sử, không sửa Cùng đợt thêm `scripts/test-coverage.sh` (một lệnh chạy test BE + FE và in tổng coverage, ghi `test-output.txt`) theo yêu cầu nộp bài; các lệnh riêng lẻ trong README vẫn giữ nguyên. (alternatives: giữ `specs/logs/chat/` và thêm liên kết — không đáp ứng yêu cầu `_chat/`).
- 2026-12-09 **Năm xuất bản của sách: cột `Books.PublishedYear int NULL`, kiểm tra ở `BookService` với `TimeProvider`** — yêu cầu thay đổi của người ra đề (FR-033, OQ-09, OQ-11). Cận trên là năm của `today` nên không đặt CHECK trong DB; `BookService` thêm phụ thuộc `TimeProvider`. Thêm mã lỗi `BOOK_PUBLISHED_YEAR_INVALID` (bảng §5.3 thành 26 mã). Để lỗi "chữ / số thập phân" cũng trả mã này kèm `field = publishedYear` (thay vì `INVALID_REQUEST` không có `field` của model binding), request nhận `publishedYear` là số **hoặc** chuỗi rồi service tự phân tích (chi tiết ở DD) (alternatives: `int?` trong request — nhập chữ sẽ thành `INVALID_REQUEST` không chỉ rõ trường, trái OQ-11; CHECK cố định `<= 2026` — sai khi sang năm mới).
- 2026-12-09 **Sắp xếp sách ở backend bằng tham số `sort` (`year_asc` | `year_desc`)** — người điều phối chọn; luật "không có năm xếp cuối, cùng năm theo mã" nằm trong repository và được test bằng xUnit (FR-034). `sort` lạ → `INVALID_REQUEST`, giống `status` của `GET /api/loans` (alternatives: sắp ở frontend — luật không được đo trong coverage BE).
- 2026-12-09 **Đổi schema bằng cách tạo lại DB (`docker compose down -v`), vẫn giữ `EnsureCreated`** — người điều phối chọn; dữ liệu là seed hư cấu nên tạo lại không mất gì; ghi ở §9 (alternatives: chuyển sang EF Migrations — đổi quyết định ở trên, phạm vi rộng hơn yêu cầu). Seed có cả sách có năm và không có năm (OQ-15).
- 2026-12-09 **Bỏ phân trang ở cả 3 màn hình; xoá `components/Pagination.tsx`** — người ra đề trả lời OQ-12: đề không yêu cầu phân trang, đã có thì bỏ. Thay quyết định "Thêm phân trang phía frontend 10 dòng/trang" ngày 2026-12-01 ở trên; bảng hiện toàn bộ kết quả (§5.2). Ảnh hưởng DD `book.md`, `member.md`, `loan.md` (alternatives: giữ phân trang — trái trả lời của người ra đề).

## 12. Risks & Open Questions

- **Môi trường máy dev**: .NET SDK 8.0.425 nằm ở `~/.dotnet` (chưa có trong PATH mặc định), Node mặc định là v16 nên phải `nvm use 22` trước khi chạy lệnh FE. Ghi phiên bản thực tế vào README.
- **Trùng cổng 5080** giữa `api` trong compose và `dotnet run` → §7 và §9 ghi rõ chỉ chạy một trong hai (`docker compose stop api` trước khi `dotnet run`).
- **Cần Docker để chạy app và để chạy test** (Testcontainers). Người chấm phải có Docker mới chạy lại được coverage → ghi rõ yêu cầu Docker ở đầu README; kiểm tra Docker đang chạy trên máy trước Phase 0.
- **Ảnh mẫu UI là của một UI kit ngân hàng** → chỉ lấy bố cục và phong cách; không đưa logo, tên thương hiệu hay ảnh người vào app. Màu ở §5.2 là ước lượng từ ảnh.
- **.NET 8 hết hỗ trợ chính thức từ tháng 11/2026** → chấp nhận cho bài tập theo chỉ định của người dùng; ghi nhận ở đây. Nếu đổi sang .NET 10 thì ghi vào Decisions Log.
- **Phiên bản gói chưa được kiểm tra trên mạng** → xác minh phiên bản và cờ của `dotnet new`/`create-vite` khi scaffold; ghim phiên bản EF Core cùng major với .NET (8.x).
- **Câu hỏi mở OQ-01..OQ-05** (product.md §9) → thiết kế đang theo giả định tạm; nếu người ra đề trả lời khác thì cập nhật product.md → tệp này → DD trước khi sửa code.
- **Code ngoài lớp nghiệp vụ** (`Program.cs`, middleware, seed) kéo coverage xuống → có integration test qua `WebApplicationFactory`; nếu vẫn thiếu thì bổ sung test, không loại trừ tệp để "làm đẹp" số liệu.
