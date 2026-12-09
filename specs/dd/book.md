# DD — Sách (Book)

**Status**: Approved
**Created**: 2026-12-01 | **Updated**: 2026-12-02 (§6, §7 theo Review vòng 1, lỗi #1, #3); 2026-12-09 (yêu cầu thay đổi: năm xuất bản FR-033, sắp theo năm FR-034, bỏ phân trang OQ-12) | **Based on**: specs/product.md (US1, FR-001..FR-009, FR-033, FR-034, BR-04, OQ-06..OQ-15), specs/architecture.md (§3.1, §4 Book, §5.1, §5.2, §5.3, §11 ngày 2026-12-09)
**Tasks**: T050–T063 (specs/tasks.md, Phase 3); phần thay đổi 2026-12-09: task mới thêm bằng `/lite-tasks` sau khi DD được duyệt

> DD chỉ chốt những gì BD để ngỏ: luồng từng API, cách validate từng trường, **thứ tự kiểm tra luật**, tệp và test sẽ tạo. Luật của trường lấy từ architecture §4 (`Book.*`), mã lỗi và thông báo lấy từ §5.3; không đặt thêm mã lỗi mới.

## 1. Kiểu dữ liệu

### 1.1 DTO (`API/Dtos/BookDtos.cs`)

| Kiểu | Trường | Ghi chú |
|------|--------|---------|
| `BookDto : BaseDto` | `Code`, `Title`, `Author`, `Category`, `int? PublishedYear`, `int Quantity`, `int Available` | `Available = Quantity − số phiếu chưa trả` (§4). `PublishedYear = null` → JSON `null` (updated 2026-12-09) |
| `CreateBookRequest` | `string? Code`, `string? Title`, `string? Author`, `string? Category`, `JsonElement? PublishedYear`, `int? Quantity` | Mọi trường nullable để service tự trả `VALIDATION_REQUIRED` (thay vì model binding trả `INVALID_REQUEST`) |
| `UpdateBookRequest` | `string? Title`, `string? Author`, `string? Category`, `JsonElement? PublishedYear`, `int? Quantity` | **Không có `Code`**: nếu body gửi kèm `code` thì bị bỏ qua (FR-006) |
| `NextCodeDto` | `string Code` | Dữ liệu của `GET /api/books/next-code` (`{ code }`, §5.1). Dùng lại được cho thành viên |

`Quantity` sai kiểu JSON (chuỗi chữ, số thập phân như `1.5`) → model binding thất bại → `400 INVALID_REQUEST` (đã có ở Phase 2). Form FE dùng `<input type="number" step="1">` nên trường hợp này chỉ xảy ra khi gọi API trực tiếp.

`PublishedYear` (added 2026-12-09) **không** dùng `int?`: nếu dùng, nhập chữ hay số thập phân sẽ làm model binding thất bại → `INVALID_REQUEST` không có `field`, trái OQ-11 (lỗi phải chỉ rõ trường). Vì vậy request nhận `JsonElement?` (số **hoặc** chuỗi) và service tự phân tích theo §2 — mọi giá trị sai đều ra `BOOK_PUBLISHED_YEAR_INVALID` với `field = publishedYear`.

### 1.2 Repository (`IBookRepository : IBaseRepository<Book>`)

| Hàm | Trả về | Truy vấn |
|-----|--------|----------|
| `SearchAsync(string? search, string? category, BookSort sort)` | `IReadOnlyList<(Book Book, int ActiveLoans)>` | Chỉ sách `IsDeleted = false`. `search` (đã cắt khoảng trắng, khác rỗng): `ILIKE '%search%'` trên `Title` **hoặc** `Author`, ký tự `\`, `%`, `_` trong từ khoá được escape. `category` (đã cắt, khác rỗng): `Category = category` (khớp chính xác, giá trị lấy từ `GetCategoriesAsync`). Hai điều kiện kết hợp AND (FR-003). `ActiveLoans` = số `Loan` của sách có `ReturnDate is null`, tính trong cùng một truy vấn (sub-query `COUNT`). Sắp theo `sort` (updated 2026-12-09, FR-034), làm trong SQL trên toàn bộ kết quả đã lọc: `Code` → `ORDER BY Code`; `YearAsc` → `ORDER BY (PublishedYear IS NULL), PublishedYear, Code`; `YearDesc` → `ORDER BY (PublishedYear IS NULL), PublishedYear DESC, Code`. Sách không có năm luôn cuối ở cả hai chiều, cùng năm theo `Code` tăng dần |
| `GetCategoriesAsync()` | `IReadOnlyList<string>` | `DISTINCT Category` của sách chưa xoá, sắp A→Z |
| `CountActiveLoansAsync(int bookId)` | `int` | `COUNT(Loan)` với `BookId = bookId` và `ReturnDate is null` |

Kế thừa từ `BaseRepository<Book>`: `GetByCodeAsync` (bỏ qua đã xoá), `CodeExistsAsync` (tính cả đã xoá), `GetMaxCodeAsync`, `AddAsync`, `Update`, `SaveChangesAsync`.

`BookSort` (added 2026-12-09): `enum BookSort { Code, YearAsc, YearDesc }` trong `Domain/BookSort.cs` (cùng chỗ với `LoanStatus`). Service đổi chuỗi `sort` của API thành enum (§3.1), repository chỉ nhận enum.

Ghi chú: BD §3.1 chỉ ghi tên `SearchAsync(search, category)`, không chốt kiểu trả về. Trả kèm `ActiveLoans` để tính `Available` cho cả danh sách bằng một truy vấn, tránh gọi `CountActiveLoansAsync` cho từng sách.

### 1.3 Service (`IBookService : IBaseService<BookDto, CreateBookRequest, UpdateBookRequest>`)

Thêm `SearchAsync(string? search, string? category, string? sort) → IReadOnlyList<BookDto>` và `GetCategoriesAsync() → IReadOnlyList<string>`. `BookService` phụ thuộc `IBookRepository`, `CodeGenerator` và `TimeProvider` (updated 2026-12-09: cần năm hiện tại cho FR-033). Năm hiện tại lấy một lần trong hàm Create/Update: `DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime).Year` (cùng cách `MemberService` lấy hôm nay).

## 2. Validate từng trường

Áp dụng cho `CreateBookRequest` và `UpdateBookRequest` (trừ `Code` chỉ có ở Create). Mọi chuỗi **cắt khoảng trắng hai đầu trước khi kiểm tra** và lưu giá trị đã cắt (§4).

| Trường | `field` (JSON) | Nhãn trong thông báo | Kiểm tra theo thứ tự | Mã lỗi |
|--------|----------------|----------------------|----------------------|--------|
| Code | `code` | mã sách | 1. `null`/rỗng sau khi cắt → 2. không khớp `^B\d{4}$` (phân biệt hoa thường: `b0001` là sai) | `VALIDATION_REQUIRED` → `BOOK_CODE_INVALID` |
| Title | `title` | tên sách / Tên sách | 1. rỗng → 2. > 200 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 200) |
| Author | `author` | tác giả / Tác giả | 1. rỗng → 2. > 100 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 100) |
| Category | `category` | thể loại / Thể loại | 1. rỗng → 2. > 50 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 50) |
| PublishedYear | `publishedYear` | năm xuất bản | Không bắt buộc. Phân tích `JsonElement?`: không có / JSON `null` / chuỗi rỗng hoặc chỉ khoảng trắng → **không có năm** (`null`, hợp lệ). JSON số → phải là số nguyên (`TryGetInt32`; `2001.5` sai). JSON chuỗi → cắt khoảng trắng, phải khớp `^\d+$` và `int.TryParse` được (`"abc"`, `"2001.5"`, `"-5"` sai). Kiểu khác (`true`, mảng, object) sai. Sau đó: `< 1900` hoặc `> năm hiện tại` sai | `BOOK_PUBLISHED_YEAR_INVALID` (`{n}` = năm hiện tại) cho **mọi** trường hợp sai (OQ-11) |
| Quantity | `quantity` | số lượng | 1. `null` → 2. `< 1` hoặc `> 9999` | `VALIDATION_REQUIRED` → `BOOK_QUANTITY_INVALID` |

- `VALIDATION_REQUIRED` dùng nhãn chữ thường: "Vui lòng nhập tên sách."; `VALIDATION_MAX_LENGTH` dùng nhãn viết hoa chữ đầu: "Tên sách không được dài quá 200 ký tự." (`{field}` trong `ErrorMessages`).
- `ApiError.field` luôn là tên trường JSON (`code`, `title`, …) để FE hiện lỗi dưới đúng ô nhập.
- Độ dài tính theo `string.Length` sau khi cắt.
- Thứ tự trường theo thứ tự ô trên form: `code` → `title` → `author` → `category` → `publishedYear` → `quantity` (updated 2026-12-09). Năm hiện tại là hợp lệ (OQ-09).

## 3. Luồng từng API và thứ tự kiểm tra luật

Một yêu cầu vi phạm nhiều luật chỉ trả **lỗi đầu tiên** theo thứ tự dưới đây (§5.1). Nguyên tắc chung: **tồn tại → dữ liệu đầu vào (theo thứ tự trường ở §2) → luật cần đọc CSDL**.

Controller (`BooksController`, route `api/books`) chỉ gọi service và bọc kết quả bằng `ApiResponse<T>.Ok(...)`; lỗi nghiệp vụ do service ném `BusinessException` và `ErrorHandlingMiddleware` chuyển thành `ApiResponse` lỗi.

### 3.1 `GET /api/books?search=&category=&sort=` (FR-001, FR-002, FR-003, FR-034)

1. Đổi `sort` (updated 2026-12-09): `null`/rỗng → `BookSort.Code`; `year_asc` → `YearAsc`; `year_desc` → `YearDesc` (**phân biệt hoa thường**, như `status` của phiếu); giá trị khác → `400 INVALID_REQUEST`. Kiểm tra trước khi truy vấn.
2. `BookService.SearchAsync(search, category, sort)` → `IBookRepository.SearchAsync` (đã cắt khoảng trắng; chuỗi rỗng coi như không lọc).
3. Ánh xạ mỗi dòng sang `BookDto` với `Available = Quantity − ActiveLoans`, `PublishedYear` giữ nguyên (`null` nếu không có).
4. `200 ApiResponse<BookDto[]>`, thứ tự theo §1.2 (mặc định theo `code` tăng dần, OQ-07). Không có kết quả → mảng rỗng (không phải lỗi). Trả toàn bộ kết quả, không phân trang.

### 3.2 `GET /api/books/categories` (FR-003)

`BookService.GetCategoriesAsync()` → `200 string[]` sắp A→Z, chỉ từ sách chưa xoá.

### 3.3 `GET /api/books/next-code` (FR-004)

`CodeGenerator.NextAsync(repository, 'B', "sách")` → `200 { code }`. Mã lớn nhất tính cả sách đã xoá, nên mã của sách đã xoá không bao giờ được gợi ý lại (OQ-05). Vượt `B9999` → `409 CODE_EXHAUSTED` ("Đã hết mã khả dụng cho sách.").

Route chữ (`categories`, `next-code`) khai báo cụ thể nên được ưu tiên hơn `{code}`.

### 3.4 `GET /api/books/{code}`

1. `GetByCodeAsync(code)` (bỏ qua đã xoá). Không có → `404 BOOK_NOT_FOUND`.
2. `CountActiveLoansAsync(book.Id)` → `200 BookDto`.

### 3.5 `POST /api/books` (FR-004, FR-005)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | Validate theo §2, lần lượt `code` → `title` → `author` → `category` → `publishedYear` → `quantity` | `400` như §2 |
| 2 | `CodeExistsAsync(code)` — tính cả sách đã xoá | `409 BOOK_CODE_DUPLICATE` (`{code}` = mã đã cắt), `field = code` |
| 3 | Tạo `Book { IsDeleted = false }` với giá trị đã cắt và `PublishedYear` đã phân tích (có thể `null`) → `AddAsync` → `SaveChangesAsync` | — |
| 4 | Trả `201 ApiResponse<BookDto>` với `Available = Quantity` (sách mới chưa có phiếu) | — |

Mã do thủ thư nhập không cần liền kề mã gợi ý (vd. nhập `B0050` khi gợi ý `B0008` là hợp lệ nếu chưa dùng); lần gợi ý sau sẽ là `B0051`.

### 3.6 `PUT /api/books/{code}` (FR-005, FR-006, FR-007)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | `GetByCodeAsync(code)` | `404 BOOK_NOT_FOUND` (kể cả sách đã xoá) |
| 2 | Validate theo §2, lần lượt `title` → `author` → `category` → `publishedYear` → `quantity` | `400` như §2 |
| 3 | `activeLoans = CountActiveLoansAsync(book.Id)`; nếu `quantity < activeLoans` | `409 BOOK_QUANTITY_BELOW_ON_LOAN` (`{n}` = `activeLoans`), `field = quantity` |
| 4 | Gán `Title`, `Author`, `Category`, `PublishedYear`, `Quantity`; **không đụng `Code`** → `Update` → `SaveChangesAsync`. `publishedYear` không gửi / `null` / rỗng → `PublishedYear = null` (xoá năm, OQ-10; PUT thay toàn bộ như các trường khác) | — |
| 5 | Trả `200 BookDto` với `Available = Quantity − activeLoans` | — |

`quantity = activeLoans` là hợp lệ (số còn lại = 0).

### 3.7 `DELETE /api/books/{code}` (FR-008, FR-009, BR-04)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | `GetByCodeAsync(code)` | `404 BOOK_NOT_FOUND` (xoá lần hai cũng 404) |
| 2 | `CountActiveLoansAsync(book.Id) > 0` | `409 BOOK_HAS_ACTIVE_LOANS` |
| 3 | `IsDeleted = true` → `Update` → `SaveChangesAsync` (xoá mềm, không xoá dòng) | — |
| 4 | `200 ApiResponse<object>` với `data = null` | — |

Sau khi xoá: sách không còn trong `GET /api/books`, `GET /api/books/{code}` (404), `GET /api/books/categories` (nếu là sách cuối của thể loại đó); các `Loan` cũ vẫn trỏ tới dòng `Book` nên `LoanDto.bookTitle` còn nguyên (FR-009). Phần lựa chọn sách khi lập phiếu dùng `GET /api/books` nên cũng không thấy sách đã xoá.

## 4. Đăng ký và seed

- `Program.cs`: `AddScoped<IBookRepository, BookRepository>()`, `AddScoped<IBookService, BookService>()`, `AddScoped<CodeGenerator>()` (nếu chưa có).
- `Data/SeedData.cs` (T058): gọi sau `EnsureCreated()` trong `Program.cs`; **chỉ chạy khi bảng `Books` chưa có dòng nào** (kể cả đã xoá). Tạo 10 sách `B0001..B0010`, 4 thể loại. Cột Năm XB thêm ngày 2026-12-09 (OQ-15): có cả sách có năm và không có năm, có hai cặp cùng năm (1952, 1988) để thấy luật "cùng năm theo mã"; sách thêm ở seed các phase sau (T098) để `PublishedYear = null`:

| Mã | Tên | Tác giả | Thể loại | Năm XB | SL |
|----|-----|---------|----------|--------|----|
| B0001 | Dế Mèn phiêu lưu ký | Tô Hoài | Thiếu nhi | 1941 | 5 |
| B0002 | Vợ chồng A Phủ | Tô Hoài | Văn học Việt Nam | 1952 | 3 |
| B0003 | Số đỏ | Vũ Trọng Phụng | Văn học Việt Nam | 1936 | 2 |
| B0004 | Tắt đèn | Ngô Tất Tố | Văn học Việt Nam | — | 2 |
| B0005 | Nhà giả kim | Paulo Coelho | Văn học nước ngoài | 1988 | 4 |
| B0006 | Ông già và biển cả | Ernest Hemingway | Văn học nước ngoài | 1952 | 2 |
| B0007 | Hoàng tử bé | Antoine de Saint-Exupéry | Thiếu nhi | 1943 | 3 |
| B0008 | Lược sử thời gian | Stephen Hawking | Khoa học | 1988 | 2 |
| B0009 | Vũ trụ | Carl Sagan | Khoa học | — | 1 |
| B0010 | Đất rừng phương Nam | Đoàn Giỏi | Thiếu nhi | 1957 | 3 |

  Phiếu mượn, sách hết cuốn và sách đã xoá mềm được seed ở T098 (Phase 5), không làm ở đây. Ở Phase 3 mọi sách có `Available = Quantity`. Khi các phase sau thêm seed thành viên/phiếu trên một DB đã có sách, chạy `docker compose down -v` để seed lại từ đầu. Cũng vậy sau khi thêm cột `PublishedYear` (2026-12-09): `EnsureCreated` không thêm cột vào DB cũ (architecture §9).

## 5. Frontend (`FE/features/books/`)

| Tệp | Nội dung |
|-----|----------|
| `booksApi.ts` | `baseApi.injectEndpoints`: `getBooks({ search, category, sort })` (GET, bỏ `sort` khi sắp theo mã; updated 2026-12-09; `providesTags: ['Books']`), `getBookCategories` (`['Books']`), `getNextBookCode` (không cache: `keepUnusedDataFor: 0`, gọi lại mỗi lần mở form thêm), `createBook`, `updateBook({ code, ...body })`, `deleteBook(code)` (đều `invalidatesTags: ['Books']`) |
| `BookListPage.tsx` | Tiêu đề "Sách". Ô tìm trên `Header` → `useDebounce` 300 ms → tham số `search`. Thanh công cụ: `<select>` thể loại ("Tất cả thể loại" + danh sách từ `getBookCategories`), nút "+ Thêm sách". Bảng: Mã, Tên sách, Tác giả, Thể loại, Năm XB (`—` khi `null`), Số lượng, Còn lại, cột nút viền Sửa / Xoá. Tiêu đề "Năm XB" là `<button>`: bấm đổi vòng `undefined` → `year_asc` (▲) → `year_desc` (▼) → `undefined`, giữ `search` và `category` (FR-034, architecture §5.2); `aria-sort` trên `<th>` là `ascending`/`descending`/`none`. Hiện toàn bộ kết quả, **không phân trang** (updated 2026-12-09, OQ-12). Loading: `MESSAGES.loading`; rỗng: `EmptyState` "Không có sách nào"; lỗi tải: `ErrorBanner` |
| `BookForm.tsx` | `Modal` form 2 cột: Mã, Tên sách, Tác giả, Thể loại, Năm xuất bản (không bắt buộc; `type="number"`, không đặt `min`/`max`/`step` riêng — form đã `noValidate` nên trình duyệt không chặn; added 2026-12-09, người điều phối chọn). Giá trị gửi lên: (a) `validity.badInput = true` (thủ thư gõ chữ, ô hiện chữ nhưng `value` rỗng) → gửi chuỗi `"invalid"` để backend trả `BOOK_PUBLISHED_YEAR_INVALID` dưới ô năm — **không** được coi là rỗng, nếu không sách sẽ bị lưu im lặng thành "không có năm"; FE không tự sinh thông báo (thông báo chỉ lấy từ backend, BD §5.3); (b) `value` rỗng → `null`; (c) còn lại → `Number(value)` (số thập phân như `2001.5` vẫn gửi dạng số, backend từ chối). Chế độ sửa điền sẵn năm hiện có, xoá trắng = xoá năm, Số lượng (`type="number" min=1 max=9999 step=1`). Chế độ thêm: mã điền sẵn từ `getNextBookCode`, sửa được. Chế độ sửa: mã `disabled`, không gửi `code`. Lỗi có `field` → hiện dưới ô đó qua `FormField`; lỗi không có `field` → `ErrorBanner` đầu dialog. Lưu thành công → đóng dialog (danh sách tự làm mới nhờ tag) |
| `BookListPage.tsx` (Xoá) | `ConfirmDialog` "Xoá sách {tên}?"; lỗi (vd. `BOOK_HAS_ACTIVE_LOANS`) hiện bằng `ErrorBanner` trong dialog xác nhận |

FE không tự kiểm tra luật nghiệp vụ (BD §1); chỉ dùng thuộc tính HTML (`required`, `min`, `max`) để hỗ trợ nhập, backend vẫn là nơi quyết định.

## 6. Tệp sẽ tạo / sửa

| Task | Tệp |
|------|-----|
| T050 | `API/Dtos/BookDtos.cs` (gồm `NextCodeDto`) |
| T051 | `API/Repositories/Interfaces/IBookRepository.cs`, `API/Repositories/BookRepository.cs` |
| T052 | `API/Services/Interfaces/IBookService.cs`, `API/Services/BookService.cs` |
| T053 | `API/Controllers/BooksController.cs`, `API/Program.cs` (DI) |
| T054–T056 | `TEST/Books/BookServiceTests.cs` |
| T057 | `TEST/Api/ApiTests.cs` |
| T058 | `API/Data/SeedData.cs`, `API/Program.cs` |
| T059–T062 | `FE/features/books/booksApi.ts`, `BookListPage.tsx`, `BookForm.tsx`; `FE/App.tsx` (gắn route `/books`) |
| T060 (dùng chung) | `FE/components/layout/Header.tsx` (ô tìm ghi từ khoá vào `?q=`), `FE/constants/routes.ts` (`SEARCH_PARAM`) — architecture §11 |
| T060–T062 (dùng chung) | `FE/constants/messages.ts` (nhãn Lưu, Sửa, Xoá, "Tất cả thể loại", "+ Thêm sách"), `FE/styles.css` (`.toolbar`, `.card`, `.table`, `.input`, `.form-grid`, `.btn--sm`, `.btn--outline-danger`) |
| T063 | `FE/features/books/BookListPage.test.tsx`; `FE/test-setup.ts` (`Request` ghép URL tương đối với `location.origin`, architecture §11) |

| Thay đổi 2026-12-09 (BE) | `API/Domain/Book.cs` (`int? PublishedYear`), `API/Domain/BookSort.cs` (mới), `API/Data/LibraryDbContext.cs` (nếu cần cấu hình cột), `API/Dtos/BookDtos.cs`, `API/Repositories/Interfaces/IBookRepository.cs`, `API/Repositories/BookRepository.cs`, `API/Services/Interfaces/IBookService.cs`, `API/Services/BookService.cs`, `API/Controllers/BooksController.cs` (query `sort`), `API/Errors/ErrorCodes.cs`, `API/Errors/ErrorMessages.cs` (`BOOK_PUBLISHED_YEAR_INVALID`), `API/Data/SeedData.cs` (năm của 10 sách), `TEST/Books/BookServiceTests.cs`, `TEST/Api/ApiTests.cs`, chỗ dựng `BookService` trong test (thêm `TimeProvider`) |
| Thay đổi 2026-12-09 (FE) | `FE/api/types.ts` (`BookDto.publishedYear`), `FE/features/books/booksApi.ts`, `BookListPage.tsx`, `BookForm.tsx`, `BookListPage.test.tsx`, `FE/constants/messages.ts` (nhãn "Năm XB", "Năm xuất bản"); bỏ phân trang: **xoá** `FE/components/Pagination.tsx` và `FE/components/Pagination.test.tsx`; sửa `FE/features/members/MemberListPage.tsx`, `FE/features/loans/LoanListPage.tsx` (bỏ `Pagination`, theo DD member §5, loan §5); `FE/styles.css` nếu còn lớp chỉ dùng cho phân trang |
| Thay đổi 2026-12-09 (tài liệu) | `README.md` (ghi `docker compose down -v` sau khi đổi schema) |

Các tệp "dùng chung" ở trên không riêng của Sách; entity sau dùng lại và chỉ thêm vào, không đổi hành vi đã có. (updated 2026-12-02, Review #1)

## 7. Test sẽ có

Test service dựng `BookService` với `BookRepository` thật trên `TestDb` (PostgreSQL qua Testcontainers). Phiếu mượn cần cho FR-007/BR-04/FR-009 được chèn thẳng bằng `LibraryDbContext` (chưa có `LoanService`), kèm một `Member` tối thiểu.

**`TEST/Books/BookServiceTests.cs`**

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR001_lists_books_with_available` | Sách SL 5 có 2 phiếu chưa trả + 1 phiếu đã trả → `Available = 3`; đủ 6 trường; sắp theo mã | US1-1 |
| `FR002_search_matches_title_case_insensitive` | Tìm "dế mèn" ra "Dế Mèn phiêu lưu ký" | US1-2 |
| `FR002_search_matches_author_case_insensitive` | Tìm "tô hoài" ra sách của Tô Hoài | US1-2 |
| `FR002_search_treats_wildcards_literally` | Tìm "%" không trả mọi sách | — |
| `FR003_filters_by_category` | Lọc một thể loại chỉ ra sách thể loại đó | US1-3 |
| `FR003_combines_search_and_category` | Tìm + lọc kết hợp AND | US1-3 |
| `FR003_categories_distinct_sorted_without_deleted` | Danh mục không trùng, A→Z, bỏ thể loại chỉ có ở sách đã xoá | US1-3 |
| `FR004_next_code_follows_max_code` | Có `B0007` → gợi ý `B0008` | US1-4 |
| `FR004_next_code_counts_deleted_books` | `B0007` đã xoá vẫn làm gợi ý là `B0008` | US1-4 |
| `FR004_creates_book_with_available_equal_quantity` | Tạo hợp lệ (giá trị được cắt khoảng trắng) → `Available = Quantity`, đọc lại được | US1-5 |
| `FR004_accepts_code_other_than_suggested` | Nhập mã khác mã gợi ý vẫn tạo được | US1-4 |
| `FR004_rejects_invalid_code_format` | `B12`, `b0001`, `X0001`, `B00012` → `BOOK_CODE_INVALID`, `field = code` | US1-6 |
| `FR004_rejects_duplicate_code` | Trùng mã sách đang có → `BOOK_CODE_DUPLICATE` | US1-6 |
| `FR004_rejects_code_of_deleted_book` | Trùng mã sách đã xoá → `BOOK_CODE_DUPLICATE` | US1-6 |
| `FR005_rejects_missing_required_fields` | Thiếu/rỗng/chỉ khoảng trắng từng trường → `VALIDATION_REQUIRED` đúng `field` | US1-6 |
| `FR005_rejects_quantity_out_of_range` | 0, −1, 10000 → `BOOK_QUANTITY_INVALID` | — |
| `FR005_rejects_too_long_fields` | Tên 201, tác giả 101, thể loại 51 ký tự → `VALIDATION_MAX_LENGTH` | — |
| `FR005_reports_first_error_in_field_order` | Sai cả mã lẫn tên → chỉ báo lỗi `code` | — |
| `FR006_updates_fields_but_not_code` | Sửa tên/tác giả/thể loại/SL thành công; mã giữ nguyên | US1-7 |
| `FR006_update_unknown_or_deleted_book_not_found` | Sửa mã không có / đã xoá → `BOOK_NOT_FOUND` | — |
| `FR007_rejects_quantity_below_active_loans` | SL 5, 3 phiếu chưa trả, sửa thành 2 → `BOOK_QUANTITY_BELOW_ON_LOAN`, thông báo có "(3)" | US1-8 |
| `FR007_allows_quantity_equal_active_loans` | Sửa thành 3 → hợp lệ, `Available = 0` | US1-8 |
| `BR04_FR008_rejects_delete_book_with_active_loan` | Còn phiếu chưa trả → `BOOK_HAS_ACTIVE_LOANS`, sách vẫn còn. Tên mang cả `BR04` và `FR008` vì FR-008 là BR-04 áp cho sách (updated 2026-12-02, Review #3) | US1-9 |
| `FR009_soft_deleted_book_hidden_but_kept_on_loans` | Chỉ còn phiếu đã trả → xoá được; biến mất khỏi danh sách và `GetByCode` (404); dòng `Book` vẫn còn với `IsDeleted = true`, phiếu cũ vẫn đọc được tên sách | US1-10 |
| `FR009_delete_twice_not_found` | Xoá lần hai → `BOOK_NOT_FOUND` | — |
| `FR033_creates_book_with_published_year` | Tạo với `publishedYear` là số `1988` và là chuỗi `" 1988 "` → lưu `1988`, DTO trả `1988` (added 2026-12-09) | US1-11 |
| `FR033_published_year_is_optional` | Không gửi / `null` / `""` / `"  "` → tạo được, `PublishedYear = null` | US1-11 |
| `FR033_accepts_boundary_years` | `FakeTimeProvider` = 2026-12-09: `1900` và `2026` hợp lệ | US1-11 |
| `FR033_rejects_year_out_of_range` | `1899`, `2027` (năm hiện tại 2026), `0`, `-5` → `BOOK_PUBLISHED_YEAR_INVALID`, `field = publishedYear`, thông báo chứa "2026" | US1-12 |
| `FR033_rejects_non_integer_year` | `"abc"`, `"2001.5"`, số `2001.5`, `true` → `BOOK_PUBLISHED_YEAR_INVALID`, `field = publishedYear` | US1-12 |
| `FR033_upper_bound_follows_today` | Đổi `FakeTimeProvider` sang 2027-01-01 → `2027` hợp lệ | US1-12 |
| `FR033_update_sets_and_clears_year` | Sửa sách: đặt năm `1952`, rồi gửi `null` → năm bị xoá; sửa với năm sai → lỗi, sách giữ năm cũ | US1-11, US1-12 |
| `FR033_reports_first_error_in_field_order` | Sai cả năm lẫn số lượng → chỉ báo `publishedYear`; sai cả thể loại lẫn năm → chỉ báo `category` | — |
| `FR034_default_sort_is_code` | Không có `sort` → theo mã tăng dần dù năm lộn xộn | US1-1 |
| `FR034_sorts_year_asc_nulls_last` | Sách 1988, 1952, không năm, 1952 → `year_asc`: 1952 (mã nhỏ trước), 1952, 1988, không năm | US1-13 |
| `FR034_sorts_year_desc_nulls_last` | Cùng dữ liệu → `year_desc`: 1988, 1952, 1952 (theo mã), không năm; nhiều sách không năm xếp theo mã | US1-13 |
| `FR034_sort_combines_with_search_and_category` | Tìm + lọc + `year_desc` → chỉ sách khớp, đúng thứ tự | US1-14 |
| `FR034_rejects_unknown_sort` | `"year"`, `"YEAR_ASC"`, `"title"` → `INVALID_REQUEST` | — |

**`TEST/Api/ApiTests.cs`** (thêm, qua `WebApplicationFactory`)

| Test | Kiểm tra |
|------|----------|
| `Books_post_returns_201_with_api_response` | `201`, `success = true`, `data.code` đúng |
| `Books_get_unknown_returns_404_book_not_found` | `404`, `error.code = BOOK_NOT_FOUND` |
| `Books_post_duplicate_returns_409` | `409`, `error.code = BOOK_CODE_DUPLICATE`, `error.field = code` |
| `Books_post_invalid_returns_400_with_field` | `400`, `error.code = VALIDATION_REQUIRED`, `error.field = title` |
| `Books_put_and_delete_return_200` | `PUT` → `200` với DTO mới; `DELETE` → `200`, `data = null`; `GET` sau đó → `404` |
| `Books_next_code_and_categories_return_200` | `next-code` trả `{ code }`; `categories` trả mảng |
| `Books_post_invalid_year_returns_400_with_field` | Body `publishedYear: "abc"` → `400`, `error.code = BOOK_PUBLISHED_YEAR_INVALID`, `error.field = publishedYear` (không phải `INVALID_REQUEST`) (added 2026-12-09) |
| `Books_get_with_sort_returns_ordered` | `GET /api/books?sort=year_asc` → `200`, thứ tự đúng, sách không năm cuối; `sort=abc` → `400 INVALID_REQUEST` |

**`FE/features/books/BookListPage.test.tsx`** (T063, mock `fetch`)

| Test | Kiểm tra |
|------|----------|
| hiện dòng sách | API trả 2 sách → bảng có 2 dòng với mã, tên, số còn lại |
| hiện ErrorBanner khi API lỗi | API trả `ApiResponse` lỗi → thấy `[INTERNAL_ERROR] …` |
| hiện cột Năm XB | Sách có năm hiện năm, sách `publishedYear = null` hiện `—` (added 2026-12-09) |
| gõ chữ ở ô năm báo lỗi | Ô Năm xuất bản có `validity.badInput = true` (giả lập bằng `Object.defineProperty`, vì jsdom không tự đặt) → body gửi `publishedYear: "invalid"`; API trả `BOOK_PUBLISHED_YEAR_INVALID`, `field = publishedYear` → lỗi hiện dưới ô Năm xuất bản (added 2026-12-09) |
| bấm tiêu đề Năm XB đổi sort | Lần 1 gọi API với `sort=year_asc`, lần 2 `sort=year_desc`, lần 3 không có `sort`; `search`/`category` vẫn giữ |
| hiện toàn bộ dòng, không phân trang | API trả 12 sách → bảng có đủ 12 dòng, không có nút trang |

`FE/components/Pagination.test.tsx` bị xoá cùng `Pagination.tsx` (2026-12-09). Test của `MemberListPage`/`LoanListPage` (nếu có) không được phụ thuộc phân trang.

## 8. Ngoài phạm vi của DD này

- Phiếu mượn (tạo/trả) — DD `loan.md`. Ở đây chỉ **đọc** số phiếu chưa trả.
- Khôi phục sách đã xoá, sửa mã sách, nhập/xuất (product.md §7).
- Xử lý hai người sửa cùng lúc (product.md §8: chỉ một thủ thư).
