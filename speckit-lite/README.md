# speckit-lite

Bản rút gọn của [github/spec-kit](https://github.com/github/spec-kit), chuyên cho việc **xây một ứng dụng mới hoàn toàn (greenfield)** với coding agent (Claude Code, Codex, Cursor, Gemini CLI, Copilot…).

Giữ phần cốt lõi của Spec-Driven Development: spec là nguồn sự thật, user story có ưu tiên và kiểm thử được độc lập, task có thứ tự, build theo lát cắt dọc. Bỏ hết phần "hạ tầng": CLI Python, hook/extension/preset, đánh số feature + git branch, script 3 ngôn ngữ.

## Luồng làm việc

```
/lite-init  →  /lite-spec  →  /lite-plan  →  /lite-tasks  →  /lite-build (lặp)
                   ▲                                              │
                   └────────── thêm tính năng: chạy lại ──────────┘
                     /lite-check (chỉ đọc, chạy lúc nào cũng được)
```

| Lệnh | Làm gì | Tạo ra |
|------|--------|--------|
| `/lite-init [tên + nguyên tắc]` | Đặt tên app, pitch một câu, 3–6 nguyên tắc; nối `AGENTS.md` | `specs/principles.md` |
| `/lite-spec <ý tưởng>` | Ý tưởng → spec sản phẩm (WHAT/WHY). Hỏi tối đa 5 câu cùng lúc, có đáp án gợi ý | `specs/product.md` |
| `/lite-plan [stack mong muốn]` | Chọn stack + lý do, cây thư mục thật, data model, interface, cách chạy/kiểm tra | `specs/architecture.md` |
| `/lite-tasks` | Chia task: Phase 0 skeleton → foundation → mỗi story một phase (MVP trước) → polish | `specs/tasks.md` |
| `/lite-build [next\|phase N\|T014\|all]` | Code từng phase, chạy test/checkpoint, đánh dấu `[X]`, dừng ở mỗi checkpoint | code + cập nhật spec |
| `/lite-check [focus]` | Rà chéo các file spec (và code nếu muốn): thiếu, mâu thuẫn, lệch | báo cáo, không sửa file |

## Cài đặt

```bash
git clone <repo-này> ~/speckit-lite
cd ~/projects/my-new-app        # thư mục trống hoặc repo mới
~/speckit-lite/install.sh . --agent claude
```

`--agent` nhận một hoặc nhiều giá trị, cách nhau bởi dấu phẩy:

| Agent | Cài vào | Gọi bằng |
|-------|---------|----------|
| `claude` | `.claude/skills/lite-*/SKILL.md` | `/lite-spec …` |
| `codex` | `.agents/skills/lite-*/SKILL.md` | `$lite-spec …` hoặc nhờ agent chạy skill |
| `cursor` | `.cursor/skills/lite-*/SKILL.md` | `/lite-spec …` |
| `copilot` | `.github/skills/lite-*/SKILL.md` | `/lite-spec …` |
| `gemini` | `.gemini/commands/lite-*.toml` | `/lite-spec …` |
| `generic` | chỉ thêm chỉ mục vào `AGENTS.md` | gõ `/lite-spec …`, agent tự đọc `.lite/commands/` |
| `all` | tất cả trừ generic | |

Lần nào cũng cài thêm `.lite/templates/` (sửa được để hợp phong cách của bạn), `.lite/commands/` (bản gốc của các lệnh) và tạo `specs/`. File đã có sẽ được giữ nguyên, trừ khi thêm `--force`.

## Ví dụ một vòng

```text
/lite-init  HabitHop — app theo dõi thói quen cho người bận rộn. Ràng buộc: chạy offline, 1 dev.
/lite-spec  Người dùng tạo thói quen, check-in hằng ngày, xem chuỗi ngày liên tiếp và nhận nhắc nhở.
            → agent hỏi 3 câu (vd. có cần tài khoản không?) → trả lời "Q1: B, Q2: A, Q3: ok"
/lite-plan  Expo + TypeScript, lưu local SQLite, chưa cần backend
/lite-tasks
/lite-build              # Phase 0: scaffold, chạy được, có test smoke
/lite-build              # Phase 1/2: US1 (MVP)…
/lite-check include code
```

Thêm tính năng sau khi đã có MVP:

```text
/lite-spec  Thêm đồng bộ giữa các thiết bị       # thêm US4, FR mới, không đánh số lại
/lite-plan  cần backend nhẹ cho sync              # cập nhật + ghi Decisions Log
/lite-tasks                                      # nối thêm phase, giữ nguyên các task đã [X]
/lite-build
```

## Khác gì so với spec-kit gốc

| spec-kit | speckit-lite | Lý do |
|----------|--------------|-------|
| `specify` CLI (Python, `uv`) | 1 script bash, không phụ thuộc | Chỉ cần copy file |
| Mỗi feature một thư mục `specs/NNN-x/` + git branch | Một bộ spec duy nhất cho cả app trong `specs/` | Greenfield = một sản phẩm; tính năng mới là thêm story |
| `constitution` | `init` (+ bộ nguyên tắc mặc định cho greenfield, + nối AGENTS.md) | Thay luôn extension agent-context |
| `specify` + `clarify` + `checklist` | `spec` (hỏi tối đa 5 câu, có tự kiểm tra chất lượng) | Một bước thay vì ba |
| `plan` → plan.md, research.md, data-model.md, contracts/, quickstart.md | `plan` → `architecture.md` | Một file dễ đọc, dễ giữ cho đúng |
| `tasks` | `tasks` + **Phase 0 Walking Skeleton** bắt buộc, checkpoint mỗi phase | Dự án mới phải chạy được trước khi có tính năng |
| `implement` (chạy hết) | `build` (mặc định một phase rồi dừng) | Người xem app chạy thật ở mỗi lát cắt |
| `analyze`, `converge` | `check` (chỉ đọc, có thể soi cả code) | Gộp kiểm tra nhất quán và kiểm tra lệch code |
| Hook/extension/preset ở mọi lệnh | Không có | ~30% nội dung prompt gốc chỉ để xử lý hook |

Giữ nguyên từ bản gốc: user story P1/P2/P3 với *Independent test* và Given/When/Then; giới hạn câu hỏi làm rõ, có bảng phương án; success criteria đo được và không dính công nghệ; format task `- [ ] T001 [P] [US1] … — path`; task trích dẫn `Entity.field` từ data model thay vì chép lại quy tắc.

## Cấu trúc kit

```
speckit-lite/
├── install.sh
├── commands/        # init, spec, plan, tasks, build, check (prompt cho agent)
└── templates/       # principles, product, architecture, tasks
```

Prompt cho agent viết bằng tiếng Anh (agent làm theo ổn định hơn), nhưng tài liệu sinh ra sẽ theo ngôn ngữ bạn dùng khi gõ lệnh.

## Giấy phép

Ý tưởng và cấu trúc dựa trên github/spec-kit (MIT License).
