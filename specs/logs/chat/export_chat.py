#!/usr/bin/env python3
"""Export toàn bộ chat log Claude Code của dự án vào specs/logs/chat/.

- raw/      : bản gốc .jsonl + thư mục tool-results, chép nguyên byte (không cắt xóa).
- <tên>.md  : bản đọc được, sinh tự động từ .jsonl (không sửa tay).
- index.md  : bảng ánh xạ phiên ↔ tệp ↔ vai.

Chạy lại trước khi nộp:  python3 specs/logs/chat/export_chat.py
"""
import json
import shutil
import sys
from datetime import datetime
from pathlib import Path
from zoneinfo import ZoneInfo

SRC = Path.home() / ".claude/projects/-Users-anlt-du3-ai-library-management"
OUT = Path(__file__).resolve().parent
TZ = ZoneInfo("Asia/Ho_Chi_Minh")

# id (8 ký tự đầu) -> (tên tệp, mô tả). Phiên mới chưa có ở đây được đặt tên tự động.
SESSIONS = {
    "64c75c4e": ("2026-11-30_01_setup", "Thiết lập thư mục .ai / quy trình"),
    "c12e93c8": ("2026-12-01_01_ba-architect", "/lite-init, viết RD/BD"),
    "08803fe1": ("2026-12-01_02_hook-test", "Thử hook chặn ghi tệp"),
    "c1cbd522": ("2026-12-01_03_hook-test", "Thử hook chặn ghi tệp"),
    "846748e1": ("2026-12-01_04_hook-test", "Thử hook chặn ghi tệp"),
    "8aaa5171": ("2026-12-01_05_hook-test", "Thử hook chặn ghi tệp"),
    "0d1acb71": ("2026-12-01_06_dev", "lite-build phase 1"),
    "99917c42": ("2026-12-01_07_dev", "lite-build phase 2"),
    "ce5d7e6d": ("2026-12-01_08_dev", "lite-build phase 3"),
    "6084a469": ("2026-12-02_01_reviewer", "/review-entity"),
    "015760e1": ("2026-12-02_02_dev", "T084–T085"),
    "2f6ca341": ("2026-12-02_03_dev", "lite-build phase 5"),
    "b8e2b515": ("2026-12-02_04_dev", "lite-build phase 6"),
    "7e3423a2": ("2026-12-02_05_change-request", "/change-request"),
    "279baf5d": ("2026-12-02_06_dev", "lite-build phase 7"),
    "5312bd19": ("2026-12-02_07_dev", "Sửa lỗi theo log được dán vào"),
    "9d50fe6c": ("2026-12-02_08_change-request", "/change-request"),
    "ddc4ad39": ("2026-12-02_09_logs", "Kiểm tra và export chat log"),
}


def local(ts):
    return datetime.fromisoformat(ts.replace("Z", "+00:00")).astimezone(TZ)


def fence(text, lang=""):
    # Fence dài hơn mọi chuỗi ` trong nội dung để không vỡ Markdown.
    n = 3
    while "`" * n in text:
        n += 1
    return f"{'`' * n}{lang}\n{text}\n{'`' * n}"


def details(summary, body):
    return f"<details><summary>{summary}</summary>\n\n{body}\n\n</details>"


def as_text(content):
    if isinstance(content, str):
        return content
    parts = []
    for c in content or []:
        if c.get("type") == "text":
            parts.append(c.get("text", ""))
        elif c.get("type") == "image":
            parts.append("[ảnh]")
        else:
            parts.append(json.dumps(c, ensure_ascii=False))
    return "\n".join(parts)


def render(path):
    lines, start, end = [], None, None
    for raw in path.open(encoding="utf-8"):
        try:
            d = json.loads(raw)
        except json.JSONDecodeError:
            continue
        kind = d.get("type")
        if kind not in ("user", "assistant"):
            continue
        ts = d.get("timestamp")
        if ts:
            start = start or local(ts)
            end = local(ts)
        stamp = local(ts).strftime("%Y-%m-%d %H:%M:%S") if ts else ""
        content = d["message"].get("content")
        if isinstance(content, str):
            content = [{"type": "text", "text": content}]
        for c in content or []:
            t = c.get("type")
            if kind == "user" and t == "text":
                who = "Meta" if d.get("isMeta") else "Người dùng"
                lines.append(f"### 🧑 {who} · {stamp}\n\n{fence(c['text'])}")
            elif kind == "user" and t == "tool_result":
                err = " (lỗi)" if c.get("is_error") else ""
                lines.append(details(f"Kết quả tool{err}", fence(as_text(c.get("content")))))
            elif t == "text":
                lines.append(f"### 🤖 Claude · {stamp}\n\n{c['text']}")
            elif t == "thinking":
                if c.get("thinking"):
                    lines.append(details("Suy nghĩ", fence(c["thinking"])))
            elif t == "tool_use":
                args = json.dumps(c.get("input"), ensure_ascii=False, indent=2)
                lines.append(details(f"🔧 {c.get('name')}", fence(args, "json")))
            else:
                lines.append(fence(json.dumps(c, ensure_ascii=False)))
    return lines, start, end


def main():
    raw_dir = OUT / "raw"
    raw_dir.mkdir(exist_ok=True)
    rows, unknown = [], []
    for f in sorted(SRC.glob("*.jsonl")):
        sid = f.stem
        lines, start, end = render(f)
        name, desc = SESSIONS.get(sid[:8], (None, "Chưa phân loại"))
        if name is None:
            name = f"{start:%Y-%m-%d}_xx_{sid[:8]}"
            unknown.append(name)

        shutil.copy2(f, raw_dir / f.name)
        if (SRC / sid).is_dir():
            shutil.copytree(SRC / sid, raw_dir / sid, dirs_exist_ok=True)

        header = (
            f"# Chat log {name}\n\n"
            f"- Phiên: `{sid}`\n- Nội dung: {desc}\n"
            f"- Thời gian: {start:%Y-%m-%d %H:%M} → {end:%Y-%m-%d %H:%M} (giờ VN)\n"
            f"- Bản gốc: [raw/{f.name}](raw/{f.name})\n"
            f"- Sinh tự động bởi `export_chat.py`, không sửa tay.\n"
        )
        (OUT / f"{name}.md").write_text(header + "\n\n" + "\n\n".join(lines) + "\n", encoding="utf-8")
        rows.append((start, name, sid, desc))

    rows.sort()
    index = ["# Chat log — danh mục phiên", "",
             "Sinh bởi `export_chat.py`. Bản gốc không chỉnh sửa nằm trong `raw/`.", "",
             "| # | Bắt đầu (giờ VN) | Tệp | Phiên | Nội dung |", "|---|---|---|---|---|"]
    for i, (start, name, sid, desc) in enumerate(rows, 1):
        index.append(f"| {i} | {start:%Y-%m-%d %H:%M} | [{name}.md]({name}.md) | `{sid}` | {desc} |")
    (OUT / "index.md").write_text("\n".join(index) + "\n", encoding="utf-8")

    print(f"Đã export {len(rows)} phiên vào {OUT}")
    if unknown:
        print("Phiên chưa phân loại (thêm vào SESSIONS):", ", ".join(unknown), file=sys.stderr)


if __name__ == "__main__":
    main()
