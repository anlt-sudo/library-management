# DD — Sách (Book)

**Status**: Approved
**Created**: 2026-12-01 | **Updated**: 2026-12-02 (§6, §7 theo Review vòng 1, lỗi #1, #3) | **Based on**: specs/product.md (US1, FR-001..FR-009, BR-04), specs/architecture.md (§3.1, §4 Book, §5.1, §5.2, §5.3)
**Tasks**: T050–T063 (specs/tasks.md, Phase 3)

> DD chỉ chốt những gì BD để ngỏ: luồng từng API, cách validate từng trường, **thứ tự kiểm tra luật**, tệp và test sẽ tạo. Luật của trường lấy từ architecture §4 (`Book.*`), mã lỗi và thông báo lấy từ §5.3; không đặt thêm mã lỗi mới.

## 1. Kiểu dữ liệu

### 1.1 DTO (`API/Dtos/BookDtos.cs`)

| Kiểu | Trường | Ghi chú |
|------|--------|---------|
| `BookDto : BaseDto` | `Code`, `Title`, `Author`, `Category`, `int Quantity`, `int Available` | `Available = Quantity − số phiếu chưa trả` (§4) |
| `CreateBookRequest` | `string? Code`, `string? Title`, `string? Author`, `string? Category`, `int? Quantity` | Mọi trường nullable để service tự trả `VALIDATION_REQUIRED` (thay vì model binding trả `INVALID_REQUEST`) |
| `UpdateBookRequest` | `string? Title`, `string? Author`, `string? Category`, `int? Quantity` | **Không có `Code`**: nếu body gửi kèm `code` thì bị bỏ qua (FR-006) |
| `NextCodeDto` | `string Code` | Dữ liệu của `GET /api/books/next-code` (`{ code }`, §5.1). Dùng lại được cho thành viên |

`Quantity` sai kiểu JSON (chuỗi chữ, số thập phân như `1.5`) → model binding thất bại → `400 INVALID_REQUEST` (đã có ở Phase 2). Form FE dùng `<input type="number" step="1">` nên trường hợp này chỉ xảy ra khi gọi API trực tiếp.

### 1.2 Repository (`IBookRepository : IBaseRepository<Book>`)

| Hàm | Trả về | Truy vấn |
|-----|--------|----------|
| `SearchAsync(string? search, string? category)` | `IReadOnlyList<(Book Book, int ActiveLoans)>` | Chỉ sách `IsDeleted = false`. `search` (đã cắt khoảng trắng, khác rỗng): `ILIKE '%search%'` trên `Title` **hoặc** `Author`, ký tự `\`, `%`, `_` trong từ khoá được escape. `category` (đã cắt, khác rỗng): `Category = category` (khớp chính xác, giá trị lấy từ `GetCategoriesAsync`). Hai điều kiện kết hợp AND (FR-003). `ActiveLoans` = số `Loan` của sách có `ReturnDate is null`, tính trong cùng một truy vấn (sub-query `COUNT`). Sắp theo `Code` tăng dần |
| `GetCategoriesAsync()` | `IReadOnlyList<string>` | `DISTINCT Category` của sách chưa xoá, sắp A→Z |
| `CountActiveLoansAsync(int bookId)` | `int` | `COUNT(Loan)` với `BookId = bookId` và `ReturnDate is null` |

Kế thừa từ `BaseRepository<Book>`: `GetByCodeAsync` (bỏ qua đã xoá), `CodeExistsAsync` (tính cả đã xoá), `GetMaxCodeAsync`, `AddAsync`, `Update`, `SaveChangesAsync`.

Ghi chú: BD §3.1 chỉ ghi tên `SearchAsync(search, category)`, không chốt kiểu trả về. Trả kèm `ActiveLoans` để tính `Available` cho cả danh sách bằng một truy vấn, tránh gọi `CountActiveLoansAsync` cho từng sách.

### 1.3 Service (`IBookService : IBaseService<BookDto, CreateBookRequest, UpdateBookRequest>`)

Thêm `SearchAsync(string? search, string? category) → IReadOnlyList<BookDto>` và `GetCategoriesAsync() → IReadOnlyList<string>`. `BookService` phụ thuộc `IBookRepository` và `CodeGenerator`. Không dùng "hôm nay" nên không cần `TimeProvider`.

## 2. Validate từng trường

Áp dụng cho `CreateBookRequest` và `UpdateBookRequest` (trừ `Code` chỉ có ở Create). Mọi chuỗi **cắt khoảng trắng hai đầu trước khi kiểm tra** và lưu giá trị đã cắt (§4).

| Trường | `field` (JSON) | Nhãn trong thông báo | Kiểm tra theo thứ tự | Mã lỗi |
|--------|----------------|----------------------|----------------------|--------|
| Code | `code` | mã sách | 1. `null`/rỗng sau khi cắt → 2. không khớp `^B\d{4}$` (phân biệt hoa thường: `b0001` là sai) | `VALIDATION_REQUIRED` → `BOOK_CODE_INVALID` |
| Title | `title` | tên sách / Tên sách | 1. rỗng → 2. > 200 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 200) |
| Author | `author` | tác giả / Tác giả | 1. rỗng → 2. > 100 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 100) |
| Category | `category` | thể loại / Thể loại | 1. rỗng → 2. > 50 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 50) |
| Quantity | `quantity` | số lượng | 1. `null` → 2. `< 1` hoặc `> 9999` | `VALIDATION_REQUIRED` → `BOOK_QUANTITY_INVALID` |

- `VALIDATION_REQUIRED` dùng nhãn chữ thường: "Vui lòng nhập tên sách."; `VALIDATION_MAX_LENGTH` dùng nhãn viết hoa chữ đầu: "Tên sách không được dài quá 200 ký tự." (`{field}` trong `ErrorMessages`).
- `ApiError.field` luôn là tên trường JSON (`code`, `title`, …) để FE hiện lỗi dưới đúng ô nhập.
- Độ dài tính theo `string.Length` sau khi cắt.

## 3. Luồng từng API và thứ tự kiểm tra luật

Một yêu cầu vi phạm nhiều luật chỉ trả **lỗi đầu tiên** theo thứ tự dưới đây (§5.1). Nguyên tắc chung: **tồn tại → dữ liệu đầu vào (theo thứ tự trường ở §2) → luật cần đọc CSDL**.

Controller (`BooksController`, route `api/books`) chỉ gọi service và bọc kết quả bằng `ApiResponse<T>.Ok(...)`; lỗi nghiệp vụ do service ném `BusinessException` và `ErrorHandlingMiddleware` chuyển thành `ApiResponse` lỗi.

### 3.1 `GET /api/books?search=&category=` (FR-001, FR-002, FR-003)

1. `BookService.SearchAsync(search, category)` → `IBookRepository.SearchAsync` (đã cắt khoảng trắng; chuỗi rỗng coi như không lọc).
2. Ánh xạ mỗi dòng sang `BookDto` với `Available = Quantity − ActiveLoans`.
3. `200 ApiResponse<BookDto[]>`, sắp theo `code`. Không có kết quả → mảng rỗng (không phải lỗi).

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
| 1 | Validate theo §2, lần lượt `code` → `title` → `author` → `category` → `quantity` | `400` như §2 |
| 2 | `CodeExistsAsync(code)` — tính cả sách đã xoá | `409 BOOK_CODE_DUPLICATE` (`{code}` = mã đã cắt), `field = code` |
| 3 | Tạo `Book { IsDeleted = false }` với giá trị đã cắt → `AddAsync` → `SaveChangesAsync` | — |
| 4 | Trả `201 ApiResponse<BookDto>` với `Available = Quantity` (sách mới chưa có phiếu) | — |

Mã do thủ thư nhập không cần liền kề mã gợi ý (vd. nhập `B0050` khi gợi ý `B0008` là hợp lệ nếu chưa dùng); lần gợi ý sau sẽ là `B0051`.

### 3.6 `PUT /api/books/{code}` (FR-005, FR-006, FR-007)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | `GetByCodeAsync(code)` | `404 BOOK_NOT_FOUND` (kể cả sách đã xoá) |
| 2 | Validate theo §2, lần lượt `title` → `author` → `category` → `quantity` | `400` như §2 |
| 3 | `activeLoans = CountActiveLoansAsync(book.Id)`; nếu `quantity < activeLoans` | `409 BOOK_QUANTITY_BELOW_ON_LOAN` (`{n}` = `activeLoans`), `field = quantity` |
| 4 | Gán `Title`, `Author`, `Category`, `Quantity`; **không đụng `Code`** → `Update` → `SaveChangesAsync` | — |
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
- `Data/SeedData.cs` (T058): gọi sau `EnsureCreated()` trong `Program.cs`; **chỉ chạy khi bảng `Books` chưa có dòng nào** (kể cả đã xoá). Tạo 10 sách `B0001..B0010`, 4 thể loại:

| Mã | Tên | Tác giả | Thể loại | SL |
|----|-----|---------|----------|----|
| B0001 | Dế Mèn phiêu lưu ký | Tô Hoài | Thiếu nhi | 5 |
| B0002 | Vợ chồng A Phủ | Tô Hoài | Văn học Việt Nam | 3 |
| B0003 | Số đỏ | Vũ Trọng Phụng | Văn học Việt Nam | 2 |
| B0004 | Tắt đèn | Ngô Tất Tố | Văn học Việt Nam | 2 |
| B0005 | Nhà giả kim | Paulo Coelho | Văn học nước ngoài | 4 |
| B0006 | Ông già và biển cả | Ernest Hemingway | Văn học nước ngoài | 2 |
| B0007 | Hoàng tử bé | Antoine de Saint-Exupéry | Thiếu nhi | 3 |
| B0008 | Lược sử thời gian | Stephen Hawking | Khoa học | 2 |
| B0009 | Vũ trụ | Carl Sagan | Khoa học | 1 |
| B0010 | Đất rừng phương Nam | Đoàn Giỏi | Thiếu nhi | 3 |

  Phiếu mượn, sách hết cuốn và sách đã xoá mềm được seed ở T098 (Phase 5), không làm ở đây. Ở Phase 3 mọi sách có `Available = Quantity`. Khi các phase sau thêm seed thành viên/phiếu trên một DB đã có sách, chạy `docker compose down -v` để seed lại từ đầu.

## 5. Frontend (`FE/features/books/`)

| Tệp | Nội dung |
|-----|----------|
| `booksApi.ts` | `baseApi.injectEndpoints`: `getBooks({ search, category })` (GET, `providesTags: ['Books']`), `getBookCategories` (`['Books']`), `getNextBookCode` (không cache: `keepUnusedDataFor: 0`, gọi lại mỗi lần mở form thêm), `createBook`, `updateBook({ code, ...body })`, `deleteBook(code)` (đều `invalidatesTags: ['Books']`) |
| `BookListPage.tsx` | Tiêu đề "Sách". Ô tìm trên `Header` → `useDebounce` 300 ms → tham số `search`. Thanh công cụ: `<select>` thể loại ("Tất cả thể loại" + danh sách từ `getBookCategories`), nút "+ Thêm sách". Bảng: Mã, Tên sách, Tác giả, Thể loại, Số lượng, Còn lại, cột nút viền Sửa / Xoá. `Pagination` 10 dòng/trang, về trang 1 khi đổi `search` hoặc `category`. Loading: `MESSAGES.loading`; rỗng: `EmptyState` "Không có sách nào"; lỗi tải: `ErrorBanner` |
| `BookForm.tsx` | `Modal` form 2 cột: Mã, Tên sách, Tác giả, Thể loại, Số lượng (`type="number" min=1 max=9999 step=1`). Chế độ thêm: mã điền sẵn từ `getNextBookCode`, sửa được. Chế độ sửa: mã `disabled`, không gửi `code`. Lỗi có `field` → hiện dưới ô đó qua `FormField`; lỗi không có `field` → `ErrorBanner` đầu dialog. Lưu thành công → đóng dialog (danh sách tự làm mới nhờ tag) |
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

**`TEST/Api/ApiTests.cs`** (thêm, qua `WebApplicationFactory`)

| Test | Kiểm tra |
|------|----------|
| `Books_post_returns_201_with_api_response` | `201`, `success = true`, `data.code` đúng |
| `Books_get_unknown_returns_404_book_not_found` | `404`, `error.code = BOOK_NOT_FOUND` |
| `Books_post_duplicate_returns_409` | `409`, `error.code = BOOK_CODE_DUPLICATE`, `error.field = code` |
| `Books_post_invalid_returns_400_with_field` | `400`, `error.code = VALIDATION_REQUIRED`, `error.field = title` |
| `Books_put_and_delete_return_200` | `PUT` → `200` với DTO mới; `DELETE` → `200`, `data = null`; `GET` sau đó → `404` |
| `Books_next_code_and_categories_return_200` | `next-code` trả `{ code }`; `categories` trả mảng |

**`FE/features/books/BookListPage.test.tsx`** (T063, mock `fetch`)

| Test | Kiểm tra |
|------|----------|
| hiện dòng sách | API trả 2 sách → bảng có 2 dòng với mã, tên, số còn lại |
| hiện ErrorBanner khi API lỗi | API trả `ApiResponse` lỗi → thấy `[INTERNAL_ERROR] …` |

## 8. Ngoài phạm vi của DD này

- Phiếu mượn (tạo/trả) — DD `loan.md`. Ở đây chỉ **đọc** số phiếu chưa trả.
- Khôi phục sách đã xoá, sửa mã sách, nhập/xuất (product.md §7).
- Xử lý hai người sửa cùng lúc (product.md §8: chỉ một thủ thư).
