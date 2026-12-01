---
name: change-request
description: Xử lý lỗi logic hoặc yêu cầu thay đổi qua flow — sửa RD → BD → DD, duyệt, commit tài liệu, rồi mới sửa code và test. Không sửa ngầm trong code.
---

## Đầu vào

```text
$ARGUMENTS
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
