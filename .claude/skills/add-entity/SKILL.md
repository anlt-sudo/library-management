---
name: add-entity
description: Đưa một entity (book, member hoặc loan) qua Bước 3–7 của flow — DD, code + UT, Review, QA, nghiệm thu. Dừng ở từng cổng duyệt. Dùng lại cho cả 3 entity.
---

## Đầu vào

```text
$ARGUMENTS
```

Tên entity: `book`, `member` hoặc `loan`. Thiếu hoặc khác 3 giá trị này → hỏi lại, không đoán.

## Điều kiện

- `specs/product.md` (RD) và `specs/architecture.md` (BD) đã duyệt và commit (kiểm `specs/logs/journal.md`).
- Entity trước trong thứ tự **Sách → Thành viên → Phiếu mượn** đã nghiệm thu (có dòng nghiệm thu trong nhật ký). Chưa thì dừng và nói rõ.
- Đọc `specs/principles.md` và phần task của entity trong `specs/tasks.md`.

## Các bước (dừng ở mỗi 🚦, chỉ đi tiếp khi người điều phối đồng ý)

1. **DD** — làm theo vai `dev` (`.claude/agents/dev.md`): viết `specs/dd/<entity>.md`, dòng đầu `**Status**: Draft`. Có thứ tự kiểm tra luật, validate từng trường, tệp và test sẽ tạo.
   🚦 Chờ người điều phối duyệt → đổi thành `**Status**: Approved` → ghi `specs/logs/journal.md` → commit. Chưa Approved thì hook chặn mọi bước code.
2. **Code + UT** — theo vai `dev`, đúng các task của entity trong `specs/tasks.md`, đúng đường dẫn. Chạy `dotnet test` và `npm test` thật; dán output.
   🚦 Test xanh (có output làm bằng chứng) → ghi nhật ký.
3. **Review** — **không tự review trong phiên này.** Nhắc người điều phối mở phiên mới: `claude --settings .claude/settings.reviewer.json`, rồi gõ `/review-entity <entity>`. Chờ kết quả trong `specs/review/<entity>.md`.
   - REQUEST CHANGES → quay lại bước 2 chỉ sửa các lỗi được nêu, rồi review lại (vòng mới trong cùng tệp).
   - 🚦 APPROVE mới đi tiếp.
4. **QA** — theo vai `qa`: ma trận kịch bản chấp nhận ↔ test, chạy coverage, ghi `specs/ut/<entity>.md` và `specs/ut/coverage/`.
   🚦 Đủ test và coverage backend ≥ 80%.
5. **Nghiệm thu** — người điều phối chạy Checkpoint của phase. Đồng ý → ghi nhật ký → commit.

## Quy tắc

- Mỗi cổng đạt hoặc trượt đều thêm một dòng vào `specs/logs/journal.md`: `YYYY-MM-DD | Bước/Cổng | PASS/FAIL/CHANGE | Lý do | Commit`.
- Gặp lỗi thiết kế hoặc yêu cầu mới: dừng, chuyển sang skill `change-request`. Không sửa ngầm trong code.
- AI làm sai (kể cả Dev sai): ghi nhật ký và sửa `.claude/agents/`, `.claude/skills/` hoặc `specs/principles.md` để lỗi không lặp lại.
- Báo cáo cuối mỗi cổng: đã làm gì, lệnh đã chạy + kết quả, bước kế tiếp.
