# UT — Thành viên (Member)

**Ngày**: 2026-12-02 | **Cổng**: T084 (QA) | **Kết luận**: PASS — đủ test cho 8/8 kịch bản US2, coverage backend 97.67% line (≥ 80%)
**Căn cứ**: `specs/product.md` US2 (AC 1–8), FR-010..FR-016, BR-04, FR-030, OQ-03; `specs/dd/member.md` (Approved) §7; `specs/review/member.md` vòng 1 — **APPROVE**

## 1. Lệnh đã chạy

| # | Lệnh | Kết quả (rút gọn) |
|---|------|-------------------|
| 1 | `docker info` | Docker đang chạy (Testcontainers cần) |
| 2 | `cd library-management-be && dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line` | `Passed! - Failed: 0, Passed: 103, Skipped: 0, Total: 103`; coverlet: `Library.Api` Line **97.67%**, Branch 88.23%, Method 98.8%; ngưỡng 80% không bị vượt (lệnh không thất bại) |
| 3 | `dotnet tool restore && dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"` | Ghi đè `specs/ut/coverage/index.html` + `Summary.txt` (báo cáo chung toàn backend): Line 96.5% (946/980), Branch 86.8% (238/274), Method 98.9% (180/182) |
| 4 | `dotnet test --list-tests` | Test case của Thành viên: **40** ở `Members.MemberServiceTests` (23 phương thức, có Theory) + **6** ở `Api.ApiTests.Members_*` |
| 5 | `cd library-management-fe && nvm use 22 && npx vitest run --reporter=verbose` | Node v22.22.1; `Test Files 6 passed (6)`, `Tests 12 passed (12)`; trong đó 1 test `MemberForm` |

Coverlet (97.67%) và ReportGenerator (96.5%) lệch nhau vì cách đếm dòng khác nhau trên cùng tệp `coverage.cobertura.xml`; ngưỡng 80% do coverlet ép buộc (architecture §8).

## 2. Ma trận kịch bản chấp nhận ↔ test

Tên test BE thuộc `Library.Tests.Members.MemberServiceTests` (trừ khi ghi `ApiTests`). Mọi test dưới đây **pass** ở lệnh #2 và #5.

| AC | Kịch bản (product.md US2) | Test | Kết quả |
|----|---------------------------|------|---------|
| US2-1 | Danh sách hiện mã, họ tên, email, ngày đăng ký, số sách chưa trả | `FR010_lists_members_with_active_loan_count` (đủ 5 trường; 2 phiếu chưa trả + 1 đã trả → 2; sắp theo mã; bỏ người đã xoá); `ApiTests.Members_list_and_next_code_return_200` | ✅ (phần giao diện: xem §4) |
| US2-2 | Tìm "văn an" hoặc "an.nguyen" ra "Nguyễn Văn An" | `FR011_search_matches_full_name_case_insensitive` ("  văn an "), `FR011_search_matches_email_partial` (×2: "an.nguyen", "AN.NGUYEN") | ✅ |
| US2-3 | Thành viên cuối `M0012` → ô mã điền sẵn `M0013`, sửa được | `FR012_next_code_follows_max_code_including_deleted` (M0012 đã xoá → M0013), `FR012_accepts_code_other_than_suggested` (nhập M0050); FE `MemberForm` (ô mã hiện `M0007` từ `next-code`) | ✅ |
| US2-4 | Thêm hợp lệ → ngày đăng ký hôm nay, số sách chưa trả 0 | `FR012_registered_date_is_today` (`FakeClock` 2026-12-01; đọc lại bằng đồng hồ +5 ngày vẫn 2026-12-01; giá trị đã cắt khoảng trắng); `ApiTests.Members_post_returns_201_with_api_response` (`registeredDate` dạng `yyyy-MM-dd`, `activeLoanCount = 0`) | ✅ |
| US2-5 | Email đã thuộc thành viên khác → từ chối khi thêm hoặc sửa | Thêm: `FR013_rejects_duplicate_email_case_insensitive` (thông báo có email chữ thường); sửa: `FR014_rejects_email_of_other_member`; `ApiTests.Members_post_duplicate_email_returns_409` (`error.field = email`); FE `MemberForm` (lỗi dưới ô Email, dialog không đóng) | ✅ |
| US2-6 | Email sai định dạng, mã sai định dạng hoặc đã dùng → từ chối | `FR013_rejects_invalid_email_format` (×6), `FR012_rejects_invalid_code_format` (×5: `M12`, `m0001`, `B0001`, `M00012`, `M００01`), `FR012_rejects_duplicate_code_including_deleted` (×2: đang có / đã xoá); `ApiTests.Members_post_invalid_email_returns_400_with_field` | ✅ |
| US2-7 | Thành viên còn phiếu chưa trả → không xoá được (BR-04) | `BR04_FR015_rejects_delete_member_with_active_loan` (mã lỗi, thông báo, `IsDeleted` vẫn `false`) | ✅ |
| US2-8 | Không còn phiếu chưa trả → xoá: biến mất khỏi danh sách và lựa chọn khi lập phiếu, phiếu đã trả vẫn đủ họ tên | `FR016_soft_deleted_member_hidden_but_kept_on_loans` (mất khỏi `SearchAsync`, `GetByCode` → `MEMBER_NOT_FOUND`, dòng `Member` còn với `IsDeleted = true`, 2 phiếu cũ vẫn đọc được họ tên); `FR016_delete_twice_not_found`; `ApiTests.Members_put_and_delete_return_200` (GET sau xoá → 404) | ✅ (lựa chọn khi lập phiếu: xem §4) |

## 3. Ma trận FR/BR ↔ test

| Mã | Số test case | Test | Kết quả |
|----|--------------|------|---------|
| FR-010 | 1 | `FR010_lists_members_with_active_loan_count` | ✅ |
| FR-011 | 4 phương thức (5 case) | `FR011_search_matches_full_name_case_insensitive`, `FR011_search_matches_email_partial` (×2), `FR011_search_treats_wildcards_literally`, `FR011_search_hides_deleted_members` | ✅ |
| FR-012 | 5 phương thức (10 case) | `FR012_next_code_follows_max_code_including_deleted`, `FR012_registered_date_is_today`, `FR012_accepts_code_other_than_suggested`, `FR012_rejects_invalid_code_format` (×5), `FR012_rejects_duplicate_code_including_deleted` (×2) | ✅ |
| FR-013 | 8 phương thức (16 case) | `FR013_rejects_missing_required_fields` (×3 trường, mỗi trường thử `null`/`""`/khoảng trắng), `FR013_rejects_too_long_fields` (×2), `FR013_accepts_boundary_lengths` (100 / 254 ký tự), `FR013_rejects_invalid_email_format` (×6), `FR013_stores_email_lowercase`, `FR013_rejects_duplicate_email_case_insensitive`, `FR013_allows_email_of_deleted_member` (OQ-03), `FR013_reports_first_error_in_field_order`; FE `MemberForm` (FR-013) | ✅ |
| FR-014 | 5 | `FR014_updates_name_and_email_but_not_code_or_date`, `FR014_rejects_email_of_other_member`, `FR014_keeps_own_email`, `FR014_update_unknown_or_deleted_member_not_found`, `FR014_update_validates_fields` | ✅ |
| FR-015 / BR-04 | 1 | `BR04_FR015_rejects_delete_member_with_active_loan` — FR-015 là BR-04 áp cho thành viên; tên mang cả hai mã như `BR04_FR008_…` của Sách | ✅ |
| FR-016 | 2 | `FR016_soft_deleted_member_hidden_but_kept_on_loans`, `FR016_delete_twice_not_found` | ✅ |
| FR-030 (phần Thành viên) | 5 BE + 1 FE | `ApiTests.Members_get_unknown_returns_404_member_not_found`, `Members_post_duplicate_email_returns_409`, `Members_post_invalid_email_returns_400_with_field`, `Members_put_and_delete_return_200`, `Members_post_returns_201_with_api_response`; FE `MemberForm` (thông báo backend hiện dưới ô nhập) | ✅ |
| FR-032 (phần Thành viên) | 2 | `FR012_registered_date_is_today`, `FR014_updates_name_and_email_but_not_code_or_date` (đổi `FakeClock` sang ngày khác, `RegisteredDate` không đổi) | ✅ |

Đối chiếu DD §7: cả 23 test service và 6 test API mà DD liệt kê đều có, cùng tên. Ngoài DD có thêm: `FR011_search_hides_deleted_members`, `FR013_accepts_boundary_lengths`, `FR014_update_validates_fields`, và case `M００01` (chữ số toàn chiều rộng) trong `FR012_rejects_invalid_code_format`. Test Sách vẫn xanh sau khi `EscapeLike` chuyển lên `BaseRepository` (`FR002_search_treats_wildcards_literally`).

## 4. Thiếu test

Không có kịch bản nào thiếu test ở **backend**. Các điểm dưới đây là hành vi **giao diện** hoặc thuộc phase sau, chưa có test tự động. Đây là **khuyến nghị, không chặn cổng** (BD §8 chỉ yêu cầu test FE cho vài thành phần chính):

| # | Kịch bản | Chưa được test tự động | Đề nghị |
|---|----------|------------------------|---------|
| 1 | US2-1 | `MemberListPage` hiện dòng thành viên đủ 5 cột | Kiểm bằng tay ở nghiệm thu (T085) |
| 2 | FR-014 | Ô mã `disabled` khi sửa trong `MemberForm` | Kiểm bằng tay ở T085 (backend đã bỏ qua `code` trong body: `ApiTests.Members_put_and_delete_return_200` gửi `M0000`, mã vẫn là M0905) |
| 3 | US2-8 | "biến mất khỏi lựa chọn khi lập phiếu" | Dialog Lập phiếu chưa có (Phase 5); lựa chọn sẽ dùng `GET /api/members`, đã chứng minh bỏ người đã xoá. Kiểm lại ở QA Phiếu mượn (T113) |
| 4 | FR-013 | Regex email nhận `an@.example.com`, `an@example..com`, `an@example.com.` (Review Minor #1) | Code đúng DD; nếu muốn chặt hơn thì đi qua `/change-request` sửa DD §2 rồi thêm 3 case vào `FR013_rejects_invalid_email_format` |

## 5. Coverage

| Nguồn | Line | Branch | Method |
|-------|------|--------|--------|
| coverlet (ép ngưỡng) | **97.67%** | 88.23% | 98.8% |
| ReportGenerator (`specs/ut/coverage/index.html`) | 96.5% (946/980) | 86.8% (238/274) | 98.9% (180/182) |

Các lớp của Thành viên đều đạt **100% line**: `MembersController`, `MemberService`, `MemberRepository`, `MemberDto`, `CreateMemberRequest`, `UpdateMemberRequest`, `Member`, cùng `SeedData`, `BaseRepository<T>`, `BookRepository` (đã sửa trong phase này). Phần chưa phủ đủ nằm ngoài entity này:
- `Domain.Loan` 71.4%: thuộc tính điều hướng sẽ được dùng ở Phase 5.
- Mã sinh ra cho regex (`System.Text.RegularExpressions.Generated`).

Không hạ ngưỡng, không loại trừ tệp nào khỏi coverage.

## 6. Kết luận

**PASS.** 8/8 kịch bản US2 và mọi FR-010..FR-016, BR-04 đều có test chứa mã, và test pass khi chạy thật. Backend 103/103 (46 test case của Thành viên), frontend 12/12. Coverage line 97.67%, trên ngưỡng 80%.

Chuyển sang **T085 — Nghiệm thu**. Khi chạy checkpoint, người điều phối kiểm thêm bằng tay 2 điểm giao diện ở §4 (#1, #2).
