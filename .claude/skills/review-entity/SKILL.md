---
name: review-entity
description: Reviewer review một entity (book, member, loan) và ghi specs/review/<entity>.md. Chỉ chạy ở phiên riêng, mở bằng claude --settings .claude/settings.reviewer.json.
---

## Đầu vào

```text
$ARGUMENTS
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
