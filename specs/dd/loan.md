# DD — Phiếu mượn (Loan)

**Status**: Approved
**Created**: 2026-12-02 | **Updated**: 2026-12-09 (§5 bỏ phân trang theo OQ-12, architecture §11) | **Based on**: specs/product.md (US3, US4, FR-017..FR-029, FR-031, FR-032, BR-01..BR-03, OQ-01, OQ-02), specs/architecture.md (§3.1, §4 Loan, §5.1, §5.2, §5.3, §6, §7 Seed), specs/dd/book.md, specs/dd/member.md (mẫu đã duyệt)
**Tasks**: T088–T103 (Phase 5, US3), T105–T110 (Phase 6, US4) — specs/tasks.md

> DD chỉ chốt những gì BD để ngỏ: luồng từng API, cách validate từng trường, **thứ tự kiểm tra luật**, tệp và test sẽ tạo. Luật của trường lấy từ architecture §4 (`Loan.*`), mã lỗi và thông báo lấy từ §5.3; không đặt thêm mã lỗi mới. Cách làm giống DD Sách / Thành viên ở mọi chỗ không ghi khác. DD viết một lần cho cả US3 (Phase 5) và US4 (Phase 6); phần chỉ làm ở Phase 6 được đánh dấu **[US4]**.

## 1. Kiểu dữ liệu

### 1.1 Domain (`API/Domain/Loan.cs`, T090)

Thêm vào lớp `Loan` đã có (không thêm trường lưu CSDL):

| Thành phần | Nội dung |
|------------|----------|
| `public const int LoanPeriodDays = 14;` | BR-02 / FR-019. Service tính `DueDate = LoanDate.AddDays(LoanPeriodDays)` |
| `public LoanStatus StatusOn(DateOnly today)` | FR-027: `ReturnDate != null` → `Returned`; `today > DueDate` → `Overdue`; còn lại → `Borrowing`. `today` truyền vào, **không** đọc đồng hồ trong `Domain/` (§7, FR-032) |

`LoanStatus` (`Borrowing`, `Overdue`, `Returned`) giữ nguyên.

### 1.2 DTO (`API/Dtos/LoanDtos.cs`, T088)

| Kiểu | Trường | Ghi chú |
|------|--------|---------|
| `LoanDto : BaseDto` | `Code`, `MemberCode`, `MemberName`, `BookCode`, `BookTitle`, `DateOnly LoanDate`, `DateOnly DueDate`, `DateOnly? ReturnDate`, `LoanStatus Status` | `Status` gắn `[JsonConverter(typeof(JsonStringEnumConverter))]` để ra JSON dạng chuỗi `Borrowing` \| `Overdue` \| `Returned` (§5.1). `ReturnDate` chưa trả → `null`. Tên thành viên/sách lấy từ bản ghi kể cả đã xoá mềm (FR-009, FR-016) |
| `CreateLoanRequest` | `string? MemberCode`, `string? BookCode`, `DateOnly? LoanDate` | Mã nullable để service trả `VALIDATION_REQUIRED`. `LoanDate` bỏ trống/`null` = hôm nay (FR-017). Ngày sai dạng `yyyy-MM-dd` (vd. `"02/12/2026"`) → model binding → `400 INVALID_REQUEST` (giống `quantity` sai kiểu ở DD Sách) |
| `ReturnLoanRequest` | `DateOnly? ReturnDate` | Bỏ trống/`null` = hôm nay (FR-024). Ngày sai dạng → `400 INVALID_REQUEST` |

Không có DTO sửa/xoá phiếu (product.md §8).

### 1.3 Repository (`ILoanRepository : IBaseRepository<Loan>`, T089 / T105)

| Hàm | Trả về | Truy vấn |
|-----|--------|----------|
| `ListAsync()` (Phase 5) → `ListAsync(LoanStatus? status, DateOnly today)` **[US4]** | `IReadOnlyList<Loan>` (kèm `Member`, `Book`) | Mọi phiếu, `Include(Member)`, `Include(Book)` — **không** lọc `IsDeleted` của thành viên/sách (phiếu cũ vẫn hiện đủ tên). Sắp **mới nhất trước**: `LoanDate` giảm dần, rồi `Code` giảm dần. **[US4]** lọc trong SQL theo FR-027: `Returned` → `ReturnDate != null`; `Overdue` → `ReturnDate == null && DueDate < today`; `Borrowing` → `ReturnDate == null && DueDate >= today`; `status = null` → không lọc |
| `CountActiveByMemberAsync(int memberId)` | `int` | `COUNT(Loan)` với `MemberId = memberId` và `ReturnDate is null` (BR-01) |
| `HasOverdueAsync(int memberId, DateOnly today)` | `bool` | Có `Loan` với `MemberId = memberId`, `ReturnDate is null` và `DueDate < today` (BR-03). Phiếu đã trả (kể cả trả trễ) không tính |

Kế thừa từ `BaseRepository<Loan>`: `GetByCodeAsync`, `CodeExistsAsync`, `GetMaxCodeAsync`, `AddAsync`, `Update`, `SaveChangesAsync`.

**Nạp `Member`/`Book` khi đọc một phiếu**: `ReturnAsync` cần tên thành viên và tên sách để trả `LoanDto`, nhưng `BaseRepository.GetByCodeAsync` không `Include`. Không thêm hàm vào `ILoanRepository` (BD §3.1 đã chốt danh sách hàm). Thay vào đó, trong `BaseRepository` đổi thuộc tính `Active` thành `protected virtual`; `LoanRepository` ghi đè `Active => Set.Include(l => l.Member).Include(l => l.Book)` (Loan không xoá mềm nên không có điều kiện lọc). `GetByCodeAsync` và `ListAsync` của Loan đều đi qua `Active`. Sách và Thành viên không ghi đè nên hành vi không đổi (test Sách, Thành viên giữ nguyên và phải vẫn xanh).

### 1.4 Service (`ILoanService`, không kế thừa `IBaseService` — BD §3.1)

| Hàm | Phase |
|-----|-------|
| `ListAsync()` → `ListAsync(string? status)` **[US4]** | T092 / T105 |
| `CreateAsync(CreateLoanRequest request)` → `LoanDto` | T091 |
| `ReturnAsync(string code, ReturnLoanRequest? request)` → `LoanDto` | T092 |

`LoanService` phụ thuộc `ILoanRepository`, `IMemberRepository`, `IBookRepository`, `CodeGenerator`, `TimeProvider`. Mọi hàm lấy "hôm nay" một lần đầu hàm:

```csharp
var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
```

Không gọi `DateTime.Now`/`DateTime.Today` (architecture §7). Hằng `MaxActiveLoans = 3` (BR-01) đặt trong `LoanService`.

`ToDto(loan, today)` ánh xạ `Loan` → `LoanDto` với `MemberCode/MemberName = loan.Member.Code/FullName`, `BookCode/BookTitle = loan.Book.Code/Title`, `Status = loan.StatusOn(today)`.

## 2. Validate từng trường

| Trường | `field` (JSON) | Nhãn trong thông báo | Kiểm tra | Mã lỗi |
|--------|----------------|----------------------|----------|--------|
| MemberCode | `memberCode` | thành viên | cắt khoảng trắng; `null`/rỗng | `VALIDATION_REQUIRED` ("Vui lòng nhập thành viên.") |
| BookCode | `bookCode` | sách | cắt khoảng trắng; `null`/rỗng | `VALIDATION_REQUIRED` ("Vui lòng nhập sách.") |
| LoanDate | `loanDate` | — | `null` → `today`; `> today` | `LOAN_DATE_IN_FUTURE` |
| ReturnDate | `returnDate` | — | `null` → `today`; `< LoanDate`; `> today` | `RETURN_DATE_BEFORE_LOAN_DATE`, `RETURN_DATE_IN_FUTURE` |

- Mã thành viên/sách **không** kiểm tra định dạng (`^M\d{4}$`, `^B\d{4}$`): mã sai dạng chắc chắn không tồn tại nên trả `MEMBER_NOT_FOUND` / `BOOK_NOT_FOUND` (BD §5.1 không liệt kê `*_CODE_INVALID` cho `POST /api/loans`). So khớp mã phân biệt hoa thường như DD Sách (`m0001` → không tìm thấy).
- Ngày mượn trong quá khứ luôn hợp lệ, kể cả khi hạn trả đã qua (phiếu là Quá hạn ngay khi tạo — OQ-02 giả định "được phép"). Không so ngày mượn với ngày đăng ký của thành viên (OQ-01 giả định "không kiểm tra").
- `ApiError.field` là tên trường JSON (`memberCode`, `bookCode`, `loanDate`, `returnDate`).

## 3. Luồng từng API và thứ tự kiểm tra luật

Một yêu cầu vi phạm nhiều luật chỉ trả **lỗi đầu tiên** (BD §5.1). Controller (`LoansController`, route `api/loans`) chỉ gọi service và bọc kết quả bằng `ApiResponse<T>.Ok(...)`.

### 3.1 `GET /api/loans` (FR-026; **[US4]** FR-027, FR-028)

1. Phase 5: `LoanService.ListAsync()` → `ILoanRepository.ListAsync()`; controller không đọc query `status`.
2. **[US4]** `ListAsync(string? status)`: `status` `null`/rỗng → không lọc. Khác rỗng: phải đúng một trong `Borrowing`, `Overdue`, `Returned` (**phân biệt hoa thường**, không nhận số như `"1"`) → sai thì `400 INVALID_REQUEST`. Hợp lệ → `ILoanRepository.ListAsync(parsed, today)`.
3. Ánh xạ `ToDto(loan, today)` → `200 ApiResponse<LoanDto[]>`, mới nhất trước. Không có phiếu → mảng rỗng.

Mỗi phiếu thuộc đúng một trạng thái vì ba điều kiện lọc ở §1.3 loại trừ nhau và phủ hết (US4-4).

### 3.2 `POST /api/loans` (FR-017..FR-023, BR-01..BR-03)

**Thứ tự kiểm tra luật khi lập phiếu** (chốt theo edge case của product.md §3):

| Bước | Kiểm tra | Lỗi | `field` |
|------|----------|-----|---------|
| 1 | `memberCode` rỗng (§2) | `400 VALIDATION_REQUIRED` | `memberCode` |
| 2 | `bookCode` rỗng (§2) | `400 VALIDATION_REQUIRED` | `bookCode` |
| 3 | `IMemberRepository.GetByCodeAsync(memberCode)` — bỏ qua đã xoá | `404 MEMBER_NOT_FOUND` | `memberCode` |
| 4 | `IBookRepository.GetByCodeAsync(bookCode)` — bỏ qua đã xoá | `404 BOOK_NOT_FOUND` | `bookCode` |
| 5 | `loanDate = request.LoanDate ?? today`; `loanDate > today` (FR-018) | `400 LOAN_DATE_IN_FUTURE` | `loanDate` |
| 6 | `ILoanRepository.HasOverdueAsync(member.Id, today)` (BR-03, FR-021) | `409 LOAN_MEMBER_HAS_OVERDUE` | `null` |
| 7 | `ILoanRepository.CountActiveByMemberAsync(member.Id) >= 3` (BR-01, FR-020) | `409 LOAN_LIMIT_REACHED` | `null` |
| 8 | `book.Quantity − IBookRepository.CountActiveLoansAsync(book.Id) <= 0` (FR-022) | `409 LOAN_BOOK_UNAVAILABLE` (`{title}` = tên sách) | `bookCode` |
| 9 | `code = CodeGenerator.NextAsync(loanRepository, 'L', "phiếu mượn")` (vượt `L9999` → `409 CODE_EXHAUSTED`) | — | — |
| 10 | Tạo `Loan { Code, MemberId, BookId, LoanDate = loanDate, DueDate = loanDate + 14 (BR-02, FR-019), ReturnDate = null }` → `AddAsync` → `SaveChangesAsync` | — | — |
| 11 | `201 ApiResponse<LoanDto>` (`Member`, `Book` đã có vì vừa nạp ở bước 3–4) | — | — |

Lý do thứ tự:
- **Đầu vào → tồn tại → ngày → luật cần đọc phiếu**, theo thứ tự ô trên form (thành viên, sách, ngày mượn), giống nguyên tắc DD Sách / Thành viên.
- **BR-03 trước BR-01**: thành viên vừa có phiếu quá hạn vừa đủ 3 phiếu thì báo quá hạn, vì đó là việc thủ thư cần xử lý trước (trả sách quá hạn); trả xong cuốn quá hạn thì cũng hết vướng BR-01.
- **Luật của thành viên trước luật của sách (FR-022)**: thành viên không được mượn thì không cần biết sách còn hay hết.
- BR-03 dùng `today`, không dùng `loanDate`: "đang có phiếu quá hạn" là trạng thái ở hiện tại.

FR-023: không có luật nào chặn mượn thêm cuốn của cùng sách — chỉ BR-01, BR-03, FR-022 áp dụng.

Ghi chú (giống Review Sách #4): hai yêu cầu lập phiếu đến cùng lúc có thể cùng vượt BR-01/FR-022 hoặc vấp index unique của `Code` (→ `500`). Chấp nhận vì chỉ có một thủ thư (product.md §8).

### 3.3 `POST /api/loans/{code}/return` (FR-024, FR-025)

Controller nhận body bằng `[FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ReturnLoanRequest? request` để gọi **không có body** cũng được (= trả hôm nay).

| Bước | Kiểm tra | Lỗi | `field` |
|------|----------|-----|---------|
| 1 | `ILoanRepository.GetByCodeAsync(code)` | `404 LOAN_NOT_FOUND` | `null` |
| 2 | `loan.ReturnDate != null` (FR-025) | `409 LOAN_ALREADY_RETURNED` | `null` |
| 3 | `returnDate = request?.ReturnDate ?? today`; `returnDate < loan.LoanDate` | `400 RETURN_DATE_BEFORE_LOAN_DATE` | `returnDate` |
| 4 | `returnDate > today` | `400 RETURN_DATE_IN_FUTURE` | `returnDate` |
| 5 | `loan.ReturnDate = returnDate` → `Update` → `SaveChangesAsync` | — | — |
| 6 | `200 ApiResponse<LoanDto>` với `Status = Returned` | — | — |

Phiếu đã trả thì báo `LOAN_ALREADY_RETURNED` trước khi xét ngày trả: phiếu không còn nhận thao tác trả nữa, ngày gửi lên không còn ý nghĩa. Bước 3 và 4 không thể cùng sai (`LoanDate ≤ today` luôn đúng nhờ FR-018). Trả đúng hạn, trễ hạn hay đúng ngày mượn đều thành Đã trả, không có phạt (product.md §3 Edge cases).

Sau khi trả, số còn lại của sách và số sách chưa trả của thành viên tự đúng vì cả hai được **tính** từ `ReturnDate is null` (architecture §4), không có cột lưu cần cập nhật (SC-002).

## 4. Đăng ký và seed

- `Program.cs` (T093): `AddScoped<ILoanRepository, LoanRepository>()`, `AddScoped<ILoanService, LoanService>()`.
- `Data/SeedData.cs` (T098): thêm `SeedLoans(context, today)` gọi sau `SeedMembers`, **kiểm tra riêng**: chỉ chạy khi bảng `Loans` chưa có dòng nào — DB dev đã có sách và thành viên từ Phase 3–4 vẫn nhận được phiếu mà không cần `docker compose down -v`. Nếu thiếu (không có hoặc đã xoá) bất kỳ sách `B0001`–`B0009` hay thành viên `M0001`–`M0004` nào dùng dưới đây thì **bỏ qua** cả phần seed phiếu (không seed nửa vời).
- Sách và thành viên đã xoá mềm tạo ngay trong `SeedLoans` (vì bảng `Books`/`Members` đã có dữ liệu thì `SeedBooks`/`SeedMembers` không chạy), mã lấy bằng `CodeGenerator.Next(prefix, maxCode, kind)` trên mã lớn nhất hiện có — DB mới sẽ là `B0011` và `M0007`:
  - Sách: "Truyện Kiều" — Nguyễn Du — "Văn học Việt Nam" — số lượng 2 — `IsDeleted = true`.
  - Thành viên: "Đỗ Quang Huy" — `huy.do@example.com` — đăng ký `today − 150` — `IsDeleted = true`.
- Phiếu (ngày tính lùi từ `today` = T; hạn trả = ngày mượn + 14; mã sinh theo thứ tự ngày mượn tăng dần, DB mới là `L0001`–`L0010`):

| Mã | Thành viên | Sách | Ngày mượn | Hạn trả | Ngày trả | Trạng thái lúc seed | Để demo |
|----|-----------|------|-----------|---------|----------|---------------------|---------|
| L0001 | Đỗ Quang Huy (đã xoá) | B0006 | T−60 | T−46 | T−50 | Returned | FR-016 |
| L0002 | M0004 | Truyện Kiều (đã xoá) | T−55 | T−41 | T−45 | Returned | FR-009 |
| L0003 | M0003 | B0002 | T−40 | T−26 | T−30 | Returned | — |
| L0004 | M0004 | B0004 | T−35 | T−21 | T−18 | Returned (trả trễ) | FR-027 trả trễ vẫn là Đã trả; không chặn BR-03 |
| L0005 | M0003 | B0007 | T−25 | T−11 | T−11 | Returned (đúng hạn) | — |
| L0006 | M0002 | B0003 | T−20 | T−6 | — | **Overdue** | FR-031, BR-03 (M0002) |
| L0007 | M0001 | B0001 | T−10 | T+4 | — | Borrowing | BR-01 (M0001) |
| L0008 | M0001 | B0005 | T−5 | T+9 | — | Borrowing | BR-01 (M0001) |
| L0009 | M0003 | B0008 | T−3 | T+11 | — | Borrowing | — |
| L0010 | M0001 | B0009 | T−2 | T+12 | — | Borrowing | BR-01; B0009 (số lượng 1) còn **0** → FR-022 |

  Kết quả lúc seed: M0001 có 3 phiếu chưa trả và **không** quá hạn (nên lập phiếu thứ 4 ra đúng `LOAN_LIMIT_REACHED`, không bị BR-03 che); M0002 có 1 phiếu quá hạn; M0005, M0006 chưa có phiếu (dùng cho Checkpoint "thành viên chưa có phiếu"). Số còn lại: B0001 4, B0003 1, B0005 3, B0008 1, B0009 0.

  Dữ liệu tính theo ngày seed: sau vài ngày trạng thái sẽ trôi (vd. sau 4 ngày L0007 thành Quá hạn). Muốn làm mới thì `docker compose down -v` (ghi vào README ở T115).

## 5. Frontend (`FE/features/loans/`)

| Tệp | Nội dung |
|-----|----------|
| `loansApi.ts` (T099) | `baseApi.injectEndpoints`: `getLoans()` (GET `/loans`, `providesTags: ['Loans']`); **[US4]** `getLoans({ status })` thêm tham số `status` (bỏ khi "Tất cả"). `createLoan({ memberCode, bookCode, loanDate? })` (POST), `returnLoan({ code, returnDate? })` (POST `/loans/{code}/return`) — cả hai `invalidatesTags: ['Loans', 'Books', 'Members']` để số còn lại và số sách chưa trả làm mới (§6 BD). Xuất thêm `todayIso()`: ngày hiện tại theo giờ máy, dạng `yyyy-MM-dd`, chỉ để **điền sẵn** ô ngày |
| `LoanListPage.tsx` (T100) | Tiêu đề "Phiếu mượn" (Header, không có ô tìm). Thanh công cụ: nút "+ Lập phiếu". Bảng: Mã phiếu, Thành viên (họ tên, mã chữ phụ), Sách (tên, mã chữ phụ), Ngày mượn, Hạn trả, Ngày trả (`—` khi chưa trả), cột nút: viền "Trả sách" chỉ trên phiếu chưa trả (`returnDate === null`). Hiện toàn bộ kết quả, **không phân trang** (updated 2026-12-09, OQ-12). Loading: `MESSAGES.loading`; rỗng: `EmptyState` `MESSAGES.emptyLoans`; lỗi tải: `ErrorBanner`. Phase 5 **chưa** có cột trạng thái — phiếu đã trả nhận ra bằng ô Ngày trả có giá trị và không còn nút "Trả sách". **[US4]** (T109) thêm hàng `Tabs` Tất cả / Đang mượn / Quá hạn / Đã trả, cột Trạng thái (`StatusBadge`), dòng `Overdue` thêm lớp `table__row--overdue` (nền đỏ nhạt, FR-029) |
| `LoanForm.tsx` (T101) | `Modal` "Lập phiếu", form 2 cột: **Thành viên** — `<select>` từ `useGetMembersQuery({})` (chỉ thành viên chưa xoá), mục "M0001 — Nguyễn Văn An", mục đầu trống "— Chọn thành viên —"; **Sách** — `<select>` từ `useGetBooksQuery({})` (chỉ sách chưa xoá), mục "B0001 — Dế Mèn phiêu lưu ký (còn 4)", sách còn 0 vẫn hiện (FE không tự kiểm tra luật, BD §1; backend trả `LOAN_BOOK_UNAVAILABLE`); **Ngày mượn** — `<input type="date">` điền sẵn `todayIso()`. Gửi: nếu thủ thư **không đổi** ô ngày thì **không gửi** `loanDate` để backend dùng "hôm nay" của nó (một nguồn duy nhất, FR-032); đổi rồi thì gửi giá trị đã chọn. Lỗi có `field` (`memberCode`, `bookCode`, `loanDate`) → dưới ô đó qua `FormField`; lỗi không có `field` (`LOAN_LIMIT_REACHED`, `LOAN_MEMBER_HAS_OVERDUE`) → `ErrorBanner` đầu dialog. Thành công → đóng dialog |
| `ReturnDialog.tsx` (T102) | `Modal` "Trả sách": dòng thông tin phiếu (mã, thành viên, sách, ngày mượn, hạn trả); **Ngày trả** — `<input type="date">` điền sẵn `todayIso()`, không đổi thì không gửi `returnDate` (như trên). Lỗi `field = returnDate` → dưới ô; lỗi khác (`LOAN_ALREADY_RETURNED`, `LOAN_NOT_FOUND`) → `ErrorBanner` đầu dialog. Thành công → đóng dialog |

Tệp dùng chung (chỉ thêm, không đổi hành vi đã có):
- `FE/App.tsx`: gắn `LoanListPage` vào route `/loans` (thay `element={null}`).
- `FE/constants/messages.ts`: thêm `addLoan: '+ Lập phiếu'`, `returnLoan: 'Trả sách'`.
- **[US4]** `FE/components/Tabs.tsx`, `FE/components/StatusBadge.tsx`, `FE/constants/loanStatus.ts` (nhãn "Đang mượn" / "Quá hạn" / "Đã trả" và lớp CSS từng trạng thái, BD §5.2), `FE/styles.css` (lớp tab, badge, dòng quá hạn dùng biến §5.2) — T108.

Form đặt `noValidate`; FE không tự kiểm tra luật nghiệp vụ (BD §1).

## 6. Tệp sẽ tạo / sửa

| Task | Tệp |
|------|-----|
| T088 | `API/Dtos/LoanDtos.cs` |
| T089 | `API/Repositories/Interfaces/ILoanRepository.cs`, `API/Repositories/LoanRepository.cs`; dùng chung: `API/Repositories/BaseRepository.cs` (`Active` thành `protected virtual`) — §1.3 |
| T090 | `API/Domain/Loan.cs` |
| T091–T092 | `API/Services/Interfaces/ILoanService.cs`, `API/Services/LoanService.cs` |
| T093 | `API/Controllers/LoansController.cs`, `API/Program.cs` (DI) |
| T094–T096 | `TEST/Loans/LoanServiceTests.cs` |
| T097 | `TEST/Api/ApiTests.cs` |
| T098 | `API/Data/SeedData.cs` |
| T099–T102 | `FE/features/loans/loansApi.ts`, `LoanListPage.tsx`, `LoanForm.tsx`, `ReturnDialog.tsx`; dùng chung: `FE/App.tsx`, `FE/constants/messages.ts` — §5 |
| T103 | `FE/features/loans/LoanForm.test.tsx` |
| T105 **[US4]** | `API/Repositories/Interfaces/ILoanRepository.cs`, `API/Repositories/LoanRepository.cs`, `API/Services/Interfaces/ILoanService.cs`, `API/Services/LoanService.cs`, `API/Controllers/LoansController.cs` |
| T106 **[US4]** | `TEST/Loans/LoanStatusTests.cs` |
| T107 **[US4]** | `TEST/Loans/LoanServiceTests.cs` |
| T108 **[US4]** | `FE/components/Tabs.tsx`, `FE/components/StatusBadge.tsx`, `FE/constants/loanStatus.ts`, `FE/styles.css` |
| T109 **[US4]** | `FE/features/loans/LoanListPage.tsx`, `FE/features/loans/loansApi.ts` |
| T110 **[US4]** | `FE/features/loans/LoanListPage.test.tsx` |

## 7. Test sẽ có

> (updated 2026-12-02) Theo Review loan Vòng 2–3 (Minor): test của BR-01/02/03 mang thêm mã FR tương ứng theo quy ước `BR04_FR008_…` — `BR02_FR019_…` (FR-019), `BR01_FR020_…` (FR-020), `BR03_FR021_…` (FR-021). Chỉ đổi tên, không đổi nội dung kiểm tra.

Test service dựng `LoanService` với `LoanRepository`, `MemberRepository`, `BookRepository` thật trên `TestDb`, `CodeGenerator` thật và `FakeClock.At(today)` (mặc định `today = 2026-12-01`). Sách/thành viên chuẩn bị bằng `LibraryDbContext`; phiếu "có sẵn" (quá hạn, đã trả) chèn thẳng bằng context để đặt được ngày tuỳ ý.

**`TEST/Loans/LoanServiceTests.cs`** — lập phiếu (T094)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR017_creates_loan_and_updates_counts` | Lập phiếu ngày 2026-12-01 → DTO đủ trường, `Status = Borrowing`, mã `L0001`; `available` của sách giảm 1, `activeLoanCount` của thành viên tăng 1 (đọc lại qua `BookService`/`MemberService` hoặc repository) | US3-1 |
| `BR02_FR019_due_date_is_loan_date_plus_14` | Ngày mượn 2026-12-01 → hạn trả 2026-12-15; ngày mượn lùi 2026-11-20 → 2026-12-04 | US3-1 |
| `FR017_default_loan_date_is_today` | `LoanDate = null` → `LoanDate = today` | US3-2 |
| `FR017_generates_next_loan_code` | Đã có `L0007` → phiếu mới `L0008` | — |
| `FR017_rejects_missing_member_or_book` | `memberCode`/`bookCode` `null`, rỗng, chỉ khoảng trắng → `VALIDATION_REQUIRED` đúng `field` | — |
| `FR017_rejects_unknown_or_deleted_member` | Mã không có / thành viên đã xoá → `MEMBER_NOT_FOUND`, `field = memberCode` | — |
| `FR017_rejects_unknown_or_deleted_book` | Mã không có / sách đã xoá → `BOOK_NOT_FOUND`, `field = bookCode` | — |
| `FR018_rejects_future_loan_date` | `today + 1` → `LOAN_DATE_IN_FUTURE`, `field = loanDate`; không tạo phiếu | US3-3 |
| `FR018_allows_past_loan_date_even_if_already_overdue` | Ngày mượn `today − 30` → tạo được, `Status = Overdue` (OQ-02) | — |
| `BR01_FR020_rejects_fourth_loan` | Thành viên có 3 phiếu chưa trả (không quá hạn) → `LOAN_LIMIT_REACHED`; không tạo phiếu | US3-4 |
| `BR01_FR020_returned_loans_do_not_count` | 3 phiếu, 1 đã trả → lập được phiếu mới | — |
| `BR03_FR021_rejects_when_member_has_overdue` | Thành viên có 1 phiếu chưa trả hạn `today − 1` → `LOAN_MEMBER_HAS_OVERDUE` | US3-5 |
| `BR03_FR021_due_today_or_returned_late_does_not_block` | Phiếu chưa trả hạn đúng `today`, và phiếu đã trả trễ → vẫn lập được | — |
| `FR022_rejects_when_no_copy_left` | Sách số lượng 1 đang có 1 phiếu chưa trả → `LOAN_BOOK_UNAVAILABLE`, thông báo có tên sách, `field = bookCode` | US3-6 |
| `FR023_allows_second_copy_of_same_book` | Thành viên đang mượn 1 cuốn sách X (số lượng 2) → lập thêm phiếu sách X được; `available` = 0 | US3-7 |

Thứ tự kiểm tra (T095) — mỗi test dựng dữ liệu vi phạm **đồng thời** hai luật kề nhau trong §3.2 và chỉ chờ lỗi của luật đứng trước:

| Test | Vi phạm cùng lúc | Lỗi mong đợi |
|------|------------------|--------------|
| `FR017_required_member_checked_before_book` | thiếu `memberCode` + thiếu `bookCode` | `VALIDATION_REQUIRED` `field = memberCode` |
| `FR017_required_fields_checked_before_existence` | thiếu `bookCode` + thành viên không tồn tại | `VALIDATION_REQUIRED` `field = bookCode` |
| `FR017_member_not_found_checked_before_book_not_found` | thành viên không tồn tại + sách không tồn tại | `MEMBER_NOT_FOUND` |
| `FR017_book_not_found_checked_before_FR018` | sách không tồn tại + ngày mượn tương lai | `BOOK_NOT_FOUND` |
| `FR018_checked_before_BR03` | ngày mượn tương lai + thành viên có phiếu quá hạn | `LOAN_DATE_IN_FUTURE` |
| `BR03_FR021_checked_before_BR01` | thành viên có 3 phiếu chưa trả, 1 trong số đó quá hạn | `LOAN_MEMBER_HAS_OVERDUE` |
| `BR01_FR020_checked_before_FR022` | thành viên đủ 3 phiếu + sách còn 0 | `LOAN_LIMIT_REACHED` |

Trả sách (T096)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR024_return_defaults_to_today_and_restores_counts` | Không gửi `ReturnDate` → `ReturnDate = today`, `Status = Returned`; `available` tăng 1, `activeLoanCount` giảm 1 | US3-8 |
| `FR024_accepts_return_on_loan_date_or_after_due_date` | Trả đúng ngày mượn → được; phiếu quá hạn trả hôm nay → `Returned` | Edge cases |
| `FR024_rejects_return_date_before_loan_date` | `LoanDate − 1` → `RETURN_DATE_BEFORE_LOAN_DATE`, `field = returnDate`; phiếu vẫn chưa trả | US3-9 |
| `FR024_rejects_return_date_in_future` | `today + 1` → `RETURN_DATE_IN_FUTURE`, `field = returnDate` | US3-9 |
| `FR024_return_unknown_loan_not_found` | Mã không có → `LOAN_NOT_FOUND` | — |
| `FR025_rejects_return_twice` | Trả lần hai (kèm ngày trả sai) → `LOAN_ALREADY_RETURNED` (bước 2 đứng trước ngày trả) | US3-10 |

Danh sách (T092, Phase 5)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR026_lists_all_loans_newest_first_with_names` | Đủ trường; sắp `LoanDate` giảm dần; phiếu của sách và thành viên đã xoá vẫn có `bookTitle`, `memberName` (FR-009, FR-016) | US4-1 |

**[US4]** `TEST/Loans/LoanStatusTests.cs` (T106, test thuần `Loan.StatusOn`, không cần CSDL)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR027_overdue_when_today_after_due_date` | Hạn 2026-12-15, hôm nay 2026-12-16 → `Overdue` | US4-2 |
| `FR027_borrowing_on_due_date` | Hạn 2026-12-15, hôm nay 2026-12-15 (và trước đó) → `Borrowing` | US4-3 |
| `FR027_returned_late_is_returned` | Có `ReturnDate` sau hạn → `Returned` | — |

**[US4]** thêm vào `LoanServiceTests.cs` (T107)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR028_filters_by_status` | Dữ liệu đủ 3 trạng thái: lọc từng `status` chỉ ra đúng phiếu đó; tổng 3 lần lọc = danh sách không lọc (mỗi phiếu đúng một trạng thái) | US4-4 |
| `FR028_rejects_unknown_status` | `status = "Late"`, `"borrowing"`, `"1"` → `INVALID_REQUEST` | — |
| `FR031_seed_has_overdue_loan` | Chạy `SeedData.Seed` trên `TestDb` trống với `FakeClock` → có ≥ 1 phiếu `Overdue`, có đủ 3 trạng thái, M0001 có 3 phiếu chưa trả, B0009 còn 0, có phiếu đã trả của sách và thành viên đã xoá | US4-5 |

**`TEST/Api/ApiTests.cs`** (T097; tự tạo sách `B095x` và thành viên `M095x` qua API để không phụ thuộc seed)

| Test | Kiểm tra |
|------|----------|
| `Loans_post_returns_201_with_due_date_and_string_status` | `201`, `data.dueDate = loanDate + 14`, `data.status = "Borrowing"` (chuỗi), `data.returnDate = null` |
| `Loans_post_unknown_member_returns_404_with_field` | `404`, `error.code = MEMBER_NOT_FOUND`, `error.field = memberCode` |
| `Loans_post_future_date_returns_400_with_field` | `400`, `error.code = LOAN_DATE_IN_FUTURE`, `error.field = loanDate` |
| `Loans_post_fourth_loan_returns_409_limit_reached` | `409`, `error.code = LOAN_LIMIT_REACHED`, `error.field = null` |
| `Loans_post_invalid_date_returns_400_invalid_request` | `loanDate = "02/12/2026"` → `400 INVALID_REQUEST` |
| `Loans_return_without_body_returns_200_then_409` | `POST /return` không body → `200`, `status = "Returned"`; lần hai → `409 LOAN_ALREADY_RETURNED` |
| `Loans_return_unknown_returns_404` | `404 LOAN_NOT_FOUND` |
| `Loans_get_returns_200_list` | `GET /api/loans` → mảng có phiếu vừa tạo |

**`FE/features/loans/LoanForm.test.tsx`** (T103, mock `fetch`)

| Test | Kiểm tra |
|------|----------|
| hiện lỗi giới hạn mượn trong dialog | Chọn thành viên + sách, `POST /api/loans` trả `409` với `error = { code: LOAN_LIMIT_REACHED, field: null, … }` → `ErrorBanner` hiện `[LOAN_LIMIT_REACHED] Thành viên đã mượn đủ 3 cuốn…`, dialog không đóng |

**[US4]** `FE/features/loans/LoanListPage.test.tsx` (T110): dòng `Overdue` có lớp `table__row--overdue`; bấm tab "Quá hạn" gọi `GET /api/loans?status=Overdue`.

## 8. Ngoài phạm vi của DD này

- Sửa, xoá phiếu; gia hạn; tiền phạt; đặt trước sách (product.md §7).
- Tìm kiếm trong danh sách phiếu (BD §5.2: ô tìm ẩn trên `/loans`).
- Kiểm tra ngày mượn so với ngày đăng ký (OQ-01), chặn lập phiếu lùi ngày đã quá hạn (OQ-02): chạy theo giả định tạm; nếu người ra đề trả lời khác thì đi qua `/change-request`.
- Review, QA, nghiệm thu entity Phiếu mượn: cuối Phase 6 (T112–T114).
