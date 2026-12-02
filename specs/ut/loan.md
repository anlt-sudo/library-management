# UT — Phiếu mượn (Loan)

**Ngày**: 2026-12-02 | **Cổng**: T113 (QA) | **Kết luận**: PASS — đủ test cho 15/15 kịch bản US3 + US4, coverage backend 98.12% line (≥ 80%)
**Căn cứ**: `specs/product.md` US3 (AC 1–10), US4 (AC 1–5), FR-017..FR-029, FR-031, FR-032, BR-01..BR-03; `specs/dd/loan.md` (Approved, gồm CR đổi tên test `0359315`) §7; `specs/review/loan.md` Vòng 2 — **APPROVE** (cổng T112), Vòng 3 giữ nguyên

## 1. Lệnh đã chạy

| # | Lệnh | Kết quả (rút gọn) |
|---|------|-------------------|
| 1 | `docker info`; `docker compose ps` | Docker đang chạy; `api`, `db` running (cần cho Testcontainers và lệnh #6) |
| 2 | `cd library-management-be && dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line` | `Passed! - Failed: 0, Passed: 158, Skipped: 0, Total: 158`; coverlet: `Library.Api` Line **98.12%**, Branch 90%, Method 100%; ngưỡng 80% không bị vượt (lệnh không thất bại) |
| 3 | `dotnet tool restore && dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"` | Ghi đè `specs/ut/coverage/index.html` + `Summary.txt` (báo cáo chung toàn backend): Line 97% (1130/1164), Branch 88.2% (286/324), Method 100% (213/213) |
| 4 | `dotnet test --no-build --list-tests` | Test case của Phiếu mượn: **43** ở `Loans.LoanServiceTests` (32 phương thức, có Theory) + **4** ở `Loans.LoanStatusTests` (3 phương thức) + **8** ở `Api.ApiTests.Loans_*` = **55** |
| 5 | `cd library-management-fe && nvm use 22 && npx vitest run --reporter=verbose` | Node v22.22.1; `Test Files 8 passed (8)`, `Tests 15 passed (15)`; trong đó 3 test Phiếu mượn (`LoanForm` ×1, `LoanListPage` ×2) |
| 6 | `curl "http://localhost:5080/api/loans[?status=…]"` trên DB dev (seed + dữ liệu thử tay) | Không lọc: 11 phiếu (Returned 6, Borrowing 4, Overdue 1); `Borrowing` → 4 (chỉ Borrowing); `Overdue` → 1; `Returned` → 6; 4 + 1 + 6 = 11, không phiếu nào thuộc hai trạng thái; `status=Late` → `INVALID_REQUEST` |
| 7 | `curl /api/books/B0012`, `curl /api/members/M0009` (đã xoá mềm) | `BOOK_NOT_FOUND`, `MEMBER_NOT_FOUND`; nhưng `GET /api/loans` vẫn trả L0002 (sách B0012 "Truyện Kiều") và L0001 (thành viên M0009 "Đỗ Quang Huy") đủ tên |

Coverlet (98.12%) và ReportGenerator (97%) lệch nhau vì cách đếm dòng khác nhau trên cùng tệp `coverage.cobertura.xml`; ngưỡng 80% do coverlet ép buộc (architecture §8).

## 2. Ma trận kịch bản chấp nhận ↔ test

Tên test BE thuộc `Library.Tests.Loans.LoanServiceTests` (trừ khi ghi `LoanStatusTests` hoặc `ApiTests`). Mọi test dưới đây **pass** ở lệnh #2 và #5.

| AC | Kịch bản (product.md) | Test | Kết quả |
|----|-----------------------|------|---------|
| US3-1 | Lập phiếu ngày 2026-12-01 → hạn 2026-12-15; số còn lại của sách −1, số chưa trả của thành viên +1 | `BR02_FR019_due_date_is_loan_date_plus_14` (×2: 2026-12-01 → 12-15; 2026-11-20 → 12-04), `FR017_creates_loan_and_updates_counts`, `FR017_generates_next_loan_code`; `ApiTests.Loans_post_returns_201_with_due_date_and_string_status` | ✅ |
| US3-2 | Không chọn ngày mượn → hôm nay | `FR017_default_loan_date_is_today` | ✅ |
| US3-3 | Ngày mượn sau hôm nay → từ chối | `FR018_rejects_future_loan_date`; `ApiTests.Loans_post_future_date_returns_400_with_field`; lùi ngày vẫn được (OQ-02): `FR018_allows_past_loan_date_even_if_already_overdue` | ✅ |
| US3-4 | Đã có 3 phiếu chưa trả → phiếu thứ 4 bị từ chối (BR-01) | `BR01_FR020_rejects_fourth_loan`, `BR01_FR020_returned_loans_do_not_count`; `ApiTests.Loans_post_fourth_loan_returns_409_limit_reached`; FE `LoanForm` (`[LOAN_LIMIT_REACHED] …` trong dialog, dialog không đóng) | ✅ |
| US3-5 | Có ≥ 1 phiếu quá hạn → từ chối (BR-03) | `BR03_FR021_rejects_when_member_has_overdue`, `BR03_FR021_due_today_or_returned_late_does_not_block` (biên: hạn đúng hôm nay, đã trả trễ) | ✅ |
| US3-6 | Sách còn 0 → từ chối | `FR022_rejects_when_no_copy_left` | ✅ |
| US3-7 | Mượn thêm cuốn của cùng sách X → được | `FR023_allows_second_copy_of_same_book` | ✅ |
| US3-8 | Trả với ngày mặc định hôm nay → "Đã trả"; sách +1, thành viên −1 | `FR024_return_defaults_to_today_and_restores_counts`, `FR024_accepts_return_on_loan_date_or_after_due_date`; `ApiTests.Loans_return_without_body_returns_200_then_409` | ✅ |
| US3-9 | Ngày trả trước ngày mượn hoặc sau hôm nay → từ chối | `FR024_rejects_return_date_before_loan_date`, `FR024_rejects_return_date_in_future` | ✅ |
| US3-10 | Trả lần nữa phiếu đã trả → từ chối | `FR025_rejects_return_twice`; `ApiTests.Loans_return_without_body_returns_200_then_409` (lần 2 → 409) | ✅ |
| US4-1 | Mỗi dòng có mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả, trạng thái | `FR026_lists_all_loans_newest_first_with_names`; `ApiTests.Loans_get_returns_200_list`; lệnh #7 (tên của bản ghi đã xoá vẫn hiện) | ✅ (phần giao diện: xem §4) |
| US4-2 | Hôm nay 2026-12-16, hạn 2026-12-15, chưa trả → "Quá hạn", nổi bật | `LoanStatusTests.FR027_overdue_when_today_after_due_date`; FE `LoanListPage` "highlights overdue rows without filtering (FR-029)" | ✅ |
| US4-3 | Hôm nay 2026-12-15, hạn 2026-12-15 → "Đang mượn" | `LoanStatusTests.FR027_borrowing_on_due_date` (×2: 2026-12-01, 2026-12-15) | ✅ |
| US4-4 | Lọc theo một trạng thái → chỉ phiếu trạng thái đó; mỗi phiếu đúng một trạng thái | `FR028_filters_by_status`, `FR028_rejects_unknown_status` (×3: `1`, `Late`, `borrowing`); `LoanStatusTests.FR027_returned_late_is_returned`; FE `LoanListPage` "requests loans with the selected status tab (FR-028)"; lệnh #6 | ✅ |
| US4-5 | Dữ liệu mẫu có ≥ 1 phiếu quá hạn | `FR031_seed_has_overdue_loan` (10 phiếu seed, có `Overdue`); lệnh #6 (DB dev có L0006 Overdue mà không cần lọc) | ✅ |

## 3. Ma trận FR/BR ↔ test

| Mã | Số test case | Test | Kết quả |
|----|--------------|------|---------|
| FR-017 | 10 phương thức (18 case) | `FR017_creates_loan_and_updates_counts`, `FR017_default_loan_date_is_today`, `FR017_generates_next_loan_code`, `FR017_rejects_missing_member_or_book` (×6), `FR017_rejects_unknown_or_deleted_member` (×3: đã xoá, không có, sai hoa thường), `FR017_rejects_unknown_or_deleted_book` (×2), và 4 test thứ tự: `FR017_required_fields_checked_before_existence`, `FR017_required_member_checked_before_book`, `FR017_member_not_found_checked_before_book_not_found`, `FR017_book_not_found_checked_before_FR018` | ✅ |
| FR-018 | 3 | `FR018_rejects_future_loan_date`, `FR018_allows_past_loan_date_even_if_already_overdue`, `FR018_checked_before_BR03`; `ApiTests.Loans_post_future_date_returns_400_with_field` | ✅ |
| FR-019 / BR-02 | 2 | `BR02_FR019_due_date_is_loan_date_plus_14` (×2) | ✅ |
| FR-020 / BR-01 | 3 | `BR01_FR020_rejects_fourth_loan`, `BR01_FR020_returned_loans_do_not_count`, `BR01_FR020_checked_before_FR022`; FE `LoanForm` | ✅ |
| FR-021 / BR-03 | 3 | `BR03_FR021_rejects_when_member_has_overdue`, `BR03_FR021_due_today_or_returned_late_does_not_block`, `BR03_FR021_checked_before_BR01` | ✅ |
| FR-022 | 1 (+1 thứ tự) | `FR022_rejects_when_no_copy_left`; thứ tự: `BR01_FR020_checked_before_FR022` | ✅ |
| FR-023 | 1 | `FR023_allows_second_copy_of_same_book` | ✅ |
| FR-024 | 5 | `FR024_return_defaults_to_today_and_restores_counts`, `FR024_accepts_return_on_loan_date_or_after_due_date`, `FR024_rejects_return_date_before_loan_date`, `FR024_rejects_return_date_in_future`, `FR024_return_unknown_loan_not_found` | ✅ |
| FR-025 | 1 | `FR025_rejects_return_twice` | ✅ |
| FR-026 | 1 | `FR026_lists_all_loans_newest_first_with_names` | ✅ |
| FR-027 | 3 phương thức (4 case) | `LoanStatusTests.FR027_overdue_when_today_after_due_date`, `FR027_borrowing_on_due_date` (×2), `FR027_returned_late_is_returned` | ✅ |
| FR-028 | 2 phương thức (4 case) | `FR028_filters_by_status`, `FR028_rejects_unknown_status` (×3); FE `LoanListPage` (tab → `status`) | ✅ |
| FR-029 | FE 1 | `LoanListPage` "highlights overdue rows without filtering (FR-029)" (lớp `table__row--overdue`) | ✅ |
| FR-030 (phần Phiếu mượn) | 8 BE + 1 FE | `ApiTests.Loans_*`: 201, 200, 400 (`INVALID_REQUEST`, ngày tương lai có `field`), 404 (thành viên có `field`, phiếu không có), 409 (`LOAN_LIMIT_REACHED`, trả hai lần); FE `LoanForm` | ✅ |
| FR-031 | 1 | `FR031_seed_has_overdue_loan` | ✅ |
| FR-032 (phần Phiếu mượn) | mọi test service/status | Test dựng `LoanService` với `FakeClock`, `Loan.StatusOn(today)` nhận ngày truyền vào; vd. `FR017_default_loan_date_is_today`, `FR018_rejects_future_loan_date`, `FR024_rejects_return_date_in_future`, `FR027_*`. `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src` không có kết quả (Review Vòng 2) | ✅ |

Thứ tự kiểm tra luật khi lập phiếu (DD §3.2): bắt buộc → tồn tại → ngày → BR-03 → BR-01 → FR-022. Có đủ 7 test thứ tự: `FR017_required_fields_checked_before_existence`, `FR017_required_member_checked_before_book`, `FR017_member_not_found_checked_before_book_not_found`, `FR017_book_not_found_checked_before_FR018`, `FR018_checked_before_BR03`, `BR03_FR021_checked_before_BR01`, `BR01_FR020_checked_before_FR022`.

Đối chiếu DD §7: mọi test service, status và API mà DD liệt kê đều có, đúng tên sau CR `0359315` / `a9f241d`. Review loan #1 ("FR-019/020/021 không có test mang mã FR") đã xử lý.

## 4. Thiếu test

Không có kịch bản nào thiếu test ở **backend**. Các điểm dưới đây là **khuyến nghị, không chặn cổng**:

| # | Kịch bản | Chưa được test tự động | Đề nghị |
|---|----------|------------------------|---------|
| 1 | FR-028 qua HTTP | Chưa có test API cho `GET /api/loans?status=…` (Review Vòng 2–3, Minor #2/#3) | Đã chứng minh bằng `curl` (lệnh #6). Tuỳ chọn: thêm `ApiTests.Loans_get_filters_by_status` ở Polish |
| 2 | US4-1 | `LoanListPage` hiện đủ 7 cột (mã, thành viên, sách, ngày mượn, hạn trả, ngày trả `—`, trạng thái) | Kiểm bằng tay ở nghiệm thu (T114) |
| 3 | Edge case "đã xoá không có trong lựa chọn" (cả QA Thành viên §4 #3) | `LoanForm` lấy lựa chọn từ `useGetMembersQuery` / `useGetBooksQuery`, tức `GET /api/members`, `GET /api/books`, mà hai API này đã có test bỏ bản ghi đã xoá (`FR016_soft_deleted_member_hidden_but_kept_on_loans`, `FR009_soft_deleted_book_hidden_but_kept_on_loans`). Chưa có test FE riêng | Kiểm bằng tay ở T114: dialog Lập phiếu không có M0009 / B0012 |
| 4 | Test API so ngày với `DateTime.Today` (Review Vòng 1, Minor #2) | Có thể fail nếu chạy qua nửa đêm | Không bắt buộc; tuỳ chọn dùng `FakeClock` trong `WebApplicationFactory` |

## 5. Coverage

| Nguồn | Line | Branch | Method |
|-------|------|--------|--------|
| coverlet (ép ngưỡng) | **98.12%** | 90% | 100% |
| ReportGenerator (`specs/ut/coverage/index.html`) | 97% (1130/1164) | 88.2% (286/324) | 100% (213/213) |

Các lớp của Phiếu mượn đều đạt **100% line**: `LoansController`, `LoanService`, `LoanRepository`, `Loan`, `LoanDto`, `CreateLoanRequest`, `ReturnLoanRequest`. `SeedData` 98%. Phần chưa phủ đủ còn lại chủ yếu là mã sinh ra cho regex (`System.Text.RegularExpressions.Generated`).

Không hạ ngưỡng, không loại trừ tệp nào khỏi coverage.

## 6. Kết luận

**PASS.** 15/15 kịch bản US3 + US4, mọi FR-017..FR-029, FR-031, FR-032 và BR-01..BR-03 đều có test chứa mã, và test pass khi chạy thật. Backend 158/158 (55 test case của Phiếu mượn), frontend 15/15 (3 của Phiếu mượn). Coverage line 98.12%, trên ngưỡng 80%.

Chuyển sang **T114 — Nghiệm thu**. Khi chạy checkpoint, người điều phối kiểm thêm bằng tay 2 điểm giao diện ở §4 (#2, #3).
