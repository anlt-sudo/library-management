# Chat log

Export toàn bộ thread chat của **mọi phiên** làm việc với AI, không cắt xóa, khi nộp bài. Gồm phiên có flow (dự án này), phiên "không flow" ở `~/library-noflow` (phục vụ [so sánh](../specs/logs/comparison.md)) và transcript subagent nếu có.

- Mỗi phiên là **một thư mục con** `YYYY-MM-DD_<số phiên>_<vai>/` (vd. `2026-12-01_06_dev/`, `2026-12-02_01_reviewer/`). Phiên "không flow" có tiền tố `noflow_`.
- `<phiên>/raw/`: bản gốc Claude Code ghi ở `~/.claude/projects/-Users-anlt-du3-ai-library-management/` (`<id>.jsonl`, thư mục `tool-results/` và `subagents/`), chép nguyên byte. Phiên "không flow" lấy từ `~/.claude/projects/-Users-anlt-library-noflow/`.
- `<phiên>/<phiên>.md`: bản đọc được, sinh tự động từ `raw/` bằng `export_chat.py`. Transcript subagent là `<phiên>/<phiên>_sub-<id>.md`.
- `index.md`: danh mục phiên ↔ tệp ↔ nội dung, để đối chiếu với nhật ký.
- Phiên Reviewer luôn là tệp riêng để chứng minh tách khỏi phiên Dev.
- Cách export: `python3 _chat/export_chat.py`. Chạy lại trước khi nộp; phiên mới thì thêm vào `SESSIONS` trong script (script in cảnh báo nếu còn phiên chưa phân loại). Không sửa tay tệp export.
- **Subagent:** hiện chưa có thư mục `subagents/` nào trong `~/.claude/projects/` (kiểm bằng `find ~/.claude/projects -type d -name subagents`), nên chưa có tệp `_sub-`. Nếu sau này có, script tự export; chỉ cần chạy lại.
- Phiên đang chạy chỉ được export đến thời điểm chạy script; chạy lại sau phiên cuối.
- Nhật ký (`../specs/logs/journal.md`) phải khớp với chat log; không khớp thì bị giới hạn điểm.
