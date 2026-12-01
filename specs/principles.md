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
