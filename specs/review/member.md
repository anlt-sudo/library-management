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

---

# Vòng 2 — CR bỏ phân trang (phần Thành viên)

**Vòng**: 2 | **Ngày**: 2026-12-09 | **Kết luận**: APPROVE

## Phạm vi

- Phiên Reviewer riêng, mở bằng `.claude/settings.reviewer.json`. Kiểm tra phiên: Write `library-management-be/.probe` → `File is in a directory that is denied by your permission settings.` (không tạo được tệp) → cấu hình đúng.
- `git status`: chỉ có `docs/Kịch_bản_và_câu_hỏi_video.md` chưa theo dõi (không thuộc code).
- Đối chiếu mọi thay đổi ở tệp Thành viên từ commit review vòng 1 (`d47bb54`) tới HEAD (`60fad40`):
  - `fc5f9ef` (CR 2026-12-09, task T142): `features/members/MemberListPage.tsx` bỏ `Pagination`.
  - `0150c2c` (task polish T116, sau vòng 1): `features/members/MemberForm.tsx` thêm `placeholder` "Đang tải…" cho ô mã khi đang lấy `next-code`.
  - BE Thành viên (`MemberService`, `MemberRepository`, `MembersController`, `MemberDtos`, `MemberServiceTests`) **không đổi** kể từ vòng 1. Từ `fc5f9ef` tới HEAD không có thay đổi code nào.
- Căn cứ:
  - `specs/principles.md`
  - `specs/dd/member.md` (Approved, updated 2026-12-09: chỉ §5 dòng `MemberListPage.tsx`)
  - `specs/architecture.md` §5.2 (không phân trang), §11 (quyết định 2026-12-09 bỏ phân trang)
  - `specs/tasks.md` T142, T116
  - Nhật ký cổng duyệt tài liệu ngày 2026-12-09 (`3e005df`, DD member có trong cổng)
- Tài liệu đã duyệt và commit (`3e005df`) trước commit code (`fc5f9ef`), đúng Principle 1.

## Lệnh đã chạy

| Lệnh | Kết quả |
|------|---------|
| `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line /p:CoverletOutput=<scratchpad>/coverage-member/` (cd `library-management-be`) | `Passed! - Failed: 0, Passed: 183, Skipped: 0, Total: 183`; `Library.Api` Line **97.73%**, Branch 89.49%, Method 100%. Báo cáo coverage xuất ra thư mục tạm |
| `dotnet test --no-build --filter "FullyQualifiedName~Members\|FullyQualifiedName~Api.ApiTests.Members"` | `Passed! - Failed: 0, Passed: 46` — đúng 46 test case Thành viên như QA vòng 1 ghi |
| `npm test` (Node 22.22.1, cd `library-management-fe`) | `Test Files 7 passed (7)`, `Tests 16 passed (16)`; gồm `MemberForm.test.tsx` |
| `npx tsc -b --noEmit` | Không lỗi |
| `npx oxlint` | exit 0 |
| `grep -rnE "DateTime\.(Now\|Today\|UtcNow)" library-management-be/src/` | Không có kết quả |
| `grep -rln "Pagination\|PAGE_SIZE\|pagination" library-management-fe/src/` | Chỉ có `BookListPage.test.tsx` (test "không có nút trang" của Sách). `MemberListPage.tsx` không còn code phân trang |

## Lỗi

| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|
| 1 | Minor | `library-management-fe/src/features/members/` (không có `MemberListPage.test.tsx`) | Không có test tự động nào chứng minh màn Thành viên hiện **toàn bộ** dòng, không có nút trang. Sách có test "hiện đủ 12 dòng". DD member §7 không yêu cầu test này, nên đây không phải lỗi so với DD. QA vòng 1 cũng đã ghi `MemberListPage` không có test tự động (kiểm tay). Việc bỏ phân trang ở đây chỉ được chứng minh bằng đọc code | Không bắt sửa. QA (T149) kiểm tay trên trình duyệt: seed hoặc tạo hơn 10 thành viên, thấy đủ dòng và không có nút trang, rồi ghi vào `specs/ut/member.md`. Nếu muốn có test tự động thì thêm vào DD member §7 qua `/change-request` trước |

Lỗi Minor #1 của vòng 1 (regex email lỏng) vẫn để ngỏ theo quyết định đã ghi nhật ký. CR này không đụng tới luật đó, nên không tính lại.

Không có lỗi Blocker hay Major.

## Kiểm tra theo checklist

- [x] **API/DTO/mã lỗi khớp BD §5**: BE Thành viên không đổi; 46 test Thành viên vẫn xanh. FE khớp architecture §5.2 và bảng màn hình `/members`: đủ 6 cột, "không phân trang", có trạng thái loading / rỗng "Không có thành viên nào" / lỗi.
- [x] **Thứ tự kiểm tra luật khớp DD**: không đổi so với vòng 1 (code service không sửa).
- [x] **Không sửa ngoài phạm vi**
  - `fc5f9ef` chỉ sửa đúng `MemberListPage.tsx` cho phần Thành viên, như DD member §5 và T142 ghi.
  - Thay đổi gồm: bỏ import `Pagination`/`PAGE_SIZE`, bỏ state `pageState` và `pageRows`, bảng render `rows`, bỏ `<Pagination>`. `useState` vẫn dùng cho `dialog`.
  - Không đổi hành vi khác: tìm qua `?q=` có debounce, `ConfirmDialog` xoá, lỗi trong dialog đều giữ nguyên.
  - `placeholder` ở `MemberForm.tsx` (`0150c2c`) thuộc task polish T116, nằm trong phạm vi tệp T116 khai (`FE/features/`). Chỉ là gợi ý hiển thị khi đang tải, không gửi lên API, không đổi giá trị mã, không đụng luật.
- [x] **Không `DateTime.Now`/`Today` trong `Services/` và `Domain/`**: `grep` toàn `src/` không có kết quả.
- [x] **Mỗi BR/FR của entity có test, tên chứa mã**: bộ test Thành viên của vòng 1 vẫn nguyên và xanh: FR-010..FR-016, `BR04_FR015_…` (46 test case BE, 1 test FE). CR này không thêm FR nào cho Thành viên. Về test bỏ phân trang, xem lỗi #1.
- [x] **Không có tính năng ngoài phạm vi**: không thêm sắp xếp, lọc hay phân trang phía server cho Thành viên.

## Kết luận

**APPROVE**. Không có Blocker/Major.
- Test tôi tự chạy đều xanh: BE 183/183 (46 test Thành viên), coverage line 97.73% (≥ 80%); FE 16/16. Typecheck và lint sạch.
- Phần Thành viên của CR chỉ là bỏ phân trang ở `MemberListPage.tsx`. Thay đổi khớp DD member §5 và architecture §5.2, không sửa ngoài phạm vi.
- Tài liệu đã duyệt và commit trước code.

Đề nghị: #1 không chặn. QA (T149) kiểm tay màn Thành viên hiện đủ dòng khi có hơn 10 thành viên, và ghi kết quả vào `specs/ut/member.md`.
