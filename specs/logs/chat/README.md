# Chat log

Export toàn bộ thread chat của **mọi phiên** làm việc với AI, không cắt xóa, khi nộp bài.

- `raw/`: bản gốc Claude Code ghi ở `~/.claude/projects/-Users-anlt-du3-ai-library-management/` (`<phiên>.jsonl` và thư mục `tool-results/`), chép nguyên byte.
- `YYYY-MM-DD_<số phiên>_<vai>.md`: bản đọc được, sinh tự động từ `raw/` bằng `export_chat.py` (vd. `2026-12-01_06_dev.md`, `2026-12-02_01_reviewer.md`).
- `index.md`: danh mục phiên ↔ tệp ↔ nội dung, để đối chiếu với nhật ký.
- Phiên Reviewer luôn là tệp riêng để chứng minh tách khỏi phiên Dev.
- Cách export: `python3 specs/logs/chat/export_chat.py`. Chạy lại trước khi nộp; phiên mới thì thêm vào `SESSIONS` trong script. Không sửa tay tệp export.
- Nhật ký (`../journal.md`) phải khớp với chat log; không khớp thì bị giới hạn điểm.
