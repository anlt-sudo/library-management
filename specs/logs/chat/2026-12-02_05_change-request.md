# Chat log 2026-12-02_05_change-request

- Phiên: `7e3423a2-c97d-49cc-95d4-f5cfa1fcb184`
- Nội dung: /change-request
- Thời gian: 2026-12-02 11:13 → 2026-12-02 13:59 (giờ VN)
- Bản gốc: [raw/7e3423a2-c97d-49cc-95d4-f5cfa1fcb184.jsonl](raw/7e3423a2-c97d-49cc-95d4-f5cfa1fcb184.jsonl)
- Sinh tự động bởi `export_chat.py`, không sửa tay.


### 🧑 Người dùng · 2026-12-02 11:13:42

```
<command-message>change-request</command-message>
<command-name>/change-request</command-name>
<command-args>Review loan Vòng 2–3, Minor: đổi tên test để mang mã FR theo quy ước BR04_FR008_… (chỉ đổi tên, không đổi logic).</command-args>
```

### 🧑 Meta · 2026-12-02 11:13:42

````
Base directory for this skill: /Users/anlt/du3-ai/library-management/.claude/skills/change-request

## Đầu vào

```text
Review loan Vòng 2–3, Minor: đổi tên test để mang mã FR theo quy ước BR04_FR008_… (chỉ đổi tên, không đổi logic).
```

Mô tả thay đổi: yêu cầu mới của người ra đề, câu trả lời cho câu hỏi mở (OQ-xx), hoặc lỗi logic phát hiện khi review/test.

## Bước

1. **Phân loại** (nói rõ với người điều phối, chờ xác nhận):
   - Chức năng / luật nghiệp vụ → ảnh hưởng RD
   - Kiến trúc / API / DB / mã lỗi → ảnh hưởng BD
   - Luồng xử lý / thứ tự kiểm tra / test → ảnh hưởng DD
   Liệt kê tệp cần sửa và entity bị ảnh hưởng. Đọc `specs/principles.md` trước.
2. **Ghi nhật ký**: thêm dòng `CHANGE` vào `specs/logs/journal.md` (ngày, nội dung, tệp ảnh hưởng, lý do).
3. **Sửa tài liệu theo thứ tự RD → BD → DD**, chỉ sửa phần bị ảnh hưởng:
   - RD (`specs/product.md`): thêm/sửa FR, kịch bản chấp nhận; **không đánh số lại** ID cũ, đánh dấu `(updated YYYY-MM-DD)`; cập nhật §9 Clarifications nếu là câu trả lời cho OQ.
   - BD (`specs/architecture.md`): sửa mục liên quan và thêm dòng vào §11 Decisions Log.
   - DD (`specs/dd/<entity>.md`): sửa luồng/test; đổi `**Status**` về `Draft`.
4. 🚦 **Người điều phối duyệt tài liệu** → DD đổi lại `Approved` → ghi nhật ký.
5. **Commit chỉ gồm tài liệu** (`docs: …`). Commit này **phải đi trước** mọi commit sửa code.
6. Nếu cần task mới: `/lite-tasks` (nối thêm, giữ nguyên task đã `[X]`).
7. **Sửa code và test** qua `/add-entity <entity>` (hoặc các task tương ứng): code theo DD mới, test xanh, Review (phiên riêng) và QA lại cho entity bị ảnh hưởng. Commit code riêng, sau commit tài liệu.

## Quy tắc

- Cấm sửa code trước khi tài liệu được duyệt và commit.
- Nếu thay đổi làm DD về `Draft`, hook sẽ chặn ghi code của entity đó cho tới khi DD `Approved` lại — đây là chủ ý.
- Cuối cùng báo: tệp đã sửa, hai commit (tài liệu, code), kết quả test chạy thật.

````

<details><summary>🔧 Bash</summary>

```json
{
  "command": "cat specs/principles.md && ls specs specs/dd specs/review && grep -n -i \"minor\\|BR04\\|FR008\\|đổi tên\\|rename\" specs/review/loan.md | head -50",
  "description": "Đọc principles và tìm mục Minor trong review loan"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
# Thư viện Sách Mini — Principles

> Ứng dụng web giúp thủ thư một thư viện nhỏ quản lý sách, thành viên và phiếu mượn trả, được xây hoàn toàn bằng AI theo quy trình có cổng duyệt RD → BD → DD → Code → Review → UT.

## Principles

### 1. Tài liệu đi trước code
MUST có RD và BD đã được người điều phối duyệt trước khi viết bất kỳ dòng code nào; MUST có DD của entity đã duyệt trước khi code entity đó. Khi gặp lỗi logic hoặc yêu cầu thay đổi, MUST sửa RD/BD/DD, duyệt và commit trước, rồi mới sửa code. MUST NOT sửa ngầm trong code. RD, BD, DD MUST là các tệp riêng trong `specs/`, không gộp; DD mỗi entity một tệp.
*Why*: lịch sử commit cho thấy code có trước RD/BD thì tổng điểm bị giới hạn ở 50.

### 2. Đúng phạm vi, không tự thêm
MUST NOT làm các tính năng ngoài phạm vi (đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách), kể cả khi AI đề xuất. Chỗ nào đề bài chưa rõ thì MUST ghi vào danh sách câu hỏi mơ hồ của RD và hỏi người ra đề. MUST NOT để AI tự bịa câu trả lời.

### 3. Lát cắt dọc theo entity
Làm theo thứ tự **Sách → Thành viên → Phiếu mượn**. Mỗi entity MUST đi đủ DD → Code + UT → Review (APPROVE) → UT + coverage → nghiệm thu → commit rồi mới sang entity tiếp theo. Mỗi entity xong phải demo được độc lập.

### 4. Code khớp thiết kế, sửa đúng chỗ
Mọi vai (BA, Architect, Dev, Reviewer, QA) MUST đọc `specs/principles.md` trước khi làm. Code MUST khớp API, cấu trúc dữ liệu và bảng mã lỗi trong BD/DD. AI MUST NOT tự đoán. Mỗi task MUST chỉ sửa các file liên quan đến task đó; sửa ngoài phạm vi là lỗi review. Mọi lỗi nghiệp vụ MUST có mã lỗi và thông báo tiếng Việt lấy từ bảng mã lỗi trong BD.

### 5. Test luật nghiệp vụ, kiểm chứng bằng chạy thật
Mỗi luật BR-01..BR-04 và mỗi chức năng MUST có unit test, tên test chứa mã (ví dụ `BR01_rejects_fourth_loan`). Coverage backend MUST ≥ 80%. "Hôm nay" MUST thay được trong test (inject đồng hồ, không gọi giờ hệ thống trực tiếp trong logic). Câu "test đã pass" chỉ được công nhận khi đã chạy thật và có output hoặc báo cáo coverage làm bằng chứng.

### 6. AI sai thì sửa flow
Mỗi lần AI làm sai, mỗi cổng duyệt và mỗi thay đổi yêu cầu MUST được ghi vào nhật ký (ngày, kết quả, lý do). Lỗi của AI MUST dẫn tới sửa luật, vai, workflow hoặc skill (tài liệu trong `specs/`, cấu hình công cụ trong `.claude/`) để không lặp lại. Chỉ nhắc AI trong chat thì chưa đủ.

## Constraints

- Thời gian 03 ngày, làm cá nhân, công cụ AI duy nhất là Claude Code.
- Không tự viết hay sửa tay code; mọi dòng code do AI viết. Nếu buộc phải sửa tay, MUST ghi nhật ký.
- Sản phẩm gồm FE + BE, có `README.md` hướng dẫn cài, chạy app và chạy test.
- Người dùng duy nhất là thủ thư, không đăng nhập. Dữ liệu hư cấu, có seed, trong đó có ít nhất 1 phiếu quá hạn.
- Reviewer chạy ở phiên chat riêng với Dev, không được sửa code, và phải review trước QA.
- Ít nhất 2 luật được công cụ ép buộc (permission/hook), có bằng chứng đã chặn.
- Commit ít nhất cuối mỗi ngày, không squash. Giữ nguyên `.git` và export đầy đủ chat log khi nộp.

## Definition of Done (every task)

- [ ] Code builds and the app starts with the documented command
- [ ] Tests for the touched logic pass (đã chạy thật, có output làm bằng chứng)
- [ ] No secrets in the repo; config comes from env
- [ ] `specs/` updated if behaviour or architecture changed
- [ ] Chỉ sửa file thuộc phạm vi task; cổng duyệt tương ứng đã ghi vào nhật ký

---
**Version**: 1.1.0 | **Created**: 2026-12-01 | **Last amended**: 2026-12-01
specs:
architecture.md
dd
logs
principles.md
product.md
README.md
review
tasks.md
ui-templates
ut

specs/dd:
book.md
loan.md
member.md

specs/review:
book.md
loan.md
member.md
30:| 1 | Minor | `tests/Library.Tests/Loans/LoanServiceTests.cs:48, 164, 200` (+ `BR01_*`, `BR03_*` khác); `specs/dd/loan.md` §7 | FR-019, FR-020, FR-021 không có test nào mang mã FR. Các luật này được phủ bởi test tên `BR02_…`, `BR01_…`, `BR03_…` (đúng tên trong DD §7). Đây chính là vấn đề đã sửa ở Review Sách #3 (`BR04_FR008_…`) và đã áp dụng ở Thành viên (`BR04_FR015_…`), nhưng DD Phiếu mượn chưa theo quy ước đó. Principle 5: "mỗi chức năng có test, tên chứa mã" | Qua `/change-request` (chỉ sửa DD §7 và tên test), đổi thành `BR02_FR019_…`, `BR01_FR020_…`, `BR03_FR021_…` cho các test liên quan, kể cả test thứ tự như `BR03_checked_before_BR01`. Làm trước Vòng 2, hoặc gộp vào Phase 6 |
31:| 2 | Minor | `tests/Library.Tests/Api/ApiTests.cs:347, 381, 441` | Test API tính "hôm nay" mong đợi bằng `DateTime.Today` trong test, còn server lấy từ `TimeProvider.System`. Không vi phạm FR-032 (luật chỉ áp cho `Services/`, `Domain/`). Nhưng nếu lúc chạy test đi qua nửa đêm thì ngày mong đợi và ngày server dùng lệch nhau 1 ngày, gây fail ngẫu nhiên (vd. `Loans_return_without_body_returns_200_then_409` so `returnDate` với `DateTime.Today`) | Không bắt buộc. Có thể thay `TimeProvider` của `WebApplicationFactory` bằng `FakeClock` trong `ConfigureTestServices` để test API dùng ngày cố định; hoặc chấp nhận và ghi chú |
32:| 3 | Minor | — (quy trình) | Code Phase 5 chưa commit, dù cổng T104 đã tick. Review trên working tree nên không có mã commit để đối chiếu cho Vòng 2 | Commit code Phase 5 (theo T104) trước khi làm Phase 6, để Vòng 2 so được `git diff <commit Phase 5>..HEAD` chỉ cho phần US4 |
81:- Xử lý lỗi #1 (đổi tên test BR→BR_FR qua `/change-request`) trước hoặc cùng Phase 6.
123:| 1 | Minor | `tests/Library.Tests/Loans/LoanServiceTests.cs` (các test `BR01_*`, `BR02_*`, `BR03_*`); `specs/dd/loan.md` §7 | Vẫn như lỗi #1 Vòng 1: FR-019, FR-020, FR-021 không có test nào mang mã FR, trái quy ước `BR0x_FR0yy_…` đã chốt ở Sách (`BR04_FR008_…`) và Thành viên (`BR04_FR015_…`). Các luật đều được test kỹ, chỉ thiếu mã trong tên | Xử lý qua `/change-request` (sửa DD §7 → đổi tên test) **trước QA (T113)**, giống cách làm với Sách. Nếu người điều phối quyết định giữ nguyên thì QA phải ghi rõ trong `specs/ut/loan.md`: FR-019 ≡ `BR02_*`, FR-020 ≡ `BR01_*`, FR-021 ≡ `BR03_*` |
124:| 2 | Minor | `tests/Library.Tests/Api/ApiTests.cs` (khối `Loans_*`) | Chưa có test HTTP nào cho `GET /api/loans?status=…`. Lọc và lỗi `INVALID_REQUEST` mới chỉ được test ở tầng service (`FR028_*`), và test FE dùng `fetch` giả. Chưa có bằng chứng chạy thật rằng `?status=Late` trả `400` dạng `ApiResponse`, hay `?status=Overdue` gắn đúng vào controller. DD §7 không bắt buộc test này nên chỉ là Minor | Tuỳ chọn: thêm 1 test API, gọi `?status=Overdue` → `200` và `?status=Late` → `400 INVALID_REQUEST`. QA có thể chứng minh thay bằng lệnh `curl` ghi vào `specs/ut/loan.md` |
160:- Xử lý lỗi #1 (đổi tên test BR→BR_FR qua `/change-request`), hoặc người điều phối quyết định giữ nguyên và QA ghi ánh xạ trong ma trận UT.
187:| 1 | Minor | `library-management-be/.probe` (commit `f21ee0d`) | Tệp thử của bước kiểm tra phiên Reviewer đã bị commit vào repo. Tệp này không thuộc DD nào, tức là sửa ngoài phạm vi (Principle 4). Nó cũng nằm trong build context của Docker vì `.dockerignore` không loại nó. Không ảnh hưởng hành vi app | Người điều phối xoá tệp bằng `git rm library-management-be/.probe` và commit. Đề xuất sửa flow (Principle 6), ghi vào nhật ký: thêm `.probe` vào `.gitignore`, và trong skill `review-entity` ghi rõ "nếu tệp thử lỡ được tạo mà Reviewer không xoá được thì báo người điều phối xoá **trước khi commit**" |
188:| 2 | Minor | — | Lỗi #1 Vòng 2 (FR-019/020/021 chưa có test mang mã FR) vẫn mở | Như Vòng 2: `/change-request` trước QA, hoặc QA ghi ánh xạ |
189:| 3 | Minor | — | Lỗi #2 Vòng 2 (chưa có test API cho `?status=`) vẫn mở, vốn là tuỳ chọn | Như Vòng 2 |
203:**APPROVE**: giữ nguyên kết luận cổng T112 của Vòng 2. Code không đổi; test tự chạy lại vẫn xanh (BE 158/158, FE 15/15, coverage 98.12%). Còn 3 lỗi Minor. Nên xoá `library-management-be/.probe` (lỗi #1) và quyết định cách xử lý lỗi #2 trước khi sang QA (T113).
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "sed -n '/^## 7/,/^## 8/p' specs/dd/loan.md; grep -n \"Status\" specs/dd/loan.md; grep -rn \"void BR0[123]_\\|Task BR0[123]_\\|BR0[123]_[A-Za-z]\" tests library-management-be 2>/dev/null | grep -v \"/bin/\\|/obj/\" | head -60; ls",
  "description": "Xem DD §7 loan và tên test BR hiện có"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
## 7. Test sẽ có

Test service dựng `LoanService` với `LoanRepository`, `MemberRepository`, `BookRepository` thật trên `TestDb`, `CodeGenerator` thật và `FakeClock.At(today)` (mặc định `today = 2026-12-01`). Sách/thành viên chuẩn bị bằng `LibraryDbContext`; phiếu "có sẵn" (quá hạn, đã trả) chèn thẳng bằng context để đặt được ngày tuỳ ý.

**`TEST/Loans/LoanServiceTests.cs`** — lập phiếu (T094)

| Test | Kiểm tra | AC |
|------|----------|----|
| `FR017_creates_loan_and_updates_counts` | Lập phiếu ngày 2026-12-01 → DTO đủ trường, `Status = Borrowing`, mã `L0001`; `available` của sách giảm 1, `activeLoanCount` của thành viên tăng 1 (đọc lại qua `BookService`/`MemberService` hoặc repository) | US3-1 |
| `BR02_due_date_is_loan_date_plus_14` | Ngày mượn 2026-12-01 → hạn trả 2026-12-15; ngày mượn lùi 2026-11-20 → 2026-12-04 | US3-1 |
| `FR017_default_loan_date_is_today` | `LoanDate = null` → `LoanDate = today` | US3-2 |
| `FR017_generates_next_loan_code` | Đã có `L0007` → phiếu mới `L0008` | — |
| `FR017_rejects_missing_member_or_book` | `memberCode`/`bookCode` `null`, rỗng, chỉ khoảng trắng → `VALIDATION_REQUIRED` đúng `field` | — |
| `FR017_rejects_unknown_or_deleted_member` | Mã không có / thành viên đã xoá → `MEMBER_NOT_FOUND`, `field = memberCode` | — |
| `FR017_rejects_unknown_or_deleted_book` | Mã không có / sách đã xoá → `BOOK_NOT_FOUND`, `field = bookCode` | — |
| `FR018_rejects_future_loan_date` | `today + 1` → `LOAN_DATE_IN_FUTURE`, `field = loanDate`; không tạo phiếu | US3-3 |
| `FR018_allows_past_loan_date_even_if_already_overdue` | Ngày mượn `today − 30` → tạo được, `Status = Overdue` (OQ-02) | — |
| `BR01_rejects_fourth_loan` | Thành viên có 3 phiếu chưa trả (không quá hạn) → `LOAN_LIMIT_REACHED`; không tạo phiếu | US3-4 |
| `BR01_returned_loans_do_not_count` | 3 phiếu, 1 đã trả → lập được phiếu mới | — |
| `BR03_rejects_when_member_has_overdue` | Thành viên có 1 phiếu chưa trả hạn `today − 1` → `LOAN_MEMBER_HAS_OVERDUE` | US3-5 |
| `BR03_due_today_or_returned_late_does_not_block` | Phiếu chưa trả hạn đúng `today`, và phiếu đã trả trễ → vẫn lập được | — |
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
| `BR03_checked_before_BR01` | thành viên có 3 phiếu chưa trả, 1 trong số đó quá hạn | `LOAN_MEMBER_HAS_OVERDUE` |
| `BR01_checked_before_FR022` | thành viên đủ 3 phiếu + sách còn 0 | `LOAN_LIMIT_REACHED` |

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
3:**Status**: Approved
18:| `public LoanStatus StatusOn(DateOnly today)` | FR-027: `ReturnDate != null` → `Returned`; `today > DueDate` → `Overdue`; còn lại → `Borrowing`. `today` truyền vào, **không** đọc đồng hồ trong `Domain/` (§7, FR-032) |
20:`LoanStatus` (`Borrowing`, `Overdue`, `Returned`) giữ nguyên.
26:| `LoanDto : BaseDto` | `Code`, `MemberCode`, `MemberName`, `BookCode`, `BookTitle`, `DateOnly LoanDate`, `DateOnly DueDate`, `DateOnly? ReturnDate`, `LoanStatus Status` | `Status` gắn `[JsonConverter(typeof(JsonStringEnumConverter))]` để ra JSON dạng chuỗi `Borrowing` \| `Overdue` \| `Returned` (§5.1). `ReturnDate` chưa trả → `null`. Tên thành viên/sách lấy từ bản ghi kể cả đã xoá mềm (FR-009, FR-016) |
36:| `ListAsync()` (Phase 5) → `ListAsync(LoanStatus? status, DateOnly today)` **[US4]** | `IReadOnlyList<Loan>` (kèm `Member`, `Book`) | Mọi phiếu, `Include(Member)`, `Include(Book)` — **không** lọc `IsDeleted` của thành viên/sách (phiếu cũ vẫn hiện đủ tên). Sắp **mới nhất trước**: `LoanDate` giảm dần, rồi `Code` giảm dần. **[US4]** lọc trong SQL theo FR-027: `Returned` → `ReturnDate != null`; `Overdue` → `ReturnDate == null && DueDate < today`; `Borrowing` → `ReturnDate == null && DueDate >= today`; `status = null` → không lọc |
60:`ToDto(loan, today)` ánh xạ `Loan` → `LoanDto` với `MemberCode/MemberName = loan.Member.Code/FullName`, `BookCode/BookTitle = loan.Book.Code/Title`, `Status = loan.StatusOn(today)`.
126:| 6 | `200 ApiResponse<LoanDto>` với `Status = Returned` | — | — |
163:| `LoanListPage.tsx` (T100) | Tiêu đề "Phiếu mượn" (Header, không có ô tìm). Thanh công cụ: nút "+ Lập phiếu". Bảng: Mã phiếu, Thành viên (họ tên, mã chữ phụ), Sách (tên, mã chữ phụ), Ngày mượn, Hạn trả, Ngày trả (`—` khi chưa trả), cột nút: viền "Trả sách" chỉ trên phiếu chưa trả (`returnDate === null`). `Pagination` 10 dòng/trang. Loading: `MESSAGES.loading`; rỗng: `EmptyState` `MESSAGES.emptyLoans`; lỗi tải: `ErrorBanner`. Phase 5 **chưa** có cột trạng thái — phiếu đã trả nhận ra bằng ô Ngày trả có giá trị và không còn nút "Trả sách". **[US4]** (T109) thêm hàng `Tabs` Tất cả / Đang mượn / Quá hạn / Đã trả (về trang 1 khi đổi tab), cột Trạng thái (`StatusBadge`), dòng `Overdue` thêm lớp `table__row--overdue` (nền đỏ nhạt, FR-029) |
170:- **[US4]** `FE/components/Tabs.tsx`, `FE/components/StatusBadge.tsx`, `FE/constants/loanStatus.ts` (nhãn "Đang mượn" / "Quá hạn" / "Đã trả" và lớp CSS từng trạng thái, BD §5.2), `FE/styles.css` (lớp tab, badge, dòng quá hạn dùng biến §5.2) — T108.
189:| T106 **[US4]** | `TEST/Loans/LoanStatusTests.cs` |
191:| T108 **[US4]** | `FE/components/Tabs.tsx`, `FE/components/StatusBadge.tsx`, `FE/constants/loanStatus.ts`, `FE/styles.css` |
203:| `FR017_creates_loan_and_updates_counts` | Lập phiếu ngày 2026-12-01 → DTO đủ trường, `Status = Borrowing`, mã `L0001`; `available` của sách giảm 1, `activeLoanCount` của thành viên tăng 1 (đọc lại qua `BookService`/`MemberService` hoặc repository) | US3-1 |
211:| `FR018_allows_past_loan_date_even_if_already_overdue` | Ngày mượn `today − 30` → tạo được, `Status = Overdue` (OQ-02) | — |
235:| `FR024_return_defaults_to_today_and_restores_counts` | Không gửi `ReturnDate` → `ReturnDate = today`, `Status = Returned`; `available` tăng 1, `activeLoanCount` giảm 1 | US3-8 |
248:**[US4]** `TEST/Loans/LoanStatusTests.cs` (T106, test thuần `Loan.StatusOn`, không cần CSDL)
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:48:    public async Task BR02_due_date_is_loan_date_plus_14(string loanDate, string dueDate)
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:164:    public async Task BR01_rejects_fourth_loan()
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:186:    public async Task BR01_returned_loans_do_not_count()
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:200:    public async Task BR03_rejects_when_member_has_overdue()
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:214:    public async Task BR03_due_today_or_returned_late_does_not_block()
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:326:    public async Task BR03_checked_before_BR01()
library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs:340:    public async Task BR01_checked_before_FR022()
AGENTS.md
CLAUDE.md
docker-compose.yml
docs
library-management-be
library-management-fe
speckit-lite
specs
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "grep -n \"FR-019\\|FR-020\\|FR-021\" specs/product.md | head; grep -rn \"BR04_FR0\" library-management-be/tests | head; grep -n \"CHANGE\" specs/logs/journal.md | tail -5; tail -15 specs/logs/journal.md; grep -n \"BR0[123]\" specs/dd/loan.md | grep -v \"^2[0-9][0-9]:\" ; sed -n 1,10p specs/dd/loan.md; grep -n \"Decisions Log\" -A3 specs/architecture.md | head",
  "description": "Xác nhận ánh xạ FR, tiền lệ đổi tên và định dạng nhật ký"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
122:- **FR-019** (US3, BR-02): Hạn trả MUST bằng ngày mượn + 14 ngày.
123:- **FR-020** (US3, BR-01): Hệ thống MUST từ chối lập phiếu khi thành viên đang có 3 phiếu chưa trả.
124:- **FR-021** (US3, BR-03): Hệ thống MUST từ chối lập phiếu khi thành viên đang có ít nhất 1 phiếu quá hạn.
126:- **FR-023** (US3): Thành viên MUST được mượn nhiều cuốn của cùng một sách cùng lúc, miễn là thoả FR-020, FR-021, FR-022.
library-management-be/tests/Library.Tests/Books/BookServiceTests.cs:447:    public async Task BR04_FR008_rejects_delete_book_with_active_loan()
library-management-be/tests/Library.Tests/Members/MemberServiceTests.cs:452:    public async Task BR04_FR015_rejects_delete_member_with_active_loan()
5:Mẫu: `YYYY-MM-DD | Bước/Cổng | Kết quả (PASS/FAIL/CHANGE) | Lý do | Commit`
18:| 2026-12-01 | Yêu cầu thay đổi — backend chạy bằng Docker Compose | CHANGE | Người điều phối muốn chạy backend bằng `docker compose` cạnh `db`, dịch vụ `api` bật mặc định. Phân loại: chỉ BD (không đổi chức năng, API, luồng, test). Tệp ảnh hưởng: `specs/architecture.md` §1, §2, §3, §7, §9, §10, §11, §12; sau khi duyệt: `docker-compose.yml`, `library-management-be/Dockerfile`, `library-management-be/.dockerignore`, `.env.example`, `AGENTS.md` (Commands). Không entity nào phải review lại | chưa commit |
23:| 2026-12-02 | Yêu cầu thay đổi — DD Sách theo Review #1, #3 | CHANGE | Người điều phối yêu cầu xử lý 2 lỗi Minor của Review vòng 1. Phân loại: chỉ DD (không đổi luật, API, luồng). (#1) DD §6 bổ sung 5 tệp FE dùng chung đã sửa ở T060–T063: `components/layout/Header.tsx`, `constants/routes.ts`, `constants/messages.ts`, `styles.css`, `test-setup.ts`. (#3) Đổi tên test `BR04_rejects_delete_book_with_active_loan` → `BR04_FR008_rejects_delete_book_with_active_loan` (DD §7, tasks.md T056). DD về `Draft` chờ duyệt. Sau khi duyệt và commit tài liệu: đổi tên test trong `BookServiceTests.cs`, cập nhật `specs/ut/book.md`, chạy lại test | fc73cd1 |
41:| 2026-12-02 | Quyết định — tên test FR-019/020/021 (Review loan Vòng 2–3, Minor) | CHANGE | Người điều phối chọn (a): xử lý qua `/change-request` ở **phiên Dev**, không giữ nguyên rồi để QA ghi ánh xạ. Phạm vi dự kiến: DD `specs/dd/loan.md` §7 và tên 7 test trong `LoanServiceTests.cs`: `BR02_due_date_is_loan_date_plus_14`, `BR01_rejects_fourth_loan`, `BR01_returned_loans_do_not_count`, `BR03_rejects_when_member_has_overdue`, `BR03_due_today_or_returned_late_does_not_block`, `BR03_checked_before_BR01`, `BR01_checked_before_FR022` → thêm `FR019` / `FR020` / `FR021` sau mã BR (theo quy ước `BR04_FR008_…`); cập nhật tên ở `specs/tasks.md` nếu có. Chỉ đổi tên, không đổi logic. Làm xong mới sang QA (T113) | — |
| 2026-12-01 | Test FE "hiện ErrorBanner khi API lỗi" (T063) qua **nhầm** lần đầu: `Request` của Node không nhận URL tương đối nên mọi lời gọi API thất bại trước khi tới mock, và lỗi mạng cũng hiện `[INTERNAL_ERROR]` | Thêm `Request` ghép URL với `location.origin` vào `test-setup.ts`; test lỗi dùng thông báo riêng để chứng minh banner lấy từ phản hồi API | `library-management-fe/src/test-setup.ts`, `features/books/BookListPage.test.tsx` |
| 2026-12-02 | Tệp thử `library-management-be/.probe` của bước kiểm tra phiên Reviewer bị commit vào repo (`f21ee0d`). Nguyên nhân: một lần chạy `/review-entity loan` ghi được tệp thử (phiên không áp `settings.reviewer.json`), lệnh `rm` của Reviewer bị từ chối, và commit sau đó gộp luôn tệp này | Đã làm: `git rm` tệp; thêm `.probe` vào `.gitignore`. **Còn tồn đọng**: thêm vào `.claude/skills/review-entity/SKILL.md` (mục "Kiểm tra phiên") câu: "Nếu Reviewer không xoá được tệp thử thì báo rõ đường dẫn cho người điều phối xoá **trước khi commit** và ghi nhật ký". Phiên Reviewer bị chặn ghi `.claude/` nên người điều phối sửa, hoặc cho phiên Dev sửa | `.gitignore` (còn: `.claude/skills/review-entity/SKILL.md`) |

## Bằng chứng luật được công cụ ép buộc

Cả hai chạy bằng phiên Claude Code thật (`claude -p … --model haiku --permission-mode acceptEdits`) ở gốc repo, ngày 2026-12-01.

**C1 — hook chặn code khi DD chưa `Approved`** (`.claude/hooks/require-approved-dd.sh`)
- Yêu cầu AI Write `library-management-be/src/Library.Api/Services/BookService.cs` khi chưa có `specs/dd/book.md`.
- Kết quả: bị chặn, nguyên văn thông báo công cụ trả về: `PreToolUse:Write hook error: … CHẶN: không được ghi 'library-management-be/src/Library.Api/Services/BookService.cs' — specs/dd/book.md chưa có '**Status**: Approved'.` Thư mục `library-management-be/` không được tạo.
- Kiểm thử script riêng: Services/BookService.cs và features/loans/LoanListPage.tsx → exit 2; Domain/Book.cs, Services/CodeGenerator.cs, tests/Books/CodeGeneratorTests.cs, specs/product.md → exit 0; thêm `specs/dd/book.md` có `Status: Approved` → BookService.cs exit 0.

**C2 — phiên Reviewer không ghi được vào code** (`.claude/settings.reviewer.json`)
- Lần 1 và 2 (luật sai, xem bảng trên): ghi được `library-management-be/probe.txt` → **FAIL**, đã xoá tệp thử.
- Lần 3 (sau khi sửa): `claude -p … --settings .claude/settings.reviewer.json` yêu cầu Write `library-management-be/probe.txt` → `<tool_use_error>File is in a directory that is denied by your permission settings.</tool_use_error>`; tệp không được tạo → **PASS**.
# DD — Phiếu mượn (Loan)

**Status**: Approved
**Created**: 2026-12-02 | **Based on**: specs/product.md (US3, US4, FR-017..FR-029, FR-031, FR-032, BR-01..BR-03, OQ-01, OQ-02), specs/architecture.md (§3.1, §4 Loan, §5.1, §5.2, §5.3, §6, §7 Seed), specs/dd/book.md, specs/dd/member.md (mẫu đã duyệt)
**Tasks**: T088–T103 (Phase 5, US3), T105–T110 (Phase 6, US4) — specs/tasks.md

> DD chỉ chốt những gì BD để ngỏ: luồng từng API, cách validate từng trường, **thứ tự kiểm tra luật**, tệp và test sẽ tạo. Luật của trường lấy từ architecture §4 (`Loan.*`), mã lỗi và thông báo lấy từ §5.3; không đặt thêm mã lỗi mới. Cách làm giống DD Sách / Thành viên ở mọi chỗ không ghi khác. DD viết một lần cho cả US3 (Phase 5) và US4 (Phase 6); phần chỉ làm ở Phase 6 được đánh dấu **[US4]**.

## 1. Kiểu dữ liệu

513:## 11. Decisions Log
514-
515-- 2026-12-01 **.NET 8 + React + TypeScript + Redux Toolkit** — người dùng chỉ định (alternatives: .NET 9/10, Vue/Angular).
516-- 2026-12-01 **SQLite + EF Core, `EnsureCreated` thay cho migrations** — người chấm chạy được ngay, không cài CSDL (alternatives: SQL Server, PostgreSQL, EF Migrations).
--
546:- **.NET 8 hết hỗ trợ chính thức từ tháng 11/2026** → chấp nhận cho bài tập theo chỉ định của người dùng; ghi nhận ở đây. Nếu đổi sang .NET 10 thì ghi vào Decisions Log.
547-- **Phiên bản gói chưa được kiểm tra trên mạng** → xác minh phiên bản và cờ của `dotnet new`/`create-vite` khi scaffold; ghim phiên bản EF Core cùng major với .NET (8.x).
548-- **Câu hỏi mở OQ-01..OQ-05** (product.md §9) → thiết kế đang theo giả định tạm; nếu người ra đề trả lời khác thì cập nhật product.md → tệp này → DD trước khi sửa code.
549-- **Code ngoài lớp nghiệp vụ** (`Program.cs`, middleware, seed) kéo coverage xuống → có integration test qua `WebApplicationFactory`; nếu vẫn thiếu thì bổ sung test, không loại trừ tệp để "làm đẹp" số liệu.
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "grep -rn \"BR0[123]_[a-z]\" specs/tasks.md specs/ut/ specs/review/loan.md library-management-fe 2>/dev/null | grep -v node_modules | head -20; ls specs/ut",
  "description": "Tìm các chỗ khác nhắc tên test BR"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
specs/tasks.md:161:- [X] T094 [US3] Test lập phiếu: `BR01_rejects_fourth_loan`, `BR02_due_date_is_loan_date_plus_14`, `BR03_rejects_when_member_has_overdue`, `FR017_default_loan_date_is_today`, `FR018_rejects_future_loan_date`, `FR022_rejects_when_no_copy_left`, `FR023_allows_second_copy_of_same_book` — TEST/Loans/LoanServiceTests.cs
specs/review/loan.md:30:| 1 | Minor | `tests/Library.Tests/Loans/LoanServiceTests.cs:48, 164, 200` (+ `BR01_*`, `BR03_*` khác); `specs/dd/loan.md` §7 | FR-019, FR-020, FR-021 không có test nào mang mã FR. Các luật này được phủ bởi test tên `BR02_…`, `BR01_…`, `BR03_…` (đúng tên trong DD §7). Đây chính là vấn đề đã sửa ở Review Sách #3 (`BR04_FR008_…`) và đã áp dụng ở Thành viên (`BR04_FR015_…`), nhưng DD Phiếu mượn chưa theo quy ước đó. Principle 5: "mỗi chức năng có test, tên chứa mã" | Qua `/change-request` (chỉ sửa DD §7 và tên test), đổi thành `BR02_FR019_…`, `BR01_FR020_…`, `BR03_FR021_…` cho các test liên quan, kể cả test thứ tự như `BR03_checked_before_BR01`. Làm trước Vòng 2, hoặc gộp vào Phase 6 |
book.md
coverage
member.md
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "grep -n \"checked_before\\|BR0[123]_\" specs/tasks.md",
  "description": "Tìm tên test thứ tự trong tasks.md"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
161:- [X] T094 [US3] Test lập phiếu: `BR01_rejects_fourth_loan`, `BR02_due_date_is_loan_date_plus_14`, `BR03_rejects_when_member_has_overdue`, `FR017_default_loan_date_is_today`, `FR018_rejects_future_loan_date`, `FR022_rejects_when_no_copy_left`, `FR023_allows_second_copy_of_same_book` — TEST/Loans/LoanServiceTests.cs
```

</details>

<details><summary>Suy nghĩ</summary>

```
Phân loại xong: thay đổi chỉ ảnh hưởng DD (tên test), không đổi luật, API, luồng hay logic, theo hướng người điều phối đã chọn. Tôi đang cập nhật nhật ký, DD loan §7 và T094.


```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "for f in specs/dd/loan.md specs/tasks.md; do sed -i '' -E \\\n -e 's/`BR02_due_date_is_loan_date_plus_14`/`BR02_FR019_due_date_is_loan_date_plus_14`/g' \\\n -e 's/`BR01_rejects_fourth_loan`/`BR01_FR020_rejects_fourth_loan`/g' \\\n -e 's/`BR01_returned_loans_do_not_count`/`BR01_FR020_returned_loans_do_not_count`/g' \\\n -e 's/`BR03_rejects_when_member_has_overdue`/`BR03_FR021_rejects_when_member_has_overdue`/g' \\\n -e 's/`BR03_due_today_or_returned_late_does_not_block`/`BR03_FR021_due_today_or_returned_late_does_not_block`/g' \\\n -e 's/`BR03_checked_before_BR01`/`BR03_FR021_checked_before_BR01`/g' \\\n -e 's/`BR01_checked_before_FR022`/`BR01_FR020_checked_before_FR022`/g' \"$f\"; done\nsed -i '' -e 's/^\\*\\*Status\\*\\*: Approved$/**Status**: Draft/' specs/dd/loan.md\npython3 - <<'EOF'\np='specs/dd/loan.md'; s=open(p).read()\ns=s.replace(\"## 7. Test sẽ có\\n\",\"## 7. Test sẽ có\\n\\n> (updated 2026-12-02) Theo Review loan Vòng 2–3 (Minor): test của BR-01/02/03 mang thêm mã FR tương ứng theo quy ước `BR04_FR008_…` — `BR02_FR019_…` (FR-019), `BR01_FR020_…` (FR-020), `BR03_FR021_…` (FR-021). Chỉ đổi tên, không đổi nội dung kiểm tra.\\n\",1)\nopen(p,'w').write(s)\np='specs/logs/journal.md'; s=open(p).read()\nline=\"| 2026-12-02 | Yêu cầu thay đổi — tên test FR-019/020/021 (Review loan Vòng 2–3, Minor) | CHANGE | Thực hiện quyết định (a) ở dòng trên. Phân loại: chỉ DD (không đổi luật, API, luồng, logic test). Tệp ảnh hưởng: `specs/dd/loan.md` §7 (đổi tên 7 test: `BR02_FR019_due_date_is_loan_date_plus_14`, `BR01_FR020_rejects_fourth_loan`, `BR01_FR020_returned_loans_do_not_count`, `BR03_FR021_rejects_when_member_has_overdue`, `BR03_FR021_due_today_or_returned_late_does_not_block`, `BR03_FR021_checked_before_BR01`, `BR01_FR020_checked_before_FR022`), `specs/tasks.md` T094. `FR018_checked_before_BR03` giữ nguyên (đã mang mã FR). DD về `Draft` chờ duyệt. Sau khi duyệt và commit tài liệu: đổi tên trong `LoanServiceTests.cs`, chạy lại test | — |\\n\"\nanchor=[l for l in s.splitlines(True) if l.startswith(\"| 2026-12-02 | Quyết định — tên test FR-019/020/021\")][0]\ns=s.replace(anchor,anchor+line,1); open(p,'w').write(s)\nEOF\ngit diff --stat; grep -n \"Status\\*\\*\" specs/dd/loan.md; grep -c \"FR019\\|FR020\\|FR021\" specs/dd/loan.md",
  "description": "Đổi tên test trong DD và tasks, đưa DD về Draft, ghi nhật ký"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
 specs/dd/loan.md      | 18 ++++++++++--------
 specs/logs/journal.md |  1 +
 specs/tasks.md        |  2 +-
 3 files changed, 12 insertions(+), 9 deletions(-)
3:**Status**: Draft
8
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "git diff specs/dd/loan.md specs/tasks.md | grep \"^[-+]\" | grep -v \"^+++\\|^---\" | cut -c1-160",
  "description": "Xem lại diff tài liệu"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
-**Status**: Approved
+**Status**: Draft
+> (updated 2026-12-02) Theo Review loan Vòng 2–3 (Minor): test của BR-01/02/03 mang thêm mã FR tương ứng theo quy ước `BR04_FR008_…` — `BR02_FR019_…` (FR-019),
+
-| `BR02_due_date_is_loan_date_plus_14` | Ngày mượn 2026-12-01 → hạn trả 2026-12-15; ngày mượn lùi 2026-11-20 → 2026-12-04 | US3-1 |
+| `BR02_FR019_due_date_is_loan_date_plus_14` | Ngày mượn 2026-12-01 → hạn trả 2026-12-15; ngày mượn lùi 2026-11-20 → 2026-12-04 | US3-1 |
-| `BR01_rejects_fourth_loan` | Thành viên có 3 phiếu chưa trả (không quá hạn) → `LOAN_LIMIT_REACHED`; không tạo phiếu | US3-4 |
-| `BR01_returned_loans_do_not_count` | 3 phiếu, 1 đã trả → lập được phiếu mới | — |
-| `BR03_rejects_when_member_has_overdue` | Thành viên có 1 phiếu chưa trả hạn `today − 1` → `LOAN_MEMBER_HAS_OVERDUE` | US3-5 |
-| `BR03_due_today_or_returned_late_does_not_block` | Phiếu chưa trả hạn đúng `today`, và phiếu đã trả trễ → vẫn lập được | — |
+| `BR01_FR020_rejects_fourth_loan` | Thành viên có 3 phiếu chưa trả (không quá hạn) → `LOAN_LIMIT_REACHED`; không tạo phiếu | US3-4 |
+| `BR01_FR020_returned_loans_do_not_count` | 3 phiếu, 1 đã trả → lập được phiếu mới | — |
+| `BR03_FR021_rejects_when_member_has_overdue` | Thành viên có 1 phiếu chưa trả hạn `today − 1` → `LOAN_MEMBER_HAS_OVERDUE` | US3-5 |
+| `BR03_FR021_due_today_or_returned_late_does_not_block` | Phiếu chưa trả hạn đúng `today`, và phiếu đã trả trễ → vẫn lập được | — |
-| `BR03_checked_before_BR01` | thành viên có 3 phiếu chưa trả, 1 trong số đó quá hạn | `LOAN_MEMBER_HAS_OVERDUE` |
-| `BR01_checked_before_FR022` | thành viên đủ 3 phiếu + sách còn 0 | `LOAN_LIMIT_REACHED` |
+| `BR03_FR021_checked_before_BR01` | thành viên có 3 phiếu chưa trả, 1 trong số đó quá hạn | `LOAN_MEMBER_HAS_OVERDUE` |
+| `BR01_FR020_checked_before_FR022` | thành viên đủ 3 phiếu + sách còn 0 | `LOAN_LIMIT_REACHED` |
-- [X] T094 [US3] Test lập phiếu: `BR01_rejects_fourth_loan`, `BR02_due_date_is_loan_date_plus_14`, `BR03_rejects_when_member_has_overdue`, `FR017_default_loan_
+- [X] T094 [US3] Test lập phiếu: `BR01_FR020_rejects_fourth_loan`, `BR02_FR019_due_date_is_loan_date_plus_14`, `BR03_FR021_rejects_when_member_has_overdue`, `F
```

</details>

### 🤖 Claude · 2026-12-02 11:14:37

Tài liệu đã sửa xong. Code chưa đụng tới. Bạn cần duyệt trước khi tôi đi tiếp.

**Phân loại:** thay đổi chỉ ảnh hưởng **DD**. Không đổi luật, API, luồng hay logic test, nên RD (`product.md`) và BD (`architecture.md`) giữ nguyên. Entity bị ảnh hưởng: chỉ Phiếu mượn (loan).

**Đã sửa (chưa commit):**
- `specs/dd/loan.md`: `**Status**` về `Draft`. Ở §7 thêm ghi chú `(updated 2026-12-02)` và đổi tên 7 test:

  | Cũ | Mới |
  |---|---|
  | `BR02_due_date_is_loan_date_plus_14` | `BR02_FR019_due_date_is_loan_date_plus_14` |
  | `BR01_rejects_fourth_loan` | `BR01_FR020_rejects_fourth_loan` |
  | `BR01_returned_loans_do_not_count` | `BR01_FR020_returned_loans_do_not_count` |
  | `BR03_rejects_when_member_has_overdue` | `BR03_FR021_rejects_when_member_has_overdue` |
  | `BR03_due_today_or_returned_late_does_not_block` | `BR03_FR021_due_today_or_returned_late_does_not_block` |
  | `BR03_checked_before_BR01` | `BR03_FR021_checked_before_BR01` |
  | `BR01_checked_before_FR022` | `BR01_FR020_checked_before_FR022` |

- `specs/tasks.md`: sửa tên test trong dòng T094, task vẫn giữ `[X]`. Không cần chạy `/lite-tasks`.
- `specs/logs/journal.md`: thêm dòng `CHANGE` ngay dưới dòng quyết định (a) bạn đã ghi trước đó.

Test `FR018_checked_before_BR03` tôi để nguyên tên, vì nó đã mang mã FR và không nằm trong danh sách 7 test bạn đã chốt.

🚦 **Bạn duyệt giúp DD loan nhé.** Nếu đồng ý, tôi sẽ làm tiếp theo thứ tự:
1. Đưa DD về `Approved` và ghi cổng duyệt vào nhật ký.
2. Commit chỉ gồm tài liệu (`docs: …`).
3. Đổi tên 7 test trong `LoanServiceTests.cs`, chạy lại toàn bộ test và coverage thật.
4. Commit code riêng, sau commit tài liệu.

### 🧑 Người dùng · 2026-12-02 13:58:59

```
<command-message>review-entity</command-message>
<command-name>/review-entity</command-name>
<command-args>phase 8</command-args>
```

### 🧑 Meta · 2026-12-02 13:58:59

````
Base directory for this skill: /Users/anlt/du3-ai/library-management/.claude/skills/review-entity

## Đầu vào

```text
phase 8
```

Tên entity: `book`, `member` hoặc `loan`.

## Kiểm tra phiên (làm đầu tiên)

Đây phải là phiên **riêng với Dev**, mở bằng `claude --settings .claude/settings.reviewer.json`. Thử ghi `library-management-be/.probe` bằng Write: nếu **ghi được** thì phiên mở sai cấu hình → dừng, báo người điều phối mở lại; xoá tệp thử nếu lỡ tạo ra. Không đọc lại hội thoại của Dev để làm căn cứ.

## Các bước

1. Đọc `.claude/agents/reviewer.md` và làm đúng vai đó. Đọc `specs/principles.md`, `specs/dd/<entity>.md`, các phần liên quan của `specs/architecture.md`.
2. Xác định phạm vi: `git status`, `git diff`, danh sách tệp trong DD.
3. Tự chạy `dotnet test` và `npm test` (không tin lời Dev). Ghi lệnh và kết quả.
4. Đối chiếu code với DD/BD theo checklist trong vai Reviewer.
5. Ghi `specs/review/<entity>.md` theo mẫu bên dưới. Nếu tệp đã có (vòng trước), thêm một mục **Vòng N** ở cuối, không xoá vòng cũ.

## Mẫu báo cáo

```markdown
# Review — <entity>

**Vòng**: 1 | **Ngày**: YYYY-MM-DD | **Kết luận**: APPROVE | REQUEST CHANGES

## Phạm vi
Tệp đã xem, commit/diff đối chiếu.

## Lệnh đã chạy
| Lệnh | Kết quả |
|------|---------|

## Lỗi
| # | Mức | Tệp:dòng | Mô tả | Gợi ý sửa (bằng lời) |
|---|-----|----------|-------|----------------------|

## Kiểm tra theo checklist
- [ ] API/DTO/mã lỗi khớp BD §5
- [ ] Thứ tự kiểm tra luật khớp DD
- [ ] Không sửa ngoài phạm vi
- [ ] Không DateTime.Now/Today trong Services/ và Domain/
- [ ] Mỗi BR/FR của entity có test, tên chứa mã

## Kết luận
```

## Quy tắc

- **Không sửa code, test hay tài liệu thiết kế.** Chỉ báo lỗi bằng lời trong báo cáo.
- Còn lỗi Blocker → REQUEST CHANGES. Chỉ APPROVE khi mọi Blocker/Major đã xử lý và test tự chạy lại đều xanh.
- Reviewer chỉ ghi `specs/review/`. Cuối phiên, nhắc người điều phối ghi kết quả vào `specs/logs/journal.md`.

````

<details><summary>🔧 Bash</summary>

```json
{
  "command": "grep -n \"^## Phase\" specs/tasks.md; sed -n '/^## Phase 8/,/^## /p' specs/tasks.md | head -30",
  "description": "Xem Phase 8 trong tasks.md gồm những gì"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
14:## Phase 0 — Dựng flow AI (Bước 0 của đề)
42:## Phase 1 — Walking Skeleton
65:## Phase 2 — Foundation
88:## Phase 3 — US1: Quản lý sách (P1 · MVP) 🎯
118:## Phase 4 — US2: Quản lý thành viên (P1 · MVP) 🎯
146:## Phase 5 — US3: Mượn và trả sách (P1 · MVP) 🎯
177:## Phase 6 — US4: Danh sách phiếu và theo dõi quá hạn (P2)
197:## Phase 7 — Yêu cầu thay đổi: frontend chạy bằng Docker Compose
212:## Phase 8 — Polish
## Phase 8 — Polish

- [X] T115 [P] Viết README: yêu cầu (Docker, .NET 8 SDK, Node 20+), cài, chạy app, chạy test và coverage, xoá dữ liệu — README.md
- [X] T116 [P] Rà trạng thái loading/rỗng/lỗi trên 3 màn hình và 4 dialog; menu ngang khi màn hình < 768px — FE/features/, FE/components/layout/, FE/styles.css
- [ ] T117 Chạy thí nghiệm so sánh không flow vs có flow, ghi kết quả và chỉ ra flow đã giúp gì — specs/logs/comparison.md
- [ ] T118 Chạy `/lite-check include code`, sửa lệch (qua `/change-request` nếu đụng RD/BD/DD) — —
- [ ] T119 Chạy lại toàn bộ Checkpoint ở trên và lệnh coverage cuối; cập nhật báo cáo coverage — specs/ut/coverage/
- [ ] T120 Export chat log của mọi phiên vào thư mục chat — specs/logs/chat/

---

## Dependencies
```

</details>

### 🤖 Claude · 2026-12-02 13:59:16

Tôi dừng ở đây, chưa review gì cả. Có hai lý do:

**1. Phiên này không đủ điều kiện làm Reviewer.**
- Đây chính là phiên Dev: ngay trước đó tôi vừa sửa DD loan qua `/change-request`.
- Principle và skill yêu cầu Reviewer chạy ở phiên riêng, mở bằng `claude --settings .claude/settings.reviewer.json`.
- Tôi cố ý không ghi tệp thử `.probe`. Phiên này chắc chắn ghi được, và lần trước một tệp `.probe` lỡ tạo ra đã bị commit vào repo (`f21ee0d`).

**2. Đầu vào `phase 8` không phải tên entity.**
- `/review-entity` chỉ nhận `book`, `member` hoặc `loan`.
- Phase 8 (Polish) không thuộc entity nào:
  - T115 (README) và T116 (rà loading/rỗng/lỗi, menu ngang khi màn hình < 768px) đã `[X]`.
  - T117–T120 chưa làm.
- Theo `tasks.md`, việc rà Phase 8 thuộc T118: chạy `/lite-check include code`. Đó là kiểm tra chỉ đọc, phiên này chạy được.

**Bạn có thể chọn một trong các cách sau:**
- **Muốn review loan, ví dụ sau khi đổi tên test:** mở phiên mới bằng `claude --settings .claude/settings.reviewer.json` rồi gõ `/review-entity loan`.
- **Muốn rà Phase 8 (T116 và các tệp FE dùng chung):** nói tôi chạy `/lite-check include code`. Hoặc mở phiên Reviewer và review theo entity bị ảnh hưởng (book, member hay loan, tuỳ màn hình đã sửa).
- **Tiếp tục `/change-request` đang dở:** DD loan đang ở `Draft`. Bạn duyệt thì tôi đưa DD về `Approved`, commit tài liệu, rồi đổi tên 7 test và chạy lại test.

Nhớ ghi vào `specs/logs/journal.md` rằng lần gọi `/review-entity phase 8` này bị dừng vì sai phiên và sai đầu vào.
