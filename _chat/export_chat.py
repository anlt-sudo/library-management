#!/usr/bin/env python3
"""Export toàn bộ chat log Claude Code của dự án vào _chat/.

Mỗi phiên có một thư mục con _chat/<tên phiên>/ gồm:
- <tên phiên>.md : bản đọc được, sinh tự động từ .jsonl (không sửa tay).
- raw/           : bản gốc .jsonl + thư mục tool-results + subagents, chép nguyên byte (không cắt xóa).
- <tên phiên>_sub-<id>.md : transcript subagent (nếu có).
Ngoài ra _chat/index.md là bảng ánh xạ phiên ↔ tệp ↔ vai.

Nguồn gồm dự án này và phiên "không flow" ở ~/library-noflow (phục vụ so sánh).
Subagent (nếu có) nằm ở <phiên>/subagents/*.jsonl và được export thành tệp riêng.

Chạy lại trước khi nộp:  python3 _chat/export_chat.py
"""
import json
import shutil
import sys
from datetime import datetime
from pathlib import Path
from zoneinfo import ZoneInfo

PROJECTS = Path.home() / ".claude/projects"
SOURCES = [
    PROJECTS / "-Users-anlt-du3-ai-library-management",
    PROJECTS / "-Users-anlt-library-management-library-management",  # dự án chuyển thư mục từ 2026-12-09
    PROJECTS / "-Users-anlt-library-noflow",  # phiên "không flow": tên phiên có tiền tố noflow_
]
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
    "13f23c4b": ("2026-12-02_10_qa-questions", "Soạn câu hỏi làm rõ RD từ đề bài (chỉ hỏi đáp, không sửa code)"),
    "cbb00c9c": ("2026-12-03_01_qa-questions", "Soạn câu hỏi gửi người ra đề từ product.md (chỉ hỏi đáp)"),
    "3a5613bd": ("2026-12-03_02_qa-questions", "Soạn câu hỏi nghiệp vụ và thang chấm điểm (chỉ hỏi đáp)"),
    "603910b2": ("2026-12-03_03_submission", "Hướng dẫn nộp bài, đo so sánh không flow / có flow (evaluation.md)"),
    "93ef01ac": ("2026-12-03_04_deliverables", "Cập nhật thư mục kết quả: README, _chat/, comparison, journal"),
    "46114b50": ("2026-12-03_05_guide", "Hướng dẫn nạp seed, test BR-03 và clock giả, bin/obj/target, đổi cấu trúc _chat/"),
    "5565a615": ("2026-12-09_01_change-request", "/change-request năm xuất bản + bỏ phân trang: RD/BD/DD, /lite-tasks, /add-entity book (T128–T146)"),
    "25ac713d": ("2026-12-09_02_reviewer", "/review-entity member, book (bị ngắt giữa chừng)"),
    "37306593": ("2026-12-09_03_reviewer", "/review-entity book, member, loan; ghi kết quả review vào journal"),
    "7a414151": ("2026-12-09_04_logs", "Ghi log kết quả review vào journal"),
    "f64924fb": ("2026-12-09_05_logs", "Export chat log theo từng phiên"),
    # Phiên "không flow" (thư mục ~/library-noflow, ngoài repo)
    "5a965877": ("noflow_2026-12-02_01_build", "Không flow: một câu giao, AI tự làm toàn bộ"),
    "1355f39b": ("noflow_2026-12-02_02_fix", "Không flow: người điều phối nhờ sửa lỗi container api (12-02) và thêm coverlet (12-03)"),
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


def export(path, name, desc, raw_rel, session, rows):
    lines, start, end = render(path)
    header = (
        f"# Chat log {name}\n\n"
        f"- Phiên: `{path.stem}`\n- Nội dung: {desc}\n"
        f"- Thời gian: {start:%Y-%m-%d %H:%M} → {end:%Y-%m-%d %H:%M} (giờ VN)\n"
        f"- Bản gốc: [{raw_rel}]({raw_rel})\n"
        f"- Sinh tự động bởi `export_chat.py`, không sửa tay.\n"
    )
    (OUT / session / f"{name}.md").write_text(header + "\n\n" + "\n\n".join(lines) + "\n", encoding="utf-8")
    rows.append((start, session, name, path.stem, desc))


def main():
    rows, unknown, subagents = [], [], 0
    for src in SOURCES:
        if not src.is_dir():
            print(f"Không thấy thư mục nguồn {src}", file=sys.stderr)
            continue
        for f in sorted(src.glob("*.jsonl")):
            sid = f.stem
            start = render(f)[1]
            if start is None:  # phiên rỗng, không có tin nhắn
                continue
            name, desc = SESSIONS.get(sid[:8], (None, "Chưa phân loại"))
            if name is None:
                name = f"{start:%Y-%m-%d}_xx_{sid[:8]}"
                unknown.append(name)

            raw_dir = OUT / name / "raw"
            raw_dir.mkdir(parents=True, exist_ok=True)
            shutil.copy2(f, raw_dir / f.name)
            if (src / sid).is_dir():
                shutil.copytree(src / sid, raw_dir / sid, dirs_exist_ok=True)
            export(f, name, desc, f"raw/{f.name}", name, rows)

            for sa in sorted((src / sid / "subagents").glob("*.jsonl")):
                if render(sa)[1] is None:
                    continue
                subagents += 1
                export(sa, f"{name}_sub-{sa.stem}", f"Subagent của {name}", f"raw/{sid}/subagents/{sa.name}", name, rows)

    rows.sort()
    index = ["# Chat log — danh mục phiên", "",
             "Sinh bởi `export_chat.py`. Mỗi phiên là một thư mục con: bản đọc được `<phiên>/<phiên>.md`, "
             "bản gốc không chỉnh sửa trong `<phiên>/raw/` (phiên `noflow_*` là phiên \"không flow\" ở `~/library-noflow`).", "",
             "| # | Bắt đầu (giờ VN) | Tệp | Phiên | Nội dung |", "|---|---|---|---|---|"]
    for i, (start, session, name, sid, desc) in enumerate(rows, 1):
        index.append(f"| {i} | {start:%Y-%m-%d %H:%M} | [{session}/{name}.md]({session}/{name}.md) | `{sid}` | {desc} |")
    index += ["", f"Tổng: {len(rows)} tệp, trong đó {subagents} transcript subagent."]
    (OUT / "index.md").write_text("\n".join(index) + "\n", encoding="utf-8")

    print(f"Đã export {len(rows)} tệp ({subagents} subagent) vào {OUT}")
    if unknown:
        print("Phiên chưa phân loại (thêm vào SESSIONS):", ", ".join(unknown), file=sys.stderr)


if __name__ == "__main__":
    main()
