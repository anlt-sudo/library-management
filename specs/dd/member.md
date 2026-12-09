# DD — Thành viên (Member)

**Status**: Approved
**Created**: 2026-12-02 | **Updated**: 2026-12-09 (§5 bỏ phân trang theo OQ-12, architecture §11) | **Based on**: specs/product.md (US2, FR-010..FR-016, BR-04, OQ-03, OQ-04, OQ-05), specs/architecture.md (§3.1, §4 Member, §5.1, §5.2, §5.3, §7 Seed), specs/dd/book.md (mẫu đã duyệt)
**Tasks**: T070–T081 (specs/tasks.md, Phase 4)

> DD chỉ chốt những gì BD để ngỏ: luồng từng API, cách validate từng trường, **thứ tự kiểm tra luật**, tệp và test sẽ tạo. Luật của trường lấy từ architecture §4 (`Member.*`), mã lỗi và thông báo lấy từ §5.3; không đặt thêm mã lỗi mới. Cách làm giống DD Sách ở mọi chỗ không ghi khác.

## 1. Kiểu dữ liệu

### 1.1 DTO (`API/Dtos/MemberDtos.cs`)

| Kiểu | Trường | Ghi chú |
|------|--------|---------|
| `MemberDto : BaseDto` | `Code`, `FullName`, `Email`, `DateOnly RegisteredDate`, `int ActiveLoanCount` | `ActiveLoanCount` = số phiếu chưa trả của thành viên (§4). `DateOnly` ra JSON dạng `yyyy-MM-dd` (mặc định của .NET 8) |
| `CreateMemberRequest` | `string? Code`, `string? FullName`, `string? Email` | Mọi trường nullable để service tự trả `VALIDATION_REQUIRED`. **Không có `RegisteredDate`**: hệ thống gán (FR-012) |
| `UpdateMemberRequest` | `string? FullName`, `string? Email` | **Không có `Code`, `RegisteredDate`**: nếu body gửi kèm thì bị bỏ qua (FR-014, OQ-04) |

`GET /api/members/next-code` dùng lại `NextCodeDto` trong `BookDtos.cs` (DD Sách §1.1 đã ghi "dùng lại được cho thành viên"); không tạo kiểu mới.

### 1.2 Repository (`IMemberRepository : IBaseRepository<Member>`)

| Hàm | Trả về | Truy vấn |
|-----|--------|----------|
| `SearchAsync(string? search)` | `IReadOnlyList<(Member Member, int ActiveLoans)>` | Chỉ thành viên `IsDeleted = false`. `search` (đã cắt, khác rỗng): `ILIKE '%search%'` trên `FullName` **hoặc** `Email`, escape `\`, `%`, `_`. `ActiveLoans` = số `Loan` của thành viên có `ReturnDate is null`, tính trong cùng truy vấn (sub-query `COUNT`). Sắp theo `Code` tăng dần |
| `EmailExistsAsync(string email, int? excludeMemberId)` | `bool` | Có thành viên `IsDeleted = false`, `Email = email` (email đã chuẩn hoá chữ thường) và `Id != excludeMemberId` (khi khác `null`). Thành viên đã xoá không tính (OQ-03) |
| `CountActiveLoansAsync(int memberId)` | `int` | `COUNT(Loan)` với `MemberId = memberId` và `ReturnDate is null` |

Kế thừa từ `BaseRepository<Member>`: `GetByCodeAsync` (bỏ qua đã xoá), `CodeExistsAsync` (tính cả đã xoá), `GetMaxCodeAsync`, `AddAsync`, `Update`, `SaveChangesAsync`.

**Dùng chung hàm escape LIKE**: `BookRepository` đang có `LikeEscape` và `EscapeLike` dạng `private`. Chuyển hai thành phần này lên `BaseRepository` thành `protected` để `MemberRepository` dùng lại; `BookRepository` chỉ bỏ bản riêng, hành vi không đổi (test `FR002_search_treats_wildcards_literally` của Sách giữ nguyên và phải vẫn xanh). Không chép lại hàm sang `MemberRepository`.

### 1.3 Service (`IMemberService : IBaseService<MemberDto, CreateMemberRequest, UpdateMemberRequest>`)

Thêm `SearchAsync(string? search) → IReadOnlyList<MemberDto>`. `MemberService` phụ thuộc `IMemberRepository`, `CodeGenerator` và `TimeProvider` (lấy "hôm nay" cho `RegisteredDate`, FR-032):

```csharp
var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
```

Không gọi `DateTime.Now`/`DateTime.Today` (architecture §7).

## 2. Validate từng trường

Áp dụng cho `CreateMemberRequest` và `UpdateMemberRequest` (trừ `Code` chỉ có ở Create). Mọi chuỗi **cắt khoảng trắng hai đầu trước khi kiểm tra** và lưu giá trị đã cắt (§4).

| Trường | `field` (JSON) | Nhãn trong thông báo | Kiểm tra theo thứ tự | Mã lỗi |
|--------|----------------|----------------------|----------------------|--------|
| Code | `code` | mã thành viên | 1. `null`/rỗng → 2. không khớp `^M[0-9]{4}$` (phân biệt hoa thường: `m0001` là sai) | `VALIDATION_REQUIRED` → `MEMBER_CODE_INVALID` |
| FullName | `fullName` | họ tên / Họ tên | 1. rỗng → 2. > 100 ký tự | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 100) |
| Email | `email` | email / Email | 1. rỗng → 2. > 254 ký tự → 3. sai định dạng | `VALIDATION_REQUIRED` → `VALIDATION_MAX_LENGTH` (`n` = 254) → `MEMBER_EMAIL_INVALID` |

**Định dạng email** (BD chỉ ghi "đúng định dạng email"): khớp `^[^@\s]+@[^@\s]+\.[^@\s]+$` sau khi cắt — đúng một `@`, phần trước và sau `@` không rỗng, không có khoảng trắng, phần tên miền có ít nhất một dấu `.` không nằm ở đầu/cuối. Ví dụ sai: `an.nguyen`, `an@`, `@example.com`, `an@example`, `an nguyen@example.com`, `an@@example.com`. Không kiểm tra tên miền có thật (ngoài phạm vi).

**Chuẩn hoá email**: sau khi qua cả 3 bước kiểm tra, đổi sang chữ thường bằng `ToLowerInvariant()`; giá trị chữ thường được dùng để kiểm tra trùng, lưu vào CSDL và đưa vào thông báo `MEMBER_EMAIL_DUPLICATE` (`{email}`). Vì vậy `An.Nguyen@Example.com` trùng với `an.nguyen@example.com` (FR-013).

- Nhãn giống DD Sách: `VALIDATION_REQUIRED` dùng chữ thường ("Vui lòng nhập họ tên.", "Vui lòng nhập email."), `VALIDATION_MAX_LENGTH` viết hoa chữ đầu ("Họ tên không được dài quá 100 ký tự.").
- `ApiError.field` luôn là tên trường JSON (`code`, `fullName`, `email`).
- Độ dài tính theo `string.Length` sau khi cắt.

## 3. Luồng từng API và thứ tự kiểm tra luật

Một yêu cầu vi phạm nhiều luật chỉ trả **lỗi đầu tiên**. Nguyên tắc chung như DD Sách: **tồn tại → dữ liệu đầu vào (theo thứ tự trường ở §2) → luật cần đọc CSDL**. Giữa hai luật cần đọc CSDL khi thêm mới: **trùng mã trước, trùng email sau** (theo thứ tự trường).

Controller (`MembersController`, route `api/members`) chỉ gọi service và bọc kết quả bằng `ApiResponse<T>.Ok(...)`.

### 3.1 `GET /api/members?search=` (FR-010, FR-011)

1. `MemberService.SearchAsync(search)` → `IMemberRepository.SearchAsync` (chuỗi rỗng coi như không lọc).
2. Ánh xạ sang `MemberDto` với `ActiveLoanCount = ActiveLoans`.
3. `200 ApiResponse<MemberDto[]>`, sắp theo `code`. Không có kết quả → mảng rỗng.

### 3.2 `GET /api/members/next-code` (FR-012)

`CodeGenerator.NextAsync(repository, 'M', "thành viên")` → `200 { code }`. Mã lớn nhất tính cả thành viên đã xoá (OQ-05). Vượt `M9999` → `409 CODE_EXHAUSTED` ("Đã hết mã khả dụng cho thành viên."). Route `next-code` khai báo cụ thể nên được ưu tiên hơn `{code}`.

### 3.3 `GET /api/members/{code}`

1. `GetByCodeAsync(code)` (bỏ qua đã xoá). Không có → `404 MEMBER_NOT_FOUND`.
2. `CountActiveLoansAsync(member.Id)` → `200 MemberDto`.

### 3.4 `POST /api/members` (FR-012, FR-013)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | Validate theo §2, lần lượt `code` → `fullName` → `email` | `400` như §2 |
| 2 | `CodeExistsAsync(code)` — tính cả thành viên đã xoá | `409 MEMBER_CODE_DUPLICATE` (`{code}`), `field = code` |
| 3 | `EmailExistsAsync(email, null)` — chỉ thành viên chưa xoá | `409 MEMBER_EMAIL_DUPLICATE` (`{email}` = email chữ thường), `field = email` |
| 4 | Tạo `Member { RegisteredDate = today, IsDeleted = false }` với giá trị đã cắt/chuẩn hoá → `AddAsync` → `SaveChangesAsync` | — |
| 5 | Trả `201 ApiResponse<MemberDto>` với `ActiveLoanCount = 0` | — |

Email của thành viên đã xoá được dùng lại (OQ-03, index unique có điều kiện `IsDeleted = false` cho phép).

### 3.5 `PUT /api/members/{code}` (FR-013, FR-014)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | `GetByCodeAsync(code)` | `404 MEMBER_NOT_FOUND` (kể cả đã xoá) |
| 2 | Validate theo §2, lần lượt `fullName` → `email` | `400` như §2 |
| 3 | `EmailExistsAsync(email, member.Id)` — bỏ chính thành viên này | `409 MEMBER_EMAIL_DUPLICATE`, `field = email` |
| 4 | Gán `FullName`, `Email`; **không đụng `Code`, `RegisteredDate`** → `Update` → `SaveChangesAsync` | — |
| 5 | `activeLoans = CountActiveLoansAsync(member.Id)` → `200 MemberDto` | — |

Giữ nguyên email của chính mình (kể cả đổi hoa/thường) là hợp lệ.

### 3.6 `DELETE /api/members/{code}` (FR-015, FR-016, BR-04)

| Bước | Kiểm tra | Lỗi |
|------|----------|-----|
| 1 | `GetByCodeAsync(code)` | `404 MEMBER_NOT_FOUND` (xoá lần hai cũng 404) |
| 2 | `CountActiveLoansAsync(member.Id) > 0` | `409 MEMBER_HAS_ACTIVE_LOANS` |
| 3 | `IsDeleted = true` → `Update` → `SaveChangesAsync` (xoá mềm) | — |
| 4 | `200 ApiResponse<object>` với `data = null` | — |

Sau khi xoá: thành viên không còn trong `GET /api/members` và `GET /api/members/{code}` (404); email được giải phóng cho thành viên mới; các `Loan` cũ vẫn trỏ tới dòng `Member` nên `LoanDto.memberName` còn nguyên (FR-016). Lựa chọn thành viên khi lập phiếu (Phase 5) dùng `GET /api/members` nên không thấy thành viên đã xoá.

Ghi chú (giống Review Sách #4): hai yêu cầu cùng email đến cùng lúc thì yêu cầu sau vấp index unique và nhận `500` thay vì `409`. Chấp nhận vì chỉ có một thủ thư (product.md §8).

## 4. Đăng ký và seed

- `Program.cs`: `AddScoped<IMemberRepository, MemberRepository>()`, `AddScoped<IMemberService, MemberService>()`.
- `Data/SeedData.cs` (T077): đổi chữ ký thành `Seed(LibraryDbContext context, TimeProvider timeProvider)`; `Program.cs` truyền `TimeProvider` lấy từ DI. Phần sách giữ nguyên. Thêm phần thành viên, **kiểm tra riêng**: chỉ chạy khi bảng `Members` chưa có dòng nào (kể cả đã xoá) — nhờ vậy DB đã có sách từ Phase 3 vẫn nhận được thành viên mà không cần `docker compose down -v`. `RegisteredDate` tính lùi từ `today`:

| Mã | Họ tên | Email | Ngày đăng ký |
|----|--------|-------|--------------|
| M0001 | Nguyễn Văn An | an.nguyen@example.com | today − 120 |
| M0002 | Trần Thị Bình | binh.tran@example.com | today − 100 |
| M0003 | Lê Hoàng Cường | cuong.le@example.com | today − 80 |
| M0004 | Phạm Thu Dung | dung.pham@example.com | today − 60 |
| M0005 | Hoàng Minh Đức | duc.hoang@example.com | today − 45 |
| M0006 | Vũ Ngọc Hà | ha.vu@example.com | today − 30 |

  M0001 khớp kịch bản US2-2 (tìm "văn an" / "an.nguyen"). Phiếu mượn và thành viên đã xoá mềm seed ở T098 (Phase 5). Ở Phase 4 mọi thành viên có `ActiveLoanCount = 0`.

## 5. Frontend (`FE/features/members/`)

| Tệp | Nội dung |
|-----|----------|
| `membersApi.ts` | `baseApi.injectEndpoints`: `getMembers({ search })` (GET, `providesTags: ['Members']`), `getNextMemberCode` (`keepUnusedDataFor: 0`), `createMember`, `updateMember({ code, ...body })`, `deleteMember(code)` (đều `invalidatesTags: ['Members']`) |
| `MemberListPage.tsx` | Tiêu đề "Thành viên". Ô tìm trên `Header` (`?q=`, `SEARCH_PARAM`) → `useDebounce` 300 ms → `search`. Thanh công cụ: nút "+ Thêm thành viên". Bảng: Mã, Họ tên, Email, Ngày đăng ký (hiển thị đúng chuỗi `yyyy-MM-dd` API trả), Số sách chưa trả, cột nút viền Sửa / Xoá. Hiện toàn bộ kết quả, **không phân trang** (updated 2026-12-09, OQ-12). Loading: `MESSAGES.loading`; rỗng: `EmptyState` `MESSAGES.emptyMembers`; lỗi tải: `ErrorBanner`. Xoá qua `ConfirmDialog` "Xoá thành viên {họ tên}?"; lỗi (vd. `MEMBER_HAS_ACTIVE_LOANS`) hiện bằng `ErrorBanner` trong dialog xác nhận |
| `MemberForm.tsx` | `Modal` form 2 cột: Mã, Họ tên, Email (`type="email"` chỉ để hỗ trợ bàn phím; form đặt `noValidate` để backend là nơi báo `MEMBER_EMAIL_INVALID`). Chế độ thêm: mã điền sẵn từ `getNextMemberCode`, sửa được. Chế độ sửa: mã `disabled`, không gửi `code`. Ngày đăng ký không có trên form. Lỗi có `field` → dưới ô đó qua `FormField`; lỗi không có `field` → `ErrorBanner` đầu dialog. Lưu thành công → đóng dialog |

Tệp dùng chung (chỉ thêm, không đổi hành vi đã có):
- `FE/App.tsx`: gắn `MemberListPage` vào route `/members` (thay `element={null}`).
- `FE/constants/messages.ts`: thêm `addMember: '+ Thêm thành viên'`.

FE không tự kiểm tra luật nghiệp vụ (BD §1).

## 6. Tệp sẽ tạo / sửa

| Task | Tệp |
|------|-----|
| T070 | `API/Dtos/MemberDtos.cs` |
| T071 | `API/Repositories/Interfaces/IMemberRepository.cs`, `API/Repositories/MemberRepository.cs`; dùng chung: `API/Repositories/BaseRepository.cs` (thêm `protected` `LikeEscape`, `EscapeLike`), `API/Repositories/BookRepository.cs` (bỏ bản `private`) — §1.2 |
| T072 | `API/Services/Interfaces/IMemberService.cs`, `API/Services/MemberService.cs` |
| T073 | `API/Controllers/MembersController.cs`, `API/Program.cs` (DI) |
| T074–T075 | `TEST/Members/MemberServiceTests.cs` |
| T076 | `TEST/Api/ApiTests.cs` |
| T077 | `API/Data/SeedData.cs`, `API/Program.cs` (truyền `TimeProvider` vào `Seed`) |
| T078–T080 | `FE/features/members/membersApi.ts`, `MemberListPage.tsx`, `MemberForm.tsx`; dùng chung: `FE/App.tsx`, `FE/constants/messages.ts` — §5 |
| T081 | `FE/features/members/MemberForm.test.tsx` |

## 7. Test sẽ có

Test service dựng `MemberService` với `MemberRepository` thật trên `TestDb`, `CodeGenerator` thật và `FakeClock.At(today)`. Phiếu mượn cần cho FR-010/BR-04/FR-016 chèn thẳng bằng `LibraryDbContext` (chưa có `LoanService`), kèm một `Book` tối thiểu.

**`TEST/Members/MemberServiceTests.cs`**

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR010_lists_members_with_active_loan_count` | Thành viên có 2 phiếu chưa trả + 1 phiếu đã trả → `ActiveLoanCount = 2`; đủ 5 trường; sắp theo mã; bỏ thành viên đã xoá | US2-1 |
| `FR011_search_matches_full_name_case_insensitive` | Tìm "văn an" ra "Nguyễn Văn An" | US2-2 |
| `FR011_search_matches_email_partial` | Tìm "an.nguyen" (và "AN.NGUYEN") ra thành viên đó | US2-2 |
| `FR011_search_treats_wildcards_literally` | Tìm "_" không trả mọi thành viên | — |
| `FR012_next_code_follows_max_code_including_deleted` | Có `M0012` (đã xoá) → gợi ý `M0013` | US2-3 |
| `FR012_registered_date_is_today` | `FakeClock.At(2026-12-01)` → tạo xong `RegisteredDate = 2026-12-01`, `ActiveLoanCount = 0`; giá trị được cắt khoảng trắng, đọc lại được | US2-4 |
| `FR012_accepts_code_other_than_suggested` | Nhập mã khác mã gợi ý vẫn tạo được | US2-3 |
| `FR012_rejects_invalid_code_format` | `M12`, `m0001`, `B0001`, `M00012` → `MEMBER_CODE_INVALID`, `field = code` | US2-6 |
| `FR012_rejects_duplicate_code_including_deleted` | Trùng mã thành viên đang có / đã xoá → `MEMBER_CODE_DUPLICATE` | US2-6 |
| `FR013_rejects_missing_required_fields` | Thiếu/rỗng/chỉ khoảng trắng `code`, `fullName`, `email` → `VALIDATION_REQUIRED` đúng `field` | — |
| `FR013_rejects_too_long_fields` | Họ tên 101, email 255 ký tự → `VALIDATION_MAX_LENGTH` | — |
| `FR013_rejects_invalid_email_format` | Các ví dụ sai ở §2 → `MEMBER_EMAIL_INVALID`, `field = email` | US2-6 |
| `FR013_stores_email_lowercase` | `An.Nguyen@Example.COM` → lưu `an.nguyen@example.com` | — |
| `FR013_rejects_duplicate_email_case_insensitive` | Đã có `an.nguyen@example.com`, thêm `AN.Nguyen@example.com` → `MEMBER_EMAIL_DUPLICATE`, thông báo có email chữ thường | US2-5 |
| `FR013_allows_email_of_deleted_member` | Email của thành viên đã xoá dùng lại được (OQ-03) | — |
| `FR013_reports_first_error_in_field_order` | Sai cả mã lẫn email → chỉ báo `code`; mã trùng + email trùng → chỉ báo `MEMBER_CODE_DUPLICATE` | — |
| `FR014_updates_name_and_email_but_not_code_or_date` | Sửa họ tên/email thành công; mã và ngày đăng ký giữ nguyên (đồng hồ đã sang ngày khác) | — |
| `FR014_rejects_email_of_other_member` | Sửa sang email thành viên khác → `MEMBER_EMAIL_DUPLICATE` | US2-5 |
| `FR014_keeps_own_email` | Sửa họ tên, giữ email của mình (đổi hoa/thường) → hợp lệ | — |
| `FR014_update_unknown_or_deleted_member_not_found` | Sửa mã không có / đã xoá → `MEMBER_NOT_FOUND` | — |
| `BR04_FR015_rejects_delete_member_with_active_loan` | Còn phiếu chưa trả → `MEMBER_HAS_ACTIVE_LOANS`, thành viên vẫn còn. Tên mang cả `BR04` và `FR015` (cùng cách đặt với `BR04_FR008_…` của Sách) | US2-7 |
| `FR016_soft_deleted_member_hidden_but_kept_on_loans` | Chỉ còn phiếu đã trả → xoá được; biến mất khỏi danh sách và `GetByCode` (404); dòng `Member` vẫn còn với `IsDeleted = true`, phiếu cũ vẫn đọc được họ tên | US2-8 |
| `FR016_delete_twice_not_found` | Xoá lần hai → `MEMBER_NOT_FOUND` | — |

Ghi chú tên test: tasks.md T075 ghi `BR04_rejects_delete_member_with_active_loan`; DD dùng `BR04_FR015_…` cho khớp quy ước đã chốt ở Review Sách #3. Khi DD được duyệt, sửa tên này trong T075 của `specs/tasks.md`.

**`TEST/Api/ApiTests.cs`** (thêm; dùng mã `M09xx` để không đụng seed)

| Test | Kiểm tra |
|------|----------|
| `Members_post_returns_201_with_api_response` | `201`, `success = true`, `data.code` đúng, `data.registeredDate` dạng `yyyy-MM-dd` |
| `Members_get_unknown_returns_404_member_not_found` | `404`, `error.code = MEMBER_NOT_FOUND` |
| `Members_post_duplicate_email_returns_409` | `409`, `error.code = MEMBER_EMAIL_DUPLICATE`, `error.field = email` |
| `Members_post_invalid_email_returns_400_with_field` | `400`, `error.code = MEMBER_EMAIL_INVALID`, `error.field = email` |
| `Members_put_and_delete_return_200` | `PUT` → `200` với DTO mới; `DELETE` → `200`, `data = null`; `GET` sau đó → `404` |
| `Members_list_and_next_code_return_200` | `GET /api/members?search=` trả mảng; `next-code` trả `{ code }` |

**`FE/features/members/MemberForm.test.tsx`** (T081, mock `fetch`)

| Test | Kiểm tra |
|------|----------|
| hiện lỗi email trùng dưới ô email | `POST /api/members` trả `409` với `error = { code: MEMBER_EMAIL_DUPLICATE, field: email, … }` → thông báo hiện ngay dưới ô Email, dialog không đóng |

## 8. Ngoài phạm vi của DD này

- Phiếu mượn (tạo/trả) — DD `loan.md`. Ở đây chỉ **đọc** số phiếu chưa trả.
- Khôi phục thành viên đã xoá, sửa mã hoặc ngày đăng ký, gửi email cho thành viên (product.md §7).
- Kiểm tra ngày mượn so với ngày đăng ký (OQ-01, thuộc DD Phiếu mượn).
