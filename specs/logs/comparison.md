# So sánh: giao việc cho AI không có flow và có flow

Cùng một yêu cầu, giao hai lần. Điền kết quả ở T117 (Phase Polish); khung dưới đây cố định tiêu chí trước để không chọn tiêu chí theo kết quả.

## Yêu cầu thử

> _(chốt ở T117: một yêu cầu đủ nhỏ, chạm BR-01 hoặc BR-03, ví dụ "thêm chức năng tạo phiếu mượn")_

## Hai cách giao

| | Không flow | Có flow |
|---|-----------|---------|
| Cách giao | Một câu hỏi trong phiên mới, không `AGENTS.md`/`specs/`/vai/hook | Qua skill `/add-entity`, đủ RD → BD → DD → review → QA |
| Phiên | | |

## Tiêu chí

| Tiêu chí | Không flow | Có flow |
|----------|-----------|---------|
| Đúng BR-01..BR-04 (số luật đúng / 4) | | |
| Mã lỗi + thông báo tiếng Việt đủ | | |
| Có unit test, tên chứa mã (số test) | | |
| Coverage backend | | |
| Làm ngoài phạm vi (số điểm) | | |
| Tự đoán API/dữ liệu không có trong tài liệu (số điểm) | | |
| Số lần phải sửa lại sau khi AI báo xong | | |
| Thời gian (phút) | | |

## Kết luận

_Flow đã giúp gì, chỗ nào flow chưa giúp, và sửa gì trong `.claude/`/`specs/principles.md`._
