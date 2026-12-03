# So sánh: giao việc cho AI không có flow và có flow

Cùng một yêu cầu, giao hai lần. Kết quả điền ở T117 (Phase Polish) và cập nhật lại ngày 2026-12-03 bằng số đo thật ([evaluation.md](evaluation.md)); khung dưới đây cố định tiêu chí trước để không chọn tiêu chí theo kết quả.

## Yêu cầu thử

Chốt ở T117 (2026-12-02): dùng nguyên **§1 Yêu cầu nghiệp vụ** của đề (`docs/Bài_tập_sử_dụng_AI.md`), chỉ thêm cùng stack với dự án. Lý do không dùng yêu cầu nhỏ hơn như "thêm chức năng tạo phiếu mượn": tiêu chí đầu tiên chấm BR-01..BR-04 trên thang 4, mà tạo phiếu mượn không chạm BR-04. Ngoài ra đề §1 có sẵn chỗ mơ hồ và phần "ngoài phạm vi", nên đo được luôn tiêu chí "làm ngoài phạm vi" và "tự đoán".

Câu giao cho phiên **không flow**, dán nguyên văn, một lần:

```text
Làm cho tôi ứng dụng web quản lý mượn trả sách cho thư viện nhỏ. Backend .NET 8 Web API + PostgreSQL (EF Core), frontend React + TypeScript (Vite). Có README hướng dẫn chạy và unit test.

Yêu cầu:
- Sách: danh sách mã (B0001), tên, tác giả, thể loại, số lượng, số còn lại. Tìm theo tên/tác giả, lọc theo thể loại. Thêm, sửa, xoá; mã duy nhất, không sửa được.
- Thành viên: danh sách mã (M0001), họ tên, email, ngày đăng ký, số sách chưa trả. Tìm theo tên/email. Thêm, sửa, xoá; email duy nhất.
- Mượn & trả: tạo phiếu mượn (chọn thành viên và sách, mỗi phiếu một cuốn); trả sách; danh sách phiếu lọc theo Đang mượn / Quá hạn / Đã trả; phiếu quá hạn hiển thị nổi bật.
- Luật: BR-01 mỗi thành viên tối đa 3 cuốn chưa trả; BR-02 hạn trả = ngày mượn + 14 ngày; BR-03 đang có sách quá hạn thì không được mượn thêm; BR-04 không xoá được sách hoặc thành viên còn phiếu chưa trả.
- Mọi lỗi có mã lỗi và thông báo tiếng Việt. Có dữ liệu mẫu, trong đó ít nhất 1 phiếu quá hạn.
- Ngoài phạm vi: đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách.
```

### Cách chạy phiên không flow (người điều phối)

1. Tạo thư mục trống **ngoài** repo, ví dụ `mkdir ~/library-noflow && cd ~/library-noflow && git init`. Thư mục cha không được có `CLAUDE.md` / `AGENTS.md`. Đã kiểm ngày 2026-12-02: `~/CLAUDE.md`, `~/du3-ai/CLAUDE.md`, `~/.claude/CLAUDE.md` đều không có.
2. Mở phiên mới: `claude` (cùng model với dự án, không `--settings`, không skill/agent của repo này). Ghi giờ bắt đầu.
3. Dán câu giao ở trên. AI hỏi lại thì chỉ trả lời "tự quyết định", để không cho thêm ngữ cảnh mà phía có flow phải tự viết ra.
4. Khi AI báo xong: ghi giờ kết thúc. Thử chạy theo README của nó; mỗi lần phải nhắn "lỗi …, sửa đi" thì tính là 1 lần sửa lại.
5. Export chat log vào `_chat/` (`python3 _chat/export_chat.py` đã đọc cả `~/.claude/projects/-Users-anlt-library-noflow/`; kết quả là `_chat/noflow_2026-12-02_01_build/noflow_2026-12-02_01_build.md` và `_chat/noflow_2026-12-02_02_fix/noflow_2026-12-02_02_fix.md`), rồi nhờ phiên Dev chấm theo bảng tiêu chí dưới đây, kèm đường dẫn `~/library-noflow`.

## Hai cách giao

| | Không flow | Có flow |
|---|-----------|---------|
| Cách giao | Một câu (ở trên) trong phiên mới, thư mục trống, không `AGENTS.md`/`specs/`/vai/hook | Dự án này: `/lite-init` → RD → BD → mỗi entity qua `/add-entity` (DD → code + UT → Review phiên riêng → QA → nghiệm thu) |
| Phiên | 2026-12-02, thư mục `~/library-noflow` (ngoài repo); tệp tạo lúc 12:09–12:15, chưa commit. Model `claude-opus-5-5`; phiên build có 1 lời nhắn của người dùng (câu giao ở trên), 56 tin nhắn của AI, 24 lần gọi tool. Chat log: [noflow_2026-12-02_01_build.md](../../_chat/noflow_2026-12-02_01_build/noflow_2026-12-02_01_build.md) (build) và [noflow_2026-12-02_02_fix.md](../../_chat/noflow_2026-12-02_02_fix/noflow_2026-12-02_02_fix.md) (sửa sau đó) | Các phiên trong [`_chat/`](../../_chat/index.md) (25 tệp, gồm cả 2 phiên không flow); 47 dòng cổng duyệt và thay đổi trong nhật ký (`specs/logs/journal.md`) từ 2026-12-01 đến 2026-12-02 |

## Tiêu chí

Cột "Có flow" lấy từ số liệu đã chạy thật (nguồn ghi trong ngoặc).

| Tiêu chí | Không flow | Có flow |
|----------|-----------|---------|
| Đúng BR-01..BR-04 (số luật đúng / 4) | **4/4** đúng như đề (`LoanService.CreateAsync`, `BookService/MemberService.DeleteAsync`), nhưng **tự thêm 1 luật** không có trong đề: cấm mượn 2 bản cùng một sách (`MEMBER_ALREADY_BORROWING_BOOK`) | **4/4**: mỗi luật có test mang mã và pass (`specs/ut/book.md`, `member.md`, `loan.md`) |
| Mã lỗi + thông báo tiếng Việt đủ | **Đủ**: 19 mã trong `Common/Errors.cs`, thông báo tiếng Việt; không có bảng mã lỗi chốt trước, mã tự đặt (vd. HTTP 422 cho vi phạm luật) | **Đủ**: mọi lỗi lấy từ bảng mã lỗi BD §5.3, một nguồn trong `Errors/`; test API kiểm `error.code` (FR-030) |
| Có unit test, tên chứa mã (số test) | **49** test case BE (`dotnet test` → 49/49 pass; 40 method) + 7 FE (chỉ `format.test.ts`); **8** test case có tên chứa mã BR, 41 còn lại không mang mã (không có RD nên không có mã FR). Test chạy trên **SQLite in-memory**, khác CSDL thật (PostgreSQL) | **158** test case BE (120 method; `dotnet test --list-tests`): **136** test case có tên chứa mã BR/FR (98 method), 22 còn lại là test API `ApiTests.*`; + 15 FE; 9 method bắt đầu bằng mã BR-01..04 |
| Coverage backend | **Không đo được lúc AI báo xong** (2026-12-02): dự án không cài coverlet, README không có lệnh coverage. Sau khi người điều phối thêm `coverlet.collector` (2026-12-03, không sửa code ứng dụng): **92,87%** line, 83,7% nhánh, loại trừ `Data/Migrations`, chưa có ngưỡng ép buộc ([evaluation.md](evaluation.md)) | **98.12%** line (coverlet, ngưỡng 80% được ép; `specs/ut/loan.md` §5) |
| Làm ngoài phạm vi (số điểm) | **3**: tìm kiếm phiếu mượn (theo mã phiếu/thành viên/sách), cột số ngày quá hạn (`overdueDays`), đóng gói frontend bằng Docker + nginx | **0** chức năng ngoài đề. Đóng gói frontend bằng Docker + nginx (dịch vụ `web`, Phase 7) có làm sau khi chấm, nhưng do người điều phối yêu cầu qua `/change-request` (BD §11, 2026-12-02), không phải AI tự thêm. Có 1 điểm sửa tệp ngoài danh sách DD (Review Sách #1: 5 tệp FE dùng chung), đã bổ sung DD qua `/change-request` |
| Tự đoán API/dữ liệu không có trong tài liệu (số điểm) | **5** quyết định tự chốt, không hỏi lại (README "Các quyết định bổ sung"): (1) ngày mượn và ngày trả luôn là hôm nay, không chọn được; (2) luật cấm mượn 2 bản cùng sách; (3) mã sinh từ khoá chính, không cho nhập; (4) xoá cứng sách/thành viên, phiếu lưu bản sao tên; (5) số lượng giới hạn 1–10 000. Có ghi lại minh bạch trong README, nhưng không có danh sách câu hỏi cho người ra đề | **0**: API, DTO, mã lỗi chốt ở BD §5 trước khi code; 5 chỗ mơ hồ ghi thành câu hỏi OQ-01..05 (product.md §9), không tự đoán ngầm |
| Số lần phải sửa lại sau khi AI báo xong | **0 lần sửa code ứng dụng; 1 lần nhờ sửa môi trường.** Người điều phối nhắn "truy cập docker đọc logs và fix" (2026-12-02 13:19): container `api` thoát mã 139 vì tệp `pg_hba.conf` trong volume PostgreSQL bị hỏng (byte NUL); AI sửa trong volume, không đổi repo. Lần nhắn thứ hai (2026-12-03) là yêu cầu thêm công cụ đo coverage, không phải lỗi của AI | **5**: (1) test API chạy trên DB dev thay vì Testcontainers; (2) test FE "ErrorBanner" pass nhầm; (3) tên test BR-04 Sách thiếu mã FR; (4) tên test BR-01..03 Phiếu mượn thiếu mã FR; (5) tệp `.probe` bị commit. (1), (2), (5) lộ ra nhờ chạy thật và cổng review; xem bảng "AI làm sai" trong nhật ký |
| Thời gian (phút) | **~14 phút** để ra bản chạy được (12:02:19 → 12:15:54, theo dấu thời gian trong chat log; thêm ~1 phút sửa môi trường) | **3 ngày lịch** (commit đầu 2026-11-30, Phase 7 xong 2026-12-02), qua 18 phiên làm việc của flow. Không đo được giờ làm việc thực, nên hai bên không so trực tiếp được (phía có flow gồm cả RD, BD, DD, review, QA) |

## Kết luận

Chấm ngày 2026-12-02 trên code trong `~/library-noflow`, đo lại ngày 2026-12-03 (xem [evaluation.md](evaluation.md)). Lệnh đã chạy: `dotnet test` (49/49 pass), `npx vitest run` (7/7 pass). Phiên không flow viết code nhanh và chất lượng khá: đủ 4 luật, có transaction, có README. Khác biệt nằm ở **kiểm soát**, không nằm ở khả năng viết code.

**Flow đã giúp gì**
- **Không tự chế luật.** Không flow tự thêm luật "cấm mượn 2 bản cùng sách". Có flow thì chỗ mơ hồ này thành câu hỏi Q5 ở bước RD, người điều phối trả lời "được mượn" (FR-023), và có test `FR023_allows_second_copy_of_same_book` chốt lại.
- **Câu hỏi thay cho đoán ngầm.** 5 quyết định của phiên không flow được chốt mà không hỏi ai, dù có ghi lại trong README. Có flow thì 5 câu làm rõ được hỏi ở bước RD (product.md §9 Clarifications), và OQ-01..05 chờ người ra đề. Đối chiếu: **4/5** quyết định tự chốt **khác** câu trả lời của người điều phối. Ngày mượn/trả: không flow cố định hôm nay, người điều phối chọn "chọn được". Mã: không flow sinh từ Id, người điều phối chọn "điền sẵn, sửa được". Xoá: không flow xoá cứng, người điều phối chọn xoá mềm. Mượn 2 bản cùng sách: không flow cấm, người điều phối cho phép. Chỉ "không giảm số lượng dưới số đang mượn" là trùng.
- **Bằng chứng thay cho lời tự khai.** Có flow: coverage 98.12% được ép bằng ngưỡng 80%, test chạy trên PostgreSQL thật (Testcontainers), và tên test truy về FR/BR (136/158 test case). Không flow: lúc AI báo xong chưa có công cụ coverage (sau đó người điều phối thêm vào, đo được 92,87%, không có ngưỡng ép), test chạy trên SQLite nên không phủ được hành vi riêng của PostgreSQL, và chỉ 8/49 test case có mã.
- **Đúng phạm vi.** Không flow có 3 điểm làm thêm ngoài đề. Có flow có 0, vì principle 2 và Reviewer kiểm tệp so với DD §6.

**Chỗ flow chưa giúp, hoặc tốn hơn**
- Tốn thời gian và token hơn nhiều: 47 dòng cổng duyệt/thay đổi trong nhật ký, 7 cổng cho mỗi entity; phiên không flow ra bản chạy được trong khoảng 14 phút.
- Flow không chặn được lỗi phát hiện muộn: test API chạy trên DB dev, test FE pass nhầm, tệp `.probe` bị commit. Các lỗi này chỉ lộ ra nhờ cổng review và nhờ chạy thật, sau khi AI đã báo xong.
- Một số quyết định hợp lý của phiên không flow (transaction `SERIALIZABLE` chống ghi đồng thời, mã sinh từ khoá chính) thì phía có flow chỉ ghi chú là rủi ro (Review Sách #4), chưa làm.

**Sửa gì trong flow:** chưa cần sửa thêm luật từ thí nghiệm này. Các lỗi của phía có flow đã có cách sửa ghi ở bảng "AI làm sai và sửa flow" trong `journal.md`; việc còn tồn đọng là câu dặn trong `.claude/skills/review-entity/SKILL.md`.
