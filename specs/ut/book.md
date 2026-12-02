# UT — Sách (Book)

**Ngày**: 2026-12-02 | **Cổng**: T066 (QA) | **Kết luận**: PASS — đủ test cho 10/10 kịch bản US1, coverage backend 98.89% line (≥ 80%)
**Căn cứ**: `specs/product.md` US1 (AC 1–10), FR-001..FR-009, BR-04, FR-030; `specs/dd/book.md` (Approved) §7; `specs/review/book.md` vòng 1 — **APPROVE**

## 1. Lệnh đã chạy

| # | Lệnh | Kết quả (rút gọn) |
|---|------|-------------------|
| 1 | `docker info` | Docker đang chạy (Testcontainers cần) |
| 2 | `cd library-management-be && dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line` | `Passed! - Failed: 0, Passed: 57, Skipped: 0, Total: 57`; coverlet: `Library.Api` Line **98.89%**, Branch 90%, Method 98.24%; ngưỡng 80% không bị vượt (lệnh không thất bại) |
| 3 | `dotnet tool restore && dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"` | Xuất `specs/ut/coverage/index.html` + `Summary.txt`: Line 98.4% (494/502), Branch 89.5% (86/96), Method 98.3% (116/118) |
| 4 | `dotnet test --list-tests` | Test case của Sách: **40** ở `Books.BookServiceTests` (25 phương thức, có Theory) + **7** ở `Api.ApiTests.Books_*`; ngoài ra 4 ở `Books.CodeGeneratorTests` (Phase 2) |
| 5 | `cd library-management-fe && nvm use 22 && npx vitest run --reporter=verbose` | Node v22.22.1; `Test Files 5 passed (5)`, `Tests 11 passed (11)`; trong đó 2 test `BookListPage` |

Ghi chú môi trường: `dotnet test` cần Docker đang chạy; `npm test` cần Node ≥ 20 (máy mặc định Node 16 thì Vitest không khởi động — Reviewer đã gặp).

Coverlet (98.89%) và ReportGenerator (98.4%) lệch nhau vì cách đếm dòng khác nhau trên cùng tệp `coverage.cobertura.xml`; ngưỡng 80% do coverlet ép buộc (architecture §8).

## 2. Ma trận kịch bản chấp nhận ↔ test

Tên test BE thuộc `Library.Tests.Books.BookServiceTests` (trừ khi ghi `ApiTests`). Mọi test dưới đây **pass** ở lệnh #2 và #5.

| AC | Kịch bản (product.md US1) | Test | Kết quả |
|----|---------------------------|------|---------|
| US1-1 | Danh sách hiện mã, tên, tác giả, thể loại, số lượng, số còn lại | `FR001_lists_books_with_available` (đủ 6 trường; SL 5, 2 phiếu chưa trả + 1 đã trả → còn 3; sắp theo mã); FE `BookListPage › shows a row per book with code, title and available copies (FR-001)` | ✅ |
| US1-2 | Tìm "dế mèn" hoặc "tô hoài" ra "Dế Mèn phiêu lưu ký" | `FR002_search_matches_title_case_insensitive`, `FR002_search_matches_author_case_insensitive` | ✅ |
| US1-3 | Lọc một thể loại chỉ ra sách thể loại đó | `FR003_filters_by_category`, `FR003_combines_search_and_category`, `FR003_categories_distinct_sorted_without_deleted` | ✅ |
| US1-4 | Sách cuối `B0007` → ô mã điền sẵn `B0008`, sửa được | `FR004_next_code_follows_max_code` (B0007 → B0008), `FR004_next_code_counts_deleted_books`, `FR004_accepts_code_other_than_suggested` (nhập B0050 thay mã gợi ý); `ApiTests.Books_list_next_code_and_categories_return_200` | ✅ (phần giao diện: xem §4) |
| US1-5 | Thêm hợp lệ → xuất hiện với số còn lại = số lượng | `FR004_creates_book_with_available_equal_quantity` (đọc lại từ DB, giá trị đã cắt khoảng trắng); `ApiTests.Books_post_returns_201_with_api_response` | ✅ |
| US1-6 | Mã sai định dạng hoặc đã dùng → từ chối, có mã lỗi + thông báo tiếng Việt | `FR004_rejects_invalid_code_format` (5 case: `B12`, `b0001`, `X0001`, `B00012`, `B００01`), `FR004_rejects_duplicate_code` (assert thông báo "Mã sách B0001 đã được sử dụng."), `FR004_rejects_code_of_deleted_book`; `ApiTests.Books_post_duplicate_returns_409` (`error.code`, `error.field = code`) | ✅ |
| US1-7 | Form sửa: mã không sửa được | `FR006_updates_fields_but_not_code`; `ApiTests.Books_put_and_delete_return_200` (body gửi `code = B0000`, mã vẫn là B0904) | ✅ (phần giao diện: xem §4) |
| US1-8 | SL 5, 3 cuốn đang mượn, sửa thành 2 → từ chối | `FR007_rejects_quantity_below_active_loans` (đúng số liệu 5/3/2; thông báo có "(3)"); biên: `FR007_allows_quantity_equal_active_loans` | ✅ |
| US1-9 | Sách còn phiếu chưa trả → không xoá được (BR-04) | `BR04_rejects_delete_book_with_active_loan` (mã lỗi, thông báo, `IsDeleted` vẫn `false`) | ✅ |
| US1-10 | Không còn phiếu chưa trả → xoá: biến mất khỏi danh sách và lựa chọn khi lập phiếu, phiếu đã trả vẫn đủ tên sách | `FR009_soft_deleted_book_hidden_but_kept_on_loans` (mất khỏi `SearchAsync`, `GetByCode` → `BOOK_NOT_FOUND`, dòng `Book` còn với `IsDeleted = true`, 2 phiếu cũ vẫn đọc được tên); `FR009_delete_twice_not_found`; `ApiTests.Books_put_and_delete_return_200` (GET sau xoá → 404) | ✅ (lựa chọn khi lập phiếu: xem §4) |

## 3. Ma trận FR/BR ↔ test

| Mã | Số test case | Test | Kết quả |
|----|--------------|------|---------|
| FR-001 | 1 BE + 1 FE | `FR001_lists_books_with_available`; FE `BookListPage` (FR-001) | ✅ |
| FR-002 | 4 | `FR002_search_matches_title_case_insensitive`, `FR002_search_matches_author_case_insensitive`, `FR002_search_treats_wildcards_literally`, `FR002_search_hides_deleted_books` | ✅ |
| FR-003 | 3 | `FR003_filters_by_category`, `FR003_combines_search_and_category`, `FR003_categories_distinct_sorted_without_deleted` | ✅ |
| FR-004 | 7 phương thức (11 case) | `FR004_next_code_follows_max_code`, `FR004_next_code_counts_deleted_books`, `FR004_creates_book_with_available_equal_quantity`, `FR004_accepts_code_other_than_suggested`, `FR004_rejects_invalid_code_format` (×5), `FR004_rejects_duplicate_code`, `FR004_rejects_code_of_deleted_book`; thêm `CodeGeneratorTests.FR004_*` (3, Phase 2) | ✅ |
| FR-005 | 5 phương thức (13 case) | `FR005_rejects_missing_required_fields` (×5 trường, mỗi trường thử `null`/`""`/khoảng trắng), `FR005_rejects_quantity_out_of_range` (×3: 0, −1, 10000), `FR005_rejects_too_long_fields` (×3), `FR005_accepts_boundary_lengths_and_quantity`, `FR005_reports_first_error_in_field_order`; `ApiTests.Books_post_invalid_returns_400_with_field` | ✅ |
| FR-006 | 3 | `FR006_updates_fields_but_not_code`, `FR006_update_unknown_or_deleted_book_not_found`, `FR006_update_validates_fields` | ✅ |
| FR-007 | 2 | `FR007_rejects_quantity_below_active_loans`, `FR007_allows_quantity_equal_active_loans` | ✅ |
| FR-008 / BR-04 | 1 | `BR04_rejects_delete_book_with_active_loan` — FR-008 chính là BR-04 áp cho sách (product.md: "FR-008 (US1, BR-04)"). Không có test mang mã `FR008` trong tên (Review #3, Minor) | ✅ (ghi chú tên) |
| FR-009 | 2 | `FR009_soft_deleted_book_hidden_but_kept_on_loans`, `FR009_delete_twice_not_found` | ✅ |
| FR-030 (phần Sách) | 5 BE + 1 FE | `ApiTests.Books_get_unknown_returns_404_book_not_found`, `Books_post_duplicate_returns_409`, `Books_post_invalid_returns_400_with_field`, `Books_post_quantity_with_wrong_json_type_returns_INVALID_REQUEST`, `Books_put_and_delete_return_200`; FE `BookListPage › shows ErrorBanner with [CODE] message when the API fails (FR-030)` | ✅ |

Đối chiếu DD §7: cả 25 test service và 6 test API mà DD liệt kê đều có, cùng tên (riêng test API cuối đổi tên thành `Books_list_next_code_and_categories_return_200` và gọi thêm `GET /api/books`). Ngoài DD có thêm: `FR002_search_hides_deleted_books`, `FR005_accepts_boundary_lengths_and_quantity`, `FR006_update_validates_fields`, `Books_post_quantity_with_wrong_json_type_returns_INVALID_REQUEST`, và case `B００01` (chữ số toàn chiều rộng) trong `FR004_rejects_invalid_code_format`.

## 4. Thiếu test

Không có kịch bản nào thiếu test ở **backend**, nơi giữ toàn bộ luật nghiệp vụ (architecture §1, §8). Các điểm dưới đây là hành vi **giao diện** chưa có test tự động. BD §8 chỉ yêu cầu test FE cho vài thành phần chính và không đặt ngưỡng, nên đây là **khuyến nghị, không chặn cổng**:

| # | Kịch bản | Chưa được test tự động | Đề nghị |
|---|----------|------------------------|---------|
| 1 | US1-4 | `BookForm` điền sẵn mã từ `next-code` và cho sửa | Kiểm bằng tay ở nghiệm thu (T067). Nếu muốn tự động: Dev thêm `BookForm.test.tsx` (cần cập nhật DD §6/§7 trước) |
| 2 | US1-6 | Lỗi có `field` hiện dưới đúng ô nhập trong `BookForm` (vd. `BOOK_CODE_DUPLICATE` dưới ô Mã) | Như trên; Phase 4 đã có task tương tự cho thành viên (T081) |
| 3 | US1-7 | Ô mã `disabled` ở chế độ sửa | Kiểm bằng tay ở T067 (backend đã chặn, test `FR006_updates_fields_but_not_code`) |
| 4 | US1-10 | "biến mất khỏi lựa chọn khi lập phiếu" | Dialog Lập phiếu chưa có (Phase 5). Lựa chọn sẽ dùng `GET /api/books`, đã chứng minh bỏ sách đã xoá. Kiểm lại ở QA Phiếu mượn (T113) |

## 5. Coverage

| Nguồn | Line | Branch | Method |
|-------|------|--------|--------|
| coverlet (ép ngưỡng) | **98.89%** | 90% | 98.24% |
| ReportGenerator (`specs/ut/coverage/index.html`) | 98.4% (494/502) | 89.5% (86/96) | 98.3% (116/118) |

Các lớp của Sách đều đạt **100% line**: `BooksController`, `BookService`, `BookRepository`, `SeedData`, `Book`. Phần chưa phủ đủ nằm ngoài entity này:
- `Domain.Loan` 71.4%: thuộc tính điều hướng `Member`/`Book` sẽ được dùng ở Phase 5.
- Mã sinh ra cho regex (`System.Text.RegularExpressions.Generated`) 94%.

Không hạ ngưỡng, không loại trừ tệp nào khỏi coverage.

## 6. Kết luận

**PASS.** 10/10 kịch bản US1 và mọi FR-001..FR-009, BR-04 đều có test chứa mã, và test pass khi chạy thật. Backend 57/57, frontend 11/11. Coverage line 98.89%, trên ngưỡng 80%.

Chuyển sang **T067 — Nghiệm thu**. Khi chạy checkpoint, người điều phối kiểm thêm bằng tay 3 điểm giao diện ở §4 (#1–#3).
