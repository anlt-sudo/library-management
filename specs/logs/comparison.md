# So sánh: giao việc cho AI không có flow và có flow

Cùng một yêu cầu, giao hai lần. Điền kết quả ở T117 (Phase Polish); khung dưới đây cố định tiêu chí trước để không chọn tiêu chí theo kết quả.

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
5. Export chat log vào `specs/logs/chat/` (tên gợi ý `noflow-comparison.md`), rồi nhờ phiên Dev chấm theo bảng tiêu chí dưới đây, kèm đường dẫn `~/library-noflow`.

## Hai cách giao

| | Không flow | Có flow |
|---|-----------|---------|
| Cách giao | Một câu (ở trên) trong phiên mới, thư mục trống, không `AGENTS.md`/`specs/`/vai/hook | Dự án này: `/lite-init` → RD → BD → mỗi entity qua `/add-entity` (DD → code + UT → Review phiên riêng → QA → nghiệm thu) |
| Phiên | _(điền: ngày, model, số tin nhắn)_ | Các phiên trong `specs/logs/chat/`; 44 dòng nhật ký (`specs/logs/journal.md`) từ 2026-12-01 đến 2026-12-02 |

## Tiêu chí

Cột "Có flow" lấy từ số liệu đã chạy thật (nguồn ghi trong ngoặc).

| Tiêu chí | Không flow | Có flow |
|----------|-----------|---------|
| Đúng BR-01..BR-04 (số luật đúng / 4) | | **4/4**: mỗi luật có test mang mã và pass (`specs/ut/book.md`, `member.md`, `loan.md`) |
| Mã lỗi + thông báo tiếng Việt đủ | | **Đủ**: mọi lỗi lấy từ bảng mã lỗi BD §5.3, một nguồn trong `Errors/`; test API kiểm `error.code` (FR-030) |
| Có unit test, tên chứa mã (số test) | | **158** test case BE (136 tên bắt đầu bằng mã BR/FR; 22 còn lại là test API `ApiTests.*`) + 15 FE; 10 test case mang mã BR-01..04 |
| Coverage backend | | **98.12%** line (coverlet, ngưỡng 80% được ép; `specs/ut/loan.md` §5) |
| Làm ngoài phạm vi (số điểm) | | **0** chức năng ngoài đề. Có 1 điểm sửa tệp ngoài danh sách DD (Review Sách #1: 5 tệp FE dùng chung), đã bổ sung DD qua `/change-request` |
| Tự đoán API/dữ liệu không có trong tài liệu (số điểm) | | **0**: API, DTO, mã lỗi chốt ở BD §5 trước khi code; 5 chỗ mơ hồ ghi thành câu hỏi OQ-01..05 (product.md §9), không tự đoán ngầm |
| Số lần phải sửa lại sau khi AI báo xong | | **5**: (1) test API chạy trên DB dev thay vì Testcontainers; (2) test FE "ErrorBanner" pass nhầm; (3) tên test BR-04 Sách thiếu mã FR; (4) tên test BR-01..03 Phiếu mượn thiếu mã FR; (5) tệp `.probe` bị commit. (1), (2), (5) lộ ra nhờ chạy thật và cổng review; xem bảng "AI làm sai" trong nhật ký |
| Thời gian (phút) | | _(người điều phối điền; mốc: commit đầu 2026-11-30, T116 xong 2026-12-02)_ |

## Kết luận

_(viết sau khi có cột "Không flow"): flow đã giúp gì, chỗ nào flow chưa giúp, và sửa gì trong `.claude/`/`specs/principles.md`._
