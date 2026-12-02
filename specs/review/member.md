# Review — member

**Vòng**: 1 | **Ngày**: 2026-12-02 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng (`.claude/settings.reviewer.json`). Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.`, không tạo được tệp, nên cấu hình đúng.
- `git status`: sạch. Đối chiếu commit `59bf3aa` (feat: member) với cha `e228be6` (docs: approve member DD). DD được duyệt và commit **trước** code.
- Căn cứ: `specs/principles.md`, `specs/dd/member.md` (Approved), `specs/architecture.md` §3.1, §4 Member, §5.1, §5.3, §7; `specs/product.md` FR-010..FR-016, BR-04, OQ-03..05.
- Tệp trong commit **khớp đúng** DD §6 (cùng `specs/tasks.md`, `specs/logs/journal.md`):
  - BE: `Dtos/MemberDtos.cs`, `Repositories/Interfaces/IMemberRepository.cs`, `Repositories/MemberRepository.cs`, `Repositories/BaseRepository.cs`, `Repositories/BookRepository.cs`, `Services/Interfaces/IMemberService.cs`, `Services/MemberService.cs`, `Controllers/MembersController.cs`, `Data/SeedData.cs`, `Program.cs`.
  - Test: `tests/Library.Tests/Members/MemberServiceTests.cs`, `tests/Library.Tests/Api/ApiTests.cs`.
  - FE: `features/members/membersApi.ts`, `MemberListPage.tsx`, `MemberForm.tsx`, `MemberForm.test.tsx`, `App.tsx`, `constants/messages.ts`.
- Đã đọc thêm: `Data/LibraryDbContext.cs` (index unique email có điều kiện `IsDeleted = false`), `api/types.ts` (`MemberDto` đã có từ Phase 2).

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-member/` (cd `library-management-be`, Docker đang chạy) | `Passed! - Failed: 0, Passed: 103, Skipped: 0, Total: 103`; `Library.Api` Line **97.67%**, Branch 88.23%, Method 98.8% (≥ 80%). Báo cáo coverage ghi vào thư mục tạm, không ghi vào repo |
| `npm test` với Node 22.22.1 (cd `library-management-fe`) | `Tests 12 passed (12)` |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src` | Không có kết quả |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `Services/MemberService.cs:164` (regex email); `specs/dd/member.md` §2 | Regex `^[^@\s]+@[^@\s]+\.[^@\s]+$` khớp đúng từng chữ với DD, nhưng vẫn **nhận** các email như `an@.example.com`, `an@example..com`, `an@example.com.`. Lời văn DD ("dấu `.` không nằm ở đầu/cuối") và regex DD không hoàn toàn trùng nhau. Code làm đúng DD nên đây không phải lỗi code | Không bắt sửa ở vòng này. Nếu muốn chặt hơn, sửa DD §2 qua `/change-request` (vd. mỗi nhãn tên miền không rỗng: `^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$`) và thêm 3 ví dụ trên vào `FR013_rejects_invalid_email_format`. Không thì giữ nguyên và chấp nhận |

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**:
  - 6 route `api/members` đúng §5.1. `next-code` khai báo riêng nên được ưu tiên hơn `{code}`, dùng lại `NextCodeDto` như DD §1.1.
  - `POST` trả `201` (`CreatedAtAction`); `DELETE` trả `200` với `data = null`.
  - `MemberDto` có đủ 5 trường; `registeredDate` ra dạng `yyyy-MM-dd` (đã kiểm trong `Members_post_returns_201_with_api_response`).
  - `CreateMemberRequest` không có `RegisteredDate`; `UpdateMemberRequest` không có `Code`, `RegisteredDate`.
  - Thông báo `MEMBER_*` và `VALIDATION_*` khớp từng chữ với §5.3. Nhãn chữ thường/viết hoa đúng DD §2. `field` là tên trường JSON (`code`, `fullName`, `email`).
- [x] **Thứ tự kiểm tra luật khớp DD**:
  - POST: `code` (rỗng → định dạng) → `fullName` (rỗng → dài) → `email` (rỗng → dài 254 → định dạng) → chữ thường → trùng mã (kể cả đã xoá) → trùng email (chỉ người chưa xoá). Đúng §3.4.
  - PUT: tồn tại → các trường → trùng email (bỏ chính mình) → lưu → đếm phiếu. Đúng §3.5.
  - DELETE: tồn tại → BR-04 → xoá mềm. Đúng §3.6.
  - `FR013_reports_first_error_in_field_order` kiểm cả ba trường hợp: mã trước email; trùng mã trước trùng email; lỗi trường trước lỗi cần đọc CSDL.
- [x] **Không sửa ngoài phạm vi**: tệp trong commit khớp đúng DD §6. Việc chuyển `LikeEscape`/`EscapeLike` lên `BaseRepository` đúng như DD §1.2: `BookRepository` chỉ bỏ bản riêng, test `FR002_search_treats_wildcards_literally` của Sách vẫn xanh. `App.tsx` và `messages.ts` chỉ thêm, không đổi hành vi cũ.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**: grep toàn `src/` không có kết quả. `MemberService` và `SeedData` lấy ngày qua `TimeProvider.GetLocalNow()`. Test dùng `FakeClock.At(...)`. `FR014_updates_name_and_email_but_not_code_or_date` đổi đồng hồ sang ngày khác để chứng minh `RegisteredDate` không đổi.
- [x] **Mỗi BR/FR của entity có test, tên chứa mã**:
  - Có test cho FR-010 (1), FR-011 (4), FR-012 (5), FR-013 (8), FR-014 (5), BR-04 + FR-015 (1, tên `BR04_FR015_…`, áp dụng bài học Review Sách #3), FR-016 (2). Thêm 6 test API và 1 test FE.
  - `tasks.md` T075 đã cập nhật tên test như DD yêu cầu.
  - Mọi test có assert thật: mã lỗi, `field`, thông báo đầy đủ (gồm email chữ thường trong `MEMBER_EMAIL_DUPLICATE`), dữ liệu đọc lại từ DB, `IsDeleted`, họ tên trên phiếu cũ, email của người đã xoá dùng lại được (OQ-03).
- [x] **Không có tính năng ngoài phạm vi**: không có khôi phục, sửa mã/ngày đăng ký hay gửi email.
- [x] **Seed**: 6 thành viên `M0001..M0006` đúng DD §4, `RegisteredDate` tính lùi từ `today`. Bảng `Members` có kiểm tra rỗng riêng, nên DB đã có sách vẫn nhận được thành viên.
- [x] **FE**:
  - `membersApi` đủ 5 endpoint, tag `Members`; `next-code` có `keepUnusedDataFor: 0` và `refetchOnMountOrArgChange`.
  - Bảng có đủ 6 cột, ngày hiển thị đúng chuỗi API trả. Phân trang về trang 1 khi đổi từ khoá. Có trạng thái loading/rỗng/lỗi.
  - Xoá qua `ConfirmDialog` "Xoá thành viên {họ tên}?", lỗi hiện ngay trong dialog.
  - Form để `noValidate` với `type="email"`: mã `disabled` khi sửa và không gửi `code`. Không có ô ngày đăng ký.
  - Test FE chứng minh lỗi `MEMBER_EMAIL_DUPLICATE` hiện dưới ô Email, không hiện `ErrorBanner`, và dialog không đóng.

## Kết luận

**APPROVE**. Không có Blocker/Major. Test BE 103/103 và FE 12/12 xanh khi tôi tự chạy; coverage line 97.67% (≥ 80%). Code khớp BD §5 và DD về API, DTO, mã lỗi, thông báo, thứ tự kiểm tra luật và danh sách tệp. Các bài học từ Review Sách (#1 liệt kê tệp dùng chung trong DD, #3 tên test mang cả mã BR và FR, ghi chú về race ở #4) đã được áp dụng.

Lỗi Minor #1 chỉ là tuỳ chọn làm chặt luật email ở DD, không chặn việc sang QA.
