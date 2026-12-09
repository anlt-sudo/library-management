# Review — book

**Vòng**: 1 | **Ngày**: 2026-12-02 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng, mở bằng `.claude/settings.reviewer.json`. Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.` (không tạo được tệp) → cấu hình đúng.
- `git status`: sạch. Đối chiếu commit `244f96b` (feat: book module) với `a833cd0` (cha); xem thêm `e97c846`, `7408708` (docker compose) để tách phần ngoài phạm vi entity.
- Căn cứ: `specs/principles.md`, `specs/dd/book.md` (Approved), `specs/architecture.md` §3.1, §4 Book, §5.1, §5.3, §7, §8; `specs/product.md` FR-001..FR-009, BR-04.
- Tệp đã đọc:
  - BE: `Dtos/BookDtos.cs`, `Repositories/Interfaces/IBookRepository.cs`, `Repositories/BookRepository.cs`, `Services/Interfaces/IBookService.cs`, `Services/BookService.cs`, `Controllers/BooksController.cs`, `Data/SeedData.cs`, `Program.cs`; lớp nền liên quan (`BaseRepository`, `CodeGenerator`, `Errors/*`, `Domain/Book.cs`).
  - Test BE: `tests/Library.Tests/Books/BookServiceTests.cs`, `tests/Library.Tests/Api/ApiTests.cs`.
  - FE: `features/books/booksApi.ts`, `BookListPage.tsx`, `BookForm.tsx`, `BookListPage.test.tsx`; diff của `App.tsx`, `components/layout/Header.tsx`, `constants/messages.ts`, `constants/routes.ts`, `test-setup.ts`, `styles.css`.

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test` (lần 1, Docker chưa bật) | Failed 57/57 — Testcontainers không kết nối được Docker daemon. Lỗi môi trường, không phải lỗi code |
| `open -a Docker`, chờ `docker info` | Docker sẵn sàng |
| `dotnet test` (cd `library-management-be`) | `Passed! - Failed: 0, Passed: 57, Skipped: 0, Total: 57` |
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage/` | 57/57 pass; `Library.Api` Line **98.89%**, Branch 90%, Method 98.24% (≥ 80%). Báo cáo xuất ra thư mục tạm, không ghi vào repo |
| `npm test` với Node 16 (mặc định của máy) | Lỗi khởi động Vitest: `node:util` không có `styleText` — Node quá cũ |
| `npm test` với Node 22.22.1 (cd `library-management-fe`) | `Test Files 5 passed (5)`, `Tests 11 passed (11)` |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" src/` | Không có kết quả |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `specs/dd/book.md` §6; commit `244f96b` | Commit sửa 5 tệp FE không có trong danh sách tệp DD §6: `components/layout/Header.tsx`, `constants/routes.ts` (`SEARCH_PARAM`), `constants/messages.ts`, `styles.css`, `test-setup.ts`. Các sửa đổi đều phục vụ task (ô tìm trên Header theo DD §5, nhãn nút, CSS bảng/form, sửa môi trường test đã ghi nhật ký), không có tính năng thừa. Nhưng theo Principle 4, tệp ngoài danh sách DD vẫn là sai phạm vi | Bổ sung các tệp này vào DD §6 qua `/change-request` (chỉ sửa tài liệu). Ở các entity sau, Dev liệt kê đủ tệp dùng chung (Header, constants, styles) trong DD trước khi code |
| 2 | Minor | commit `244f96b` (`specs/architecture.md`) | Commit "feat: implement book…" chứa luôn thay đổi BD của change request Docker Compose (§1, §2, §3, §7, §9, §10). Commit `e97c846` mang tên "docs: … (BD change request)" lại chỉ sửa `journal.md`. Kết quả: lịch sử không cho thấy BD Docker được commit riêng trước code, và commit sách lẫn nội dung ngoài phạm vi entity | Không viết lại lịch sử (cấm squash). Ghi một dòng vào `journal.md` giải thích BD Docker nằm trong `244f96b`. Lần sau commit tài liệu change request riêng, trước commit code |
| 3 | Minor | `tests/Library.Tests/Books/BookServiceTests.cs:447` | FR-008 không có test nào mang mã `FR008`. Luật này được phủ bởi `BR04_rejects_delete_book_with_active_loan` (tên đúng theo DD §7), nhưng Principle 5 yêu cầu "mỗi chức năng có test, tên chứa mã". QA khó lập ma trận nếu tra theo `FR008` | Đổi tên thành dạng có cả hai mã (vd. `BR04_FR008_rejects_delete_book_with_active_loan`), sửa DD §7 tương ứng. Nếu giữ nguyên thì ghi rõ trong ma trận UT rằng FR-008 ≡ BR-04 |
| 4 | Minor | `Services/BookService.cs:40-54` | Kiểm tra trùng mã (`CodeExistsAsync`) rồi mới `SaveChangesAsync`. Nếu hai yêu cầu cùng mã đến gần như cùng lúc, yêu cầu sau bị unique index chặn bằng `DbUpdateException` → `500 INTERNAL_ERROR` thay vì `409 BOOK_CODE_DUPLICATE`. product.md §8 nói chỉ có một thủ thư nên khó xảy ra; đây là ghi chú, không bắt sửa | Không bắt buộc. Nếu muốn chắc thì bắt lỗi vi phạm unique khi lưu và đổi thành `BOOK_CODE_DUPLICATE`, ghi vào DD trước |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**: 7 route `api/books` đúng §5.1 (`categories`, `next-code` khai báo riêng, được ưu tiên hơn `{code}`). `POST` trả `201` qua `CreatedAtAction`; `DELETE` trả `200` với `data = null`. `BookDto` có đủ 6 trường. `UpdateBookRequest` không có `Code`. Thông báo trong `ErrorMessages.cs` khớp từng chữ với §5.3; HTTP status trong middleware khớp. Nhãn `VALIDATION_REQUIRED` (chữ thường) và `VALIDATION_MAX_LENGTH` (viết hoa chữ đầu) đúng DD §2; `field` luôn là tên trường JSON.
- [x] **Thứ tự kiểm tra luật khớp DD**:
  - POST: `code` (rỗng → định dạng) → `title` → `author` → `category` → `quantity` → trùng mã (đọc CSDL). Đúng §3.5.
  - PUT: tồn tại → các trường → `quantity < activeLoans`. Đúng §3.6.
  - DELETE: tồn tại → BR-04 → xoá mềm. Đúng §3.7.
  - Test `FR005_reports_first_error_in_field_order` kiểm cả "mã trước tên" và "trường sai trước trùng mã".
  - Regex dùng `[0-9]` thay vì `\d` để chặn chữ số Unicode (có test `B００01`). Cách này chặt hơn nhưng vẫn đúng nghĩa `^B\d{4}$` của BD.
- [ ] **Không sửa ngoài phạm vi**: có 5 tệp FE ngoài danh sách DD §6 và lẫn BD Docker vào commit, xem lỗi #1, #2 (Minor). Phần sửa `ApiTests.cs` (đổi sang `UseSetting`) nằm trong tệp thuộc phạm vi và đã ghi nhật ký. Tôi đã kiểm lại: test dùng chuỗi kết nối của Testcontainers, không đụng DB dev.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**: grep toàn `src/` không có kết quả. `BookService` không dùng "hôm nay".
- [x] **Mỗi BR/FR của entity có test, tên chứa mã**:
  - Có test cho FR-001 (1), FR-002 (4), FR-003 (3), FR-004 (8), FR-005 (5), FR-006 (3), FR-007 (2), BR-04 (1), FR-009 (2). Thêm 7 test API và 2 test FE (FR-001, FR-030).
  - Mọi test có assert thật: mã lỗi, `field`, thông báo, dữ liệu đọc lại từ DB, `IsDeleted`, tên sách trên phiếu cũ.
  - FR-008 chỉ phủ qua tên `BR04_…`, xem lỗi #3.
- [x] **Không có tính năng ngoài phạm vi**: không có khôi phục sách, sửa mã, đăng nhập hay nhập/xuất.
- [x] **Seed**: đúng 10 sách / 4 thể loại như DD §4; chỉ chạy khi bảng `Books` trống.
- [x] **FE**:
  - `booksApi` đủ 6 endpoint. Tag `Books` đúng; `next-code` có `keepUnusedDataFor: 0` và `refetchOnMountOrArgChange`.
  - Form: mã `disabled` khi sửa, không gửi `code` khi PUT. Lỗi có `field` hiện dưới ô nhập, lỗi không có `field` hiện bằng `ErrorBanner`.
  - Bảng có phân trang 10 dòng và về trang 1 khi đổi bộ lọc. Có trạng thái loading/rỗng/lỗi.
  - Xoá qua `ConfirmDialog`, lỗi hiện ngay trong dialog.
  - FE không tự kiểm tra luật nghiệp vụ.

## Kết luận

**APPROVE**. Không có Blocker/Major. Test BE 57/57 và FE 11/11 xanh khi tôi tự chạy; coverage line 98.89% (≥ 80%). Code khớp BD §5 và DD về API, DTO, mã lỗi, thông báo và thứ tự kiểm tra luật.

4 lỗi Minor không chặn việc sang QA. Đề nghị:
- #1, #3: xử lý qua `/change-request` (chỉ sửa tài liệu và tên test), trước khi nghiệm thu entity.
- #2: ghi một dòng vào nhật ký.
- #4: chỉ là ghi chú.

Lưu ý môi trường cho QA và README: `dotnet test` cần Docker đang chạy. `npm test` cần Node ≥ 20 (máy đang mặc định Node 16, Vitest không khởi động được).

---

# Vòng 2 — CR năm xuất bản và bỏ phân trang

**Vòng**: 2 | **Ngày**: 2026-12-09 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng, mở bằng `.claude/settings.reviewer.json`. Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.` (không tạo được tệp) → cấu hình đúng.
- `git status`: chỉ có `docs/Kịch_bản_và_câu_hỏi_video.md` chưa theo dõi (không thuộc code). Đối chiếu commit code `fc5f9ef` với cha của nó. Commit tài liệu `3e005df` (RD/BD/DD) và `d730772` (tasks) có trước commit code, đúng Principle 1. Xem thêm `60759b8` (chỉ sửa `.claude/agents/dev.md`, `AGENTS.md`).
- Căn cứ:
  - `specs/principles.md`
  - `specs/dd/book.md` (Approved 2026-12-09), mục §1.1, §1.2, §1.3, §2, §3.1, §3.5, §3.6, §4, §5, §6, §7
  - `specs/architecture.md` §4 `Book.PublishedYear`, §5.1, §5.2, §5.3, §8, §11 (ngày 2026-12-09)
  - Nhật ký cổng duyệt tài liệu ngày 2026-12-09 (`journal.md`, dòng ghi `3e005df`)
- Tệp đã đọc (diff đầy đủ):
  - BE: `Controllers/BooksController.cs`, `Data/SeedData.cs`, `Domain/Book.cs`, `Domain/BookSort.cs`, `Dtos/BookDtos.cs`, `Errors/ErrorCodes.cs`, `Errors/ErrorMessages.cs`, `Errors/ErrorHandlingMiddleware.cs`, `Repositories/BookRepository.cs`, `Repositories/Interfaces/IBookRepository.cs`, `Services/BookService.cs`, `Services/Interfaces/IBookService.cs`; `Program.cs` (đã đăng ký `TimeProvider.System`, dòng 23); `Errors/BusinessException.cs`
  - Test BE: `Books/BookServiceTests.cs` (FR033_*, FR034_*, phần hỗ trợ), `Api/ApiTests.cs`
  - FE: `api/types.ts`, `constants/messages.ts`, `features/books/BookForm.tsx`, `BookListPage.tsx`, `booksApi.ts`, `BookListPage.test.tsx`, `features/loans/LoanListPage.tsx`, `LoanForm.test.tsx`, `features/members/MemberListPage.tsx`, `styles.css`; đã xoá `components/Pagination.tsx` và `Pagination.test.tsx`

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `docker info` | Docker đang chạy |
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage/` (cd `library-management-be`, .NET 8.0.428) | `Passed! - Failed: 0, Passed: 183, Skipped: 0, Total: 183`; `Library.Api` Line **97.73%**, Branch 89.49%, Method 100% (≥ 80%). Báo cáo coverage xuất ra thư mục tạm, không ghi vào repo |
| `npm test` (Node 22.22.1, cd `library-management-fe`) | `Test Files 7 passed (7)`, `Tests 16 passed (16)` |
| `npx tsc -b --noEmit` | Không lỗi |
| `npx oxlint` | exit 0 |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src/` | Không có kết quả |
| `grep -rln "Pagination\|PAGE_SIZE\|pagination" library-management-fe/src/` | Chỉ có `BookListPage.test.tsx` (test "không có nút trang"). Không còn code phân trang |

Số liệu tôi tự chạy khớp với số Dev ghi trong commit và nhật ký (183/183, 97.73%, 16/16).

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `tests/Library.Tests/Books/BookServiceTests.cs:735` (`AssertYearError`) | Hàm nhận tham số `currentYear` nhưng không dùng tới. Hàm chỉ kiểm mã lỗi và `field`, không kiểm thông báo. DD §7 yêu cầu `FR033_rejects_year_out_of_range` kiểm "thông báo chứa 2026". Hiện không có test tự động nào kiểm `{n}` trong `BOOK_PUBLISHED_YEAR_INVALID` được thay bằng năm hiện tại. Nếu sau này đưa sai đối số (vd. quên `Args`, hoặc lấy năm cứng) thì test vẫn xanh. Code hiện tại đúng: `Args("n", currentYear)` ở `BookService.cs`; nhật ký ghi chạy tay ra "…từ 1900 đến 2026." | Trong `AssertYearError`, kiểm thêm `error.Message` chứa `currentYear.ToString()` (hoặc bằng nguyên văn thông báo §5.3 với năm đó). Thêm một lần kiểm như vậy trong `FR033_upper_bound_follows_today` với năm 2027 (ví dụ 2028 bị từ chối, thông báo chứa "2027"). Chỉ sửa test, không cần đổi tài liệu |
| 2 | Minor | `specs/dd/book.md` §6; commit `fc5f9ef` | Có 2 tệp không nằm trong danh sách "Thay đổi 2026-12-09" của DD §6: `Errors/ErrorHandlingMiddleware.cs` (thêm `StatusByCode` 400) và `features/loans/LoanForm.test.tsx` (fixture `BookDto` thêm `publishedYear`). Cả hai đều bắt buộc phải sửa: thiếu tệp đầu thì API trả 500; thiếu tệp sau thì kiểu TS lỗi. Dev đã ghi cả hai vào nhật ký và đã sửa luật vai Dev (`60759b8`: thêm mã lỗi thì sửa đủ 4 chỗ). Theo Principle 4, tệp ngoài danh sách DD vẫn tính là sai phạm vi | Bổ sung 2 tệp này vào DD §6 qua `/change-request` (chỉ sửa tài liệu). Lần sau, khi đổi kiểu DTO dùng chung, DD liệt kê luôn các fixture test có dùng kiểu đó |
| 3 | Minor (ghi chú) | `Services/BookService.cs` (`ParseSort`) | `sort=" "` (chỉ có khoảng trắng) trả `INVALID_REQUEST`, trong khi `search` và `category` được cắt khoảng trắng và coi rỗng là không lọc. DD §3.1 chỉ nói "`null`/rỗng → theo mã" nên code vẫn đúng chữ của DD. FE không bao giờ gửi giá trị này | Không bắt sửa. Nếu muốn nhất quán thì ghi rõ vào DD trước, rồi mới đổi code |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**
  - `GET /api/books` nhận thêm `sort`: `year_asc`/`year_desc` phân biệt hoa thường, bỏ trống thì sắp theo mã, giá trị lạ trả `400 INVALID_REQUEST` (§5.1).
  - `BookDto.publishedYear` là `int?`, trả JSON `null` khi không có năm. `CreateBookRequest` và `UpdateBookRequest` nhận `JsonElement?` đúng DD §1.1. Test API `Books_post_invalid_year_returns_400_with_field` xác nhận lỗi năm không bị biến thành `INVALID_REQUEST`.
  - `BOOK_PUBLISHED_YEAR_INVALID`: thông báo trong `ErrorMessages.cs` khớp từng chữ §5.3, HTTP 400, `field = publishedYear`. Đã sửa đủ 4 chỗ: `ErrorCodes`, `ErrorMessages`, `StatusByCode`, và số mã trong test FR030 (26).
  - Repository sắp đúng DD §1.2: `(PublishedYear IS NULL)` rồi năm, rồi `Code`. Sắp ngay trong truy vấn, sau khi đã tìm/lọc.
- [x] **Thứ tự kiểm tra luật khớp DD**
  - POST: `code` → `title` → `author` → `category` → `publishedYear` → `quantity` → trùng mã (§3.5).
  - PUT: tồn tại → các trường (có năm) → `quantity < activeLoans` (§3.6).
  - GET: kiểm `sort` trước khi truy vấn (§3.1).
  - Test `FR033_reports_first_error_in_field_order` kiểm cả hai chiều: năm báo trước số lượng, thể loại báo trước năm.
  - Phân tích năm khớp bảng §2:
    - Không có / `null` / chuỗi rỗng / chỉ khoảng trắng → không có năm.
    - Số → `TryGetInt32`. Chuỗi → cắt khoảng trắng, khớp `^[0-9]+$` rồi `int.TryParse`. Dùng `[0-9]` để chặn chữ số Unicode, nhất quán với regex mã sách.
    - Kiểu JSON khác → sai. Sau đó kiểm `1900 ≤ năm ≤ năm hiện tại`.
- [ ] **Không sửa ngoài phạm vi**: có 2 tệp ngoài DD §6, xem lỗi #2 (Minor) ở trên. Các tệp còn lại của `fc5f9ef` đều có trong DD §6, gồm `README.md`, `MemberListPage.tsx`, `LoanListPage.tsx` và các tệp `Pagination` bị xoá. `specs/tasks.md` và `journal.md` là tài liệu tiến độ. `LibraryDbContext.cs` không sửa; DD ghi "nếu cần", và cột `int?` không cần cấu hình thêm.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**
  - `grep` toàn `src/` không có kết quả.
  - Năm hiện tại lấy qua `TimeProvider` được inject: `DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime).Year`, cùng cách `MemberService` làm (DD §1.3).
  - Test dựng `BookService` bằng `FakeClock.At(today)`. `FR033_upper_bound_follows_today` đổi đồng hồ sang 2027 và thấy cận trên thay đổi theo.
- [x] **Mỗi BR/FR của entity có test, tên chứa mã**
  - Đủ 13 test service theo DD §7: FR-033 có 8 test (dùng Theory nên thành nhiều test case), FR-034 có 5 test. Có 2 test API mới. FE có 4 test mới: cột Năm XB, đổi vòng sort, không phân trang, gõ chữ ở ô năm (`badInput` → `"invalid"`, lỗi hiện dưới ô).
  - Assert đều kiểm thật: thứ tự mã sách sau khi sắp, giá trị đọc lại từ DB, mã lỗi và `field`, năm cũ giữ nguyên khi sửa với năm sai.
  - Thiếu duy nhất phần kiểm thông báo có năm hiện tại, xem lỗi #1.
- [x] **Không có tính năng ngoài phạm vi**: không tìm/lọc theo năm (RD §7), không thêm sắp theo cột khác, không còn phân trang.
- [x] **Seed**: năm của B0001..B0010 khớp bảng DD §4. B0004 và B0009 để trống. Sách seed ở phần phiếu mượn để `null` nhờ giá trị mặc định của `NewBook`.
- [x] **FE**
  - Cột "Năm XB" hiện `—` khi `null`.
  - Tiêu đề cột là `<button>`, bấm đổi vòng theo mã → ▲ → ▼ → theo mã. `aria-sort` đặt trên `<th>`. Khi đổi sort vẫn giữ `search` và `category`. `booksApi` bỏ tham số `sort` khi sắp theo mã.
  - Form có ô năm `type="number"`, không đặt `min`/`max`. Khi `badInput` thì gửi `"invalid"`, ô trống gửi `null`, còn lại gửi `Number(value)`, đúng DD §5. Chế độ sửa điền sẵn năm, xoá trắng là xoá năm.
  - FE không tự sinh thông báo lỗi năm.
  - Ba màn hình đã bỏ `Pagination`, xoá luôn CSS `.pagination*` không còn dùng.

## Kết luận

**APPROVE**. Không có Blocker/Major.
- Test tôi tự chạy đều xanh: BE 183/183, coverage line 97.73% (≥ 80%); FE 16/16. Typecheck và lint sạch.
- Code khớp BD §5.1/§5.3 và DD book §1–§5 về API, DTO, mã lỗi, thông báo, thứ tự kiểm tra và cách sắp.
- Tài liệu đã duyệt và commit trước code (`3e005df` → `fc5f9ef`).

Đề nghị trước khi nghiệm thu:
- #1: Dev bổ sung kiểm thông báo có năm hiện tại trong test (chỉ sửa test). Nên làm trước QA để ma trận UT phủ đủ DD §7.
- #2: bổ sung 2 tệp vào DD §6 qua `/change-request` (chỉ sửa tài liệu).
- #3: chỉ là ghi chú.
