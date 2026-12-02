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
