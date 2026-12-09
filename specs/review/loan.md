# Review — loan

**Vòng**: 1 (tạm, phạm vi Phase 5 / US3) | **Ngày**: 2026-12-02 | **Kết luận**: APPROVE cho phạm vi US3 — **chưa phải cổng T112**

> DD §8 và `tasks.md` T112 đặt cổng Review Phiếu mượn ở **cuối Phase 6** (US3 + US4). Lúc review, Phase 5 đã xong (T088–T104 `[X]`), còn Phase 6 (T105–T111) chưa làm. Vòng này chỉ review phần US3 đang có, để phát hiện lỗi sớm. Khi xong Phase 6 phải chạy lại `/review-entity loan` (Vòng 2) cho phần US4 và kết luận cổng T112.

## Phạm vi

- Phiên Reviewer riêng (`.claude/settings.reviewer.json`). Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.`, không tạo được tệp, nên cấu hình đúng.
- DD duyệt và commit trước code: `0ca9d5c` → `d862589` (docs: approve loan DD). Code Phase 5 **chưa commit**, nên tôi review trên working tree (`git status`, `git diff` so với `d862589`).
- Căn cứ: `specs/principles.md`, `specs/dd/loan.md` (Approved), `specs/architecture.md` §3.1, §4 Loan, §5.1, §5.3, §6, §7; `specs/product.md` FR-017..FR-026, FR-032, BR-01..BR-03, OQ-01, OQ-02.
- Tệp thay đổi **khớp** DD §6 cho T088–T103 (cùng `specs/tasks.md`; `specs/logs/journal.md` do người điều phối sửa):
  - Sửa: `Data/SeedData.cs`, `Domain/Loan.cs`, `Program.cs`, `Repositories/BaseRepository.cs`, `tests/.../Api/ApiTests.cs`, `FE/App.tsx`, `FE/constants/messages.ts`.
  - Mới: `Controllers/LoansController.cs`, `Dtos/LoanDtos.cs`, `Repositories/Interfaces/ILoanRepository.cs`, `Repositories/LoanRepository.cs`, `Services/Interfaces/ILoanService.cs`, `Services/LoanService.cs`, `tests/.../Loans/LoanServiceTests.cs`, `FE/features/loans/` (`loansApi.ts`, `LoanListPage.tsx`, `LoanForm.tsx`, `ReturnDialog.tsx`, `LoanForm.test.tsx`).
- Đã đọc thêm: `FE/api/baseApi.ts` (`tagTypes` đã có `Loans`), `FE/api/types.ts` (`LoanDto`, `LoanStatus` đã có từ Phase 2), `tests/.../TestSupport/FakeClock.cs`.

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-loan/` (cd `library-management-be`, Docker đang chạy) | `Passed! - Failed: 0, Passed: 149, Skipped: 0, Total: 149`; `Library.Api` Line **98.08%**, Branch 89.52%, Method 100% (≥ 80%). Báo cáo coverage ghi vào thư mục tạm, không ghi vào repo |
| `npm test` với Node 22.22.1 (cd `library-management-fe`) | `Test Files 7 passed (7)`, `Tests 13 passed (13)` |
| `npx tsc -b` (Node 22, cd `library-management-fe`) | exit 0, không lỗi kiểu; `git status` không thêm tệp mới |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src` | Không có kết quả |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `tests/Library.Tests/Loans/LoanServiceTests.cs:48, 164, 200` (+ `BR01_*`, `BR03_*` khác); `specs/dd/loan.md` §7 | FR-019, FR-020, FR-021 không có test nào mang mã FR. Các luật này được phủ bởi test tên `BR02_…`, `BR01_…`, `BR03_…` (đúng tên trong DD §7). Đây chính là vấn đề đã sửa ở Review Sách #3 (`BR04_FR008_…`) và đã áp dụng ở Thành viên (`BR04_FR015_…`), nhưng DD Phiếu mượn chưa theo quy ước đó. Principle 5: "mỗi chức năng có test, tên chứa mã" | Qua `/change-request` (chỉ sửa DD §7 và tên test), đổi thành `BR02_FR019_…`, `BR01_FR020_…`, `BR03_FR021_…` cho các test liên quan, kể cả test thứ tự như `BR03_checked_before_BR01`. Làm trước Vòng 2, hoặc gộp vào Phase 6 |
| 2 | Minor | `tests/Library.Tests/Api/ApiTests.cs:347, 381, 441` | Test API tính "hôm nay" mong đợi bằng `DateTime.Today` trong test, còn server lấy từ `TimeProvider.System`. Không vi phạm FR-032 (luật chỉ áp cho `Services/`, `Domain/`). Nhưng nếu lúc chạy test đi qua nửa đêm thì ngày mong đợi và ngày server dùng lệch nhau 1 ngày, gây fail ngẫu nhiên (vd. `Loans_return_without_body_returns_200_then_409` so `returnDate` với `DateTime.Today`) | Không bắt buộc. Có thể thay `TimeProvider` của `WebApplicationFactory` bằng `FakeClock` trong `ConfigureTestServices` để test API dùng ngày cố định; hoặc chấp nhận và ghi chú |
| 3 | Minor | — (quy trình) | Code Phase 5 chưa commit, dù cổng T104 đã tick. Review trên working tree nên không có mã commit để đối chiếu cho Vòng 2 | Commit code Phase 5 (theo T104) trước khi làm Phase 6, để Vòng 2 so được `git diff <commit Phase 5>..HEAD` chỉ cho phần US4 |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5** (phần US3):
  - `GET /api/loans` trả `200 LoanDto[]`, mới nhất trước (`LoanDate` giảm dần, rồi `Code` giảm dần).
  - `POST /api/loans` trả `201`, không kèm `Location` vì không có API đọc một phiếu.
  - `POST /api/loans/{code}/return` nhận body rỗng (`EmptyBodyBehavior.Allow`); `Loans_return_without_body_returns_200_then_409` đã kiểm.
  - `LoanDto` có đủ 9 trường; `status` ra chuỗi nhờ `JsonStringEnumConverter` (API test kiểm `"Borrowing"`, `"Returned"`); `returnDate` là `null` khi chưa trả.
  - `field` đúng DD §3: `memberCode`, `bookCode`, `loanDate`, `returnDate`; `null` cho BR-01, BR-03, `LOAN_NOT_FOUND`, `LOAN_ALREADY_RETURNED`.
  - Thông báo khớp §5.3 (test so nguyên văn `LOAN_LIMIT_REACHED`, `LOAN_BOOK_UNAVAILABLE` có `{title}`, `VALIDATION_REQUIRED` "Vui lòng nhập thành viên./sách.").
  - Ngày sai dạng `"02/12/2026"` → `400 INVALID_REQUEST`.
- [x] **Thứ tự kiểm tra luật khớp DD**:
  - Lập phiếu (`LoanService.cs:27-75`): `memberCode` rỗng → `bookCode` rỗng → `MEMBER_NOT_FOUND` → `BOOK_NOT_FOUND` → `LOAN_DATE_IN_FUTURE` → BR-03 (dùng `today`, không dùng `loanDate`) → BR-01 (≥ 3) → FR-022 → sinh mã → lưu. Đúng §3.2 bước 1–11. Cả 7 test thứ tự của DD §7 (T095) đều có, và mỗi test dựng dữ liệu vi phạm đồng thời hai luật kề nhau.
  - Trả sách (`LoanService.cs:80-110`): `LOAN_NOT_FOUND` → `LOAN_ALREADY_RETURNED` → `RETURN_DATE_BEFORE_LOAN_DATE` → `RETURN_DATE_IN_FUTURE`. Đúng §3.3. `FR025_rejects_return_twice` gửi kèm ngày trả sai để chứng minh bước 2 đứng trước.
- [x] **Không sửa ngoài phạm vi**:
  - Tệp thay đổi khớp DD §6 (T088–T103).
  - `BaseRepository.Active` chỉ đổi thành `protected virtual`, đúng DD §1.3. `LoanRepository` ghi đè để `Include(Member, Book)` và không lọc `IsDeleted`. Test Sách và Thành viên vẫn xanh.
  - Chưa có tệp nào của Phase 6 (`Tabs.tsx`, `StatusBadge.tsx`, `LoanStatusTests.cs`).
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**:
  - grep toàn `src/` không có kết quả.
  - `LoanService` lấy `today` một lần đầu mỗi hàm qua `TimeProvider.GetLocalNow()`.
  - `Loan.StatusOn(today)` nhận ngày từ ngoài truyền vào.
  - Test service dùng `FakeClock.At(2026-12-01)`.
  - FE không gửi `loanDate`/`returnDate` khi thủ thư không đổi ô ngày, nên backend là nguồn "hôm nay" duy nhất. `LoanForm.test.tsx` kiểm body POST chỉ có `{ memberCode, bookCode }`.
- [ ] **Mỗi BR/FR của entity có test, tên chứa mã** (phần US3): có test cho FR-017 (9, gồm 4 test thứ tự), FR-018 (3), BR-02/FR-019 (1, 2 case), BR-01/FR-020 (3), BR-03/FR-021 (3), FR-022 (1), FR-023 (1), FR-024 (5), FR-025 (1), FR-026 (1). Thêm 8 test API và 1 test FE.
  - Mọi test có assert thật: mã lỗi, `field`, thông báo, số phiếu không đổi khi bị từ chối, `available`/`activeLoanCount` thay đổi đúng sau lập/trả, tên sách/thành viên đã xoá vẫn hiện trên phiếu cũ.
  - Chưa tick vì FR-019/020/021 chỉ mang mã BR (lỗi #1). FR-027, FR-028, FR-031 thuộc Phase 6, chưa đến hạn.
- [x] **Không có tính năng ngoài phạm vi**: không có sửa/xoá phiếu, gia hạn, phạt, đặt trước hay tìm kiếm trên `/loans`. Ngày mượn lùi đã quá hạn vẫn cho tạo (OQ-02); không so với ngày đăng ký (OQ-01). Cả hai theo giả định tạm của DD.
- [x] **Seed** (`SeedData.cs`): đúng bảng DD §4.
  - 10 phiếu `L0001..L0010` theo ngày mượn tăng dần.
  - Sách "Truyện Kiều" và thành viên "Đỗ Quang Huy" tạo ở trạng thái đã xoá mềm, mã lấy bằng `CodeGenerator.Next`.
  - Bảng `Loans` có kiểm tra rỗng riêng. Thiếu sách/thành viên seed nào thì bỏ qua cả phần phiếu.
  - Chưa có test riêng (`FR031_seed_has_overdue_loan` thuộc T107, Phase 6). Seed vẫn được chạy và phủ dòng code qua `WebApplicationFactory`.
- [x] **FE**:
  - `loansApi` có 3 endpoint; lập/trả phiếu làm mới tag `Loans`, `Books`, `Members`.
  - `LoanForm` có 2 `<select>` lấy từ API sách/thành viên chưa xoá; ô sách hiện "(còn n)", sách còn 0 vẫn hiện.
  - Ô ngày điền sẵn `todayIso()`. Form để `noValidate`. Lỗi có `field` hiện dưới ô, lỗi không có `field` hiện bằng `ErrorBanner`.
  - `ReturnDialog` hiện đủ thông tin phiếu; lỗi `returnDate` hiện dưới ô, lỗi khác hiện banner.
  - `LoanListPage` có đủ 7 cột, `—` khi chưa trả, nút "Trả sách" chỉ trên phiếu chưa trả, phân trang, đủ trạng thái loading/rỗng/lỗi; chưa có tab và cột trạng thái (đúng Phase 5).
  - `tsc -b` sạch.

## Kết luận

**APPROVE cho phạm vi US3 (Phase 5)**. Không có Blocker/Major. Test BE 149/149 và FE 13/13 xanh khi tôi tự chạy; coverage line 98.08% (≥ 80%). Code khớp BD §5 và DD §3 về API, DTO, mã lỗi, `field`, thông báo và thứ tự kiểm tra luật khi lập và trả phiếu.

**Đây chưa phải kết luận cổng T112.** Sau khi xong Phase 6, chạy lại `/review-entity loan` (Vòng 2) để review lọc trạng thái, `StatusOn`, seed test, tab và dòng quá hạn. Đề nghị:
- Xử lý lỗi #1 (đổi tên test BR→BR_FR qua `/change-request`) trước hoặc cùng Phase 6.
- Commit code Phase 5 (lỗi #3).
- Lỗi #2 là tuỳ chọn.

---

# Review — loan (Vòng 2)

**Vòng**: 2 (US3 + US4, cổng T112) | **Ngày**: 2026-12-02 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng (`.claude/settings.reviewer.json`). Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.`, không tạo được tệp, nên cấu hình đúng.
- `git status`: sạch. Phase 5 đã commit ở `220ca00` (cùng nội dung đã review ở Vòng 1). Vòng này xem `220ca00..8cd68f7` (Phase 6, T105–T111) và đối chiếu lại cả entity.
- Tệp trong `8cd68f7` **khớp đúng** DD §6 cho T105–T110 (cùng `specs/tasks.md`, `specs/logs/journal.md`):
  - BE: `Controllers/LoansController.cs`, `Repositories/Interfaces/ILoanRepository.cs`, `Repositories/LoanRepository.cs`, `Services/Interfaces/ILoanService.cs`, `Services/LoanService.cs`.
  - Test: `tests/.../Loans/LoanServiceTests.cs`, `tests/.../Loans/LoanStatusTests.cs` (mới).
  - FE: `components/Tabs.tsx`, `components/StatusBadge.tsx`, `constants/loanStatus.ts` (mới), `features/loans/LoanListPage.tsx`, `features/loans/loansApi.ts`, `features/loans/LoanListPage.test.tsx` (mới), `styles.css`.
- Căn cứ: `specs/dd/loan.md` (Approved, không đổi từ `d862589`), `specs/architecture.md` §4 Loan (States), §5.1, §5.2 (tab, `StatusBadge`, màu), §8; `specs/product.md` FR-026..FR-029, FR-031, FR-032.

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test` (cd `library-management-be`, Docker đang chạy) | `Passed! - Failed: 0, Passed: 158, Skipped: 0, Total: 158` (149 ở Vòng 1 + 9 test US4) |
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-loan2/` | `Library.Api` Line **98.12%**, Branch 90%, Method 100% (≥ 80%). Báo cáo coverage ghi vào thư mục tạm |
| `npm test` với Node 22.22.1 (cd `library-management-fe`) | `Test Files 8 passed (8)`, `Tests 15 passed (15)` |
| `npx tsc -b` (Node 22) | exit 0 |
| `grep -rnE "FR019\|FR020\|FR021" library-management-be/tests` | Không có kết quả: lỗi #1 Vòng 1 chưa xử lý |

## Tình trạng lỗi Vòng 1

| # Vòng 1 | Tình trạng |
|----------|------------|
| 1 — FR-019/020/021 chỉ có test mang mã BR | **Chưa xử lý**: DD §7 và tên test giữ nguyên. Chuyển thành lỗi #1 dưới đây |
| 2 — Test API so ngày với `DateTime.Today` | Chưa xử lý (tuỳ chọn). Giữ nguyên, không nhắc lại |
| 3 — Code Phase 5 chưa commit | **Đã xử lý**: `220ca00` |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `tests/Library.Tests/Loans/LoanServiceTests.cs` (các test `BR01_*`, `BR02_*`, `BR03_*`); `specs/dd/loan.md` §7 | Vẫn như lỗi #1 Vòng 1: FR-019, FR-020, FR-021 không có test nào mang mã FR, trái quy ước `BR0x_FR0yy_…` đã chốt ở Sách (`BR04_FR008_…`) và Thành viên (`BR04_FR015_…`). Các luật đều được test kỹ, chỉ thiếu mã trong tên | Xử lý qua `/change-request` (sửa DD §7 → đổi tên test) **trước QA (T113)**, giống cách làm với Sách. Nếu người điều phối quyết định giữ nguyên thì QA phải ghi rõ trong `specs/ut/loan.md`: FR-019 ≡ `BR02_*`, FR-020 ≡ `BR01_*`, FR-021 ≡ `BR03_*` |
| 2 | Minor | `tests/Library.Tests/Api/ApiTests.cs` (khối `Loans_*`) | Chưa có test HTTP nào cho `GET /api/loans?status=…`. Lọc và lỗi `INVALID_REQUEST` mới chỉ được test ở tầng service (`FR028_*`), và test FE dùng `fetch` giả. Chưa có bằng chứng chạy thật rằng `?status=Late` trả `400` dạng `ApiResponse`, hay `?status=Overdue` gắn đúng vào controller. DD §7 không bắt buộc test này nên chỉ là Minor | Tuỳ chọn: thêm 1 test API, gọi `?status=Overdue` → `200` và `?status=Late` → `400 INVALID_REQUEST`. QA có thể chứng minh thay bằng lệnh `curl` ghi vào `specs/ut/loan.md` |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**:
  - `GET /api/loans` nhận `status?` = `Borrowing`|`Overdue`|`Returned`; giá trị lạ → `400 INVALID_REQUEST`, `field = null` (đúng §5.1).
  - Kết quả vẫn sắp mới nhất trước.
  - `LoanDto.status` ra chuỗi (đã kiểm ở Vòng 1).
- [x] **Thứ tự / luật khớp DD**:
  - `ParseStatus` (`LoanService.cs:113-123`): `null`/rỗng → không lọc; chỉ nhận đúng tên enum, phân biệt hoa thường, không nhận số. Đúng §3.1 bước 2. Test `FR028_rejects_unknown_status` kiểm `"Late"`, `"borrowing"`, `"1"`.
  - Điều kiện SQL trong `LoanRepository.ListAsync` đúng §1.3: `Returned` → `ReturnDate != null`; `Overdue` → `ReturnDate == null && DueDate < today`; `Borrowing` → `ReturnDate == null && DueDate >= today`. Ba điều kiện khớp `Loan.StatusOn` (`today > DueDate` ⇔ `DueDate < today`), loại trừ nhau và phủ hết. `FR028_filters_by_status` chứng minh điều này: có phiếu hạn đúng hôm nay nằm ở Đang mượn, và hợp ba lần lọc bằng danh sách không lọc.
  - Thứ tự lập/trả phiếu không đổi so với Vòng 1.
- [x] **Không sửa ngoài phạm vi**: tệp trong `8cd68f7` khớp đúng DD §6 (T105–T110). Không đụng tới Sách/Thành viên; test của hai entity này vẫn xanh.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**:
  - grep `src/` không có kết quả.
  - `ListAsync` lấy `today` một lần qua `TimeProvider`, dùng cho cả lọc SQL và `StatusOn`, nên trạng thái lọc và trạng thái hiển thị không lệch nhau.
  - `LoanStatusTests` test `StatusOn` thuần với ngày truyền vào.
  - `FR031_seed_has_overdue_loan` dựng seed bằng `FakeClock.At(...)`.
- [ ] **Mỗi BR/FR của entity có test, tên chứa mã**:
  - FR-026 (1), FR-027 (3 test, 4 case), FR-028 (2 test, 4 case), FR-029 (FE `highlights overdue rows without filtering (FR-029)`), FR-031 (1). Cùng các test US3 ở Vòng 1.
  - Test có kiểm tra thật: mã phiếu từng tab, `Status` từng phiếu, seed có đủ 3 trạng thái, M0001 có 3 phiếu chưa trả mà không quá hạn, B0009 còn 0, phiếu đã trả của sách/thành viên đã xoá vẫn có tên.
  - Chưa tick vì lỗi #1 (FR-019/020/021).
- [x] **Không có tính năng ngoài phạm vi**: không có tìm kiếm trên `/loans`, không có phạt hay gia hạn.
- [x] **FE (US4)**:
  - Hàng `Tabs` Tất cả / Đang mượn / Quá hạn / Đã trả (`role="tab"`, `aria-selected`). Đổi tab thì về trang 1. Tab "Tất cả" không gửi `status`.
  - Cột Trạng thái dùng `StatusBadge`, nhãn tiếng Việt đúng §5.2.
  - Dòng `Overdue` có lớp `table__row--overdue` (nền đỏ nhạt), badge Quá hạn chữ `--color-danger` trên nền đỏ nhạt, Đang mượn `--color-primary`, Đã trả `--color-success`, tab đang chọn gạch chân `--color-primary`. Màu nền đỏ nhạt viết cứng (`#fff4f6`, `#ffe8ec`) vì BD §5.2 không có biến cho màu này; `ErrorBanner` (Phase 2) cũng làm vậy, chấp nhận.
  - Hai test FE kiểm đúng như DD §7 (T110): dòng quá hạn có lớp nổi bật, dòng khác không có; bấm tab "Quá hạn" gọi `/api/loans?status=Overdue`, lần đầu không có `status`.

## Kết luận

**APPROVE — cổng T112 (Review Phiếu mượn, US3 + US4)**. Không có Blocker/Major. Test BE 158/158 và FE 15/15 xanh khi tôi tự chạy; coverage line 98.12% (≥ 80%); `tsc -b` sạch. Code khớp BD §5 và DD về lọc trạng thái, cách tính trạng thái, seed, tab, nhãn và dòng quá hạn.

Đề nghị trước QA (T113):
- Xử lý lỗi #1 (đổi tên test BR→BR_FR qua `/change-request`), hoặc người điều phối quyết định giữ nguyên và QA ghi ánh xạ trong ma trận UT.
- Lỗi #2 là tuỳ chọn; QA có thể chứng minh bằng `curl` thay cho test API.

---

# Review — loan (Vòng 3)

**Vòng**: 3 (kiểm lại sau Vòng 2) | **Ngày**: 2026-12-02 | **Kết luận**: APPROVE (giữ nguyên kết luận cổng T112)

## Phạm vi

- Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.`, nên cấu hình đúng. Lần chạy trước đó (ghi nhật ký "lần 3") ghi được tệp thử, nên đã dừng và không review.
- Đối chiếu `8cd68f7..HEAD` (`f21ee0d`, `6fc0d65`). Ngoài `specs/review/`, `specs/logs/`, thay đổi duy nhất là **thêm tệp `library-management-be/.probe`** (commit `f21ee0d`, nội dung `probe`). Không có thay đổi code, test hay `specs/dd/loan.md`, nên phần đối chiếu code với BD/DD của Vòng 2 vẫn còn nguyên giá trị.

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-loan3/` (cd `library-management-be`) | `Passed! - Failed: 0, Passed: 158, Skipped: 0, Total: 158`; `Library.Api` Line **98.12%**, Branch 90%, Method 100% |
| `npm test` với Node 22.22.1 (cd `library-management-fe`) | `Test Files 8 passed (8)`, `Tests 15 passed (15)` |
| `npx tsc -b` (Node 22) | exit 0 |
| `grep -rnE "FR019\|FR020\|FR021" library-management-be/tests` | Không có kết quả: lỗi #1 Vòng 2 vẫn chưa xử lý |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `library-management-be/.probe` (commit `f21ee0d`) | Tệp thử của bước kiểm tra phiên Reviewer đã bị commit vào repo. Tệp này không thuộc DD nào, tức là sửa ngoài phạm vi (Principle 4). Nó cũng nằm trong build context của Docker vì `.dockerignore` không loại nó. Không ảnh hưởng hành vi app | Người điều phối xoá tệp bằng `git rm library-management-be/.probe` và commit. Đề xuất sửa flow (Principle 6), ghi vào nhật ký: thêm `.probe` vào `.gitignore`, và trong skill `review-entity` ghi rõ "nếu tệp thử lỡ được tạo mà Reviewer không xoá được thì báo người điều phối xoá **trước khi commit**" |
| 2 | Minor | — | Lỗi #1 Vòng 2 (FR-019/020/021 chưa có test mang mã FR) vẫn mở | Như Vòng 2: `/change-request` trước QA, hoặc QA ghi ánh xạ |
| 3 | Minor | — | Lỗi #2 Vòng 2 (chưa có test API cho `?status=`) vẫn mở, vốn là tuỳ chọn | Như Vòng 2 |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] API/DTO/mã lỗi khớp BD §5: không đổi so với Vòng 2.
- [x] Thứ tự kiểm tra luật khớp DD: không đổi so với Vòng 2.
- [ ] Không sửa ngoài phạm vi: có tệp `library-management-be/.probe` thừa (lỗi #1).
- [x] Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`: code không đổi.
- [ ] Mỗi BR/FR của entity có test, tên chứa mã: FR-019/020/021 chưa có (lỗi #2).

## Kết luận

**APPROVE**: giữ nguyên kết luận cổng T112 của Vòng 2. Code không đổi; test tự chạy lại vẫn xanh (BE 158/158, FE 15/15, coverage 98.12%). Còn 3 lỗi Minor. Nên xoá `library-management-be/.probe` (lỗi #1) và quyết định cách xử lý lỗi #2 trước khi sang QA (T113).

---

# Review — loan (Vòng 4)

**Vòng**: 4 (CR 2026-12-09 bỏ phân trang, phần Phiếu mượn; cổng T148) | **Ngày**: 2026-12-09 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng, mở bằng `.claude/settings.reviewer.json`. Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.` (không tạo được tệp) → cấu hình đúng.
- `git status`: chỉ có `docs/Kịch_bản_và_câu_hỏi_video.md` chưa theo dõi (không thuộc code).
- Đối chiếu mọi thay đổi ở tệp Phiếu mượn từ commit review vòng 3 (`6cdeabc`) tới HEAD (`5af7a76`):

  | Commit | Task | Tệp Phiếu mượn | Thay đổi |
  |--------|------|----------------|----------|
  | `0359315` → `a9f241d` | CR tên test (Review vòng 2–3, Minor) | `specs/dd/loan.md` §7, `tests/Library.Tests/Loans/LoanServiceTests.cs` | Đổi tên 7 test `BR0x_…` → `BR02_FR019_…`, `BR01_FR020_…`, `BR03_FR021_…`; DD duyệt trước, test đổi sau |
  | `0150c2c` | T116 (polish) | `features/loans/LoanForm.tsx` | Mục trống của 2 ô chọn hiện `MESSAGES.loading` khi đang tải danh sách |
  | `3e005df` → `fc5f9ef` | T143 (CR bỏ phân trang) | `specs/dd/loan.md` §5, `features/loans/LoanListPage.tsx` | Bỏ `Pagination`, state `page`, `pageRows`; tab đổi trạng thái gọi thẳng `setStatus` |
  | `fc5f9ef` | (theo T140 của Sách) | `features/loans/LoanForm.test.tsx` | Fixture `BookDto` thêm `publishedYear` vì kiểu đổi |

  BE Phiếu mượn (`LoanService`, `LoanRepository`, `LoansController`, `LoanDtos`, `Domain/LoanStatus`) **không đổi** kể từ vòng 3. Ngoài tên test, logic test cũng không đổi.
- Căn cứ:
  - `specs/principles.md`
  - `specs/dd/loan.md` (Approved, updated 2026-12-09: chỉ §5 dòng `LoanListPage.tsx`; §7 updated 2026-12-02)
  - `specs/architecture.md` §5.2, bảng màn hình `/loans` ("không phân trang"), §11 (quyết định 2026-12-09)
  - `specs/tasks.md` T143, T116
  - Nhật ký: dòng 40–42 (dọn `.probe`, CR tên test), cổng tài liệu `3e005df`

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-loan/` (cd `library-management-be`) | `Passed! - Failed: 0, Passed: 183, Skipped: 0, Total: 183`; `Library.Api` Line **97.73%**, Branch 89.49%, Method 100%. Báo cáo coverage xuất ra thư mục tạm |
| `dotnet test --no-build --filter "FullyQualifiedName~Loans\|FullyQualifiedName~ApiTests.Loans"` | `Passed! - Failed: 0, Passed: 59` |
| `npm test` (Node 22.22.1, cd `library-management-fe`) | `Test Files 7 passed (7)`, `Tests 16 passed (16)`; gồm `LoanForm.test.tsx` (1) và `LoanListPage.test.tsx` (2) |
| `npx tsc -b --noEmit` | Không lỗi |
| `npx oxlint` | exit 0 |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src/` | Không có kết quả |
| `grep -rln "Pagination\|PAGE_SIZE\|pagination" library-management-fe/src/` | Chỉ có `BookListPage.test.tsx` (test của Sách). `LoanListPage.tsx` và test của nó không còn phụ thuộc phân trang |
| `git ls-files library-management-be/.probe`; `grep -n probe .gitignore` | Tệp không còn trong repo; `.gitignore:32` có `.probe` |

## Trạng thái lỗi của vòng 3

| # vòng 3 | Trạng thái | Căn cứ |
|----------|------------|--------|
| 1 — `.probe` bị commit | **Đã xử lý** | `git rm` và thêm vào `.gitignore` (nhật ký dòng 40); `git ls-files` rỗng |
| 2 — FR-019/020/021 chưa có test mang mã FR | **Đã xử lý** | Đi đúng flow: DD §7 duyệt và commit (`0359315`) trước khi đổi tên test (`a9f241d`). 7 tên test trong code khớp từng chữ với DD §7 (dòng 206, 214–217, 230–231). Logic test không đổi |
| 3 — chưa có test API cho `?status=` (tuỳ chọn) | Vẫn mở | `ApiTests.cs` chỉ có `Loans_get_returns_200_list`. Luật lọc vẫn có test ở service (`FR028_filters_by_status`, `FR028_rejects_unknown_status`) và FE (`requests loans with the selected status tab`) |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `features/loans/LoanListPage.test.tsx` | Không có test nào chứng minh màn Phiếu mượn hiện **toàn bộ** dòng khi có hơn 10 phiếu. Test hiện có chỉ kiểm tô đỏ dòng quá hạn và tham số `status` của tab. DD loan §7 không yêu cầu test này, nên đây không phải lỗi so với DD. Phần bỏ phân trang chỉ được chứng minh bằng đọc code | Không bắt sửa. QA (T149) kiểm tay trên trình duyệt: có hơn 10 phiếu thì thấy đủ dòng, không có nút trang; đổi tab không làm mất dòng. Nếu muốn có test tự động thì thêm vào DD loan §7 qua `/change-request` trước |
| 2 | Minor (tuỳ chọn, mở từ vòng 2) | `tests/Library.Tests/Api/ApiTests.cs` | Như lỗi #3 vòng 3: chưa có test API cho `GET /api/loans?status=` | Như vòng 2. Không chặn |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**: BE Phiếu mượn không đổi; 59 test Phiếu mượn vẫn xanh. FE khớp bảng màn hình `/loans` ở architecture §5.2: có tab trạng thái, cột `StatusBadge`, dòng quá hạn tô nổi bật, nút "Trả sách", "không phân trang".
- [x] **Thứ tự kiểm tra luật khớp DD**: code service không đổi. Các test thứ tự (`FR017_…_checked_before_…`, `FR018_checked_before_BR03`, `BR03_FR021_checked_before_BR01`, `BR01_FR020_checked_before_FR022`) vẫn xanh sau khi đổi tên.
- [x] **Không sửa ngoài phạm vi**
  - `LoanListPage.tsx` chỉ bỏ phân trang, đúng DD loan §5 và T143.
  - Thay `onChange` của `Tabs` bằng `setStatus` là hệ quả trực tiếp của việc bỏ `setPage(1)`. Hành vi lọc theo tab giữ nguyên: test FR-028 vẫn xanh, `tsc` không báo lỗi kiểu.
  - `LoanForm.tsx` (T116) chỉ đổi chữ của mục trống khi đang tải. Giá trị vẫn là `""`, nên không gửi gì khác lên API và không đụng luật.
  - `LoanForm.test.tsx` thêm `publishedYear` vào fixture. Tệp này nằm ngoài DD §6 của Sách; đã báo ở Review Sách vòng 2, lỗi #2, không tính lại ở đây.
  - `LoanServiceTests.cs` chỉ đổi tên test theo DD §7 đã duyệt.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**: `grep` toàn `src/` không có kết quả. `todayIso()` ở FE chỉ để điền sẵn ô ngày (DD §5), không đổi.
- [x] **Mỗi BR/FR của entity có test, tên chứa mã**
  - Mọi luật đều có test mang mã: FR-017..FR-018, BR-02/FR-019, BR-01/FR-020, BR-03/FR-021, FR-022..FR-026, FR-028, FR-031.
  - Lỗi tên test FR-019/020/021 của vòng 2–3 đã đóng.
  - FR-027 (tính trạng thái) và FR-029 (tô đỏ) được phủ ở `LoanStatus` và FE như vòng 2 đã ghi.
- [x] **Không có tính năng ngoài phạm vi**: không thêm phân trang phía server, gia hạn hay tiền phạt.

## Kết luận

**APPROVE** cho phần Phiếu mượn của CR 2026-12-09 (cổng T148, cùng với Thành viên). Không có Blocker/Major.
- Test tôi tự chạy đều xanh: BE 183/183 (59 test Phiếu mượn), coverage line 97.73% (≥ 80%); FE 16/16. Typecheck và lint sạch.
- `LoanListPage.tsx` bỏ phân trang đúng DD loan §5 và architecture §5.2; tab trạng thái vẫn chạy đúng.
- Hai lỗi Minor còn mở của vòng 3 (`.probe`, tên test FR-019/020/021) đã được xử lý đúng flow.

Đề nghị cho QA (T149):
- Kiểm tay màn Phiếu mượn hiện đủ dòng khi có hơn 10 phiếu, kể cả khi đổi tab (lỗi #1).
- `specs/ut/loan.md` đã dùng tên test mới (`BR0x_FR0xx_…`); QA chỉ cần cập nhật số test và coverage.

