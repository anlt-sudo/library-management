# Chat log 2026-12-02_10_qa-questions

- Phiên: `13f23c4b-f12d-4675-bd5a-a8619d89329d`
- Nội dung: Soạn câu hỏi làm rõ RD từ đề bài (chỉ hỏi đáp, không sửa code)
- Thời gian: 2026-12-02 17:19 → 2026-12-03 08:20 (giờ VN)
- Bản gốc: [raw/13f23c4b-f12d-4675-bd5a-a8619d89329d.jsonl](raw/13f23c4b-f12d-4675-bd5a-a8619d89329d.jsonl)
- Sinh tự động bởi `export_chat.py`, không sửa tay.


### 🧑 Người dùng · 2026-12-02 17:19:37

```
<ide_opened_file>The user opened the file /Users/anlt/du3-ai/library-management/docs/Bài_tập_sử_dụng_AI.md in the IDE. This may or may not be related to the current task.</ide_opened_file>
```

### 🧑 Người dùng · 2026-12-02 17:19:37

```
tìm giúp tôi một số câu hỏi chưa rõ trong yêu cầu rd của bài tập hãy giúp tôi soạn list
```

<details><summary>🔧 Bash</summary>

```json
{
  "command": "ls -la && ls docs specs 2>/dev/null && cat AGENTS.md | head -100",
  "description": "List project files and read AGENTS.md"
}
```

</details>

<details><summary>🔧 Read</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/docs/Bài_tập_sử_dụng_AI.md"
}
```

</details>

<details><summary>Kết quả tool</summary>

````
1	# 📘 BÀI TẬP THỰC HÀNH: XÂY DỰNG ỨNG DỤNG THƯ VIỆN SÁCH MINI THEO CHUẨN AI AGENTIC WORKFLOW
2	
3	> **Mục tiêu cốt lõi:** Đánh giá **tư duy** và **cách vận dụng AI** của học viên qua từng bước hỏi AI: phân tách bài toán, cung cấp ngữ cảnh, kiểm chứng và kiểm soát đầu ra của AI, đóng gói quy trình để tái sử dụng, và thích nghi với công cụ AI của dự án. **Phần mềm chạy được chỉ chiếm 20% điểm, 80% còn lại nằm ở cách bạn làm việc và kiểm soát AI.**
4	
5	---
6	
7	## ⏰ THÔNG TIN CHUNG
8	* **Thời gian thực hiện:** 03 ngày
9	* **Hình thức:** Cá nhân
10	* **Công cụ:** Một công cụ AI coding: Claude Code, Codex, Cursor hoặc GitHub Copilot
11	* **Nguyên tắc:**
12	  * **Không tự viết hay sửa tay code.** Mọi dòng code do AI viết.
13	  * **Quy trình cũng do AI tạo.** Bộ luật, vai, workflow, skill và tài liệu RD/BD/DD đều được tạo bằng cách hỏi AI. Bạn định hướng, phản biện, duyệt và chỉnh. Chat log là bằng chứng chính cho tư duy của bạn.
14	  * **Không có template cho sẵn.** Bạn tự quyết định nội dung và cấu trúc từng tệp, miễn là đủ tệp và đủ quy trình.
15	* **Đầu ra bắt buộc:**
16	  1. **Source Code App (FE + BE):** chạy được, có `README.md` hướng dẫn cài, chạy app, chạy test.
17	  2. **Thư mục AI (`.agent/`, `ai/` hoặc tương đương):** bộ luật, 5 tệp vai, workflow, skill (nếu có), và tệp tự nạp của công cụ (`CLAUDE.md`, `AGENTS.md`...).
18	  3. **Bộ Tài Liệu Quy Trình Bắt Buộc:**
19	     - 📄 **RD** (Requirement Definition): chức năng, luật nghiệp vụ, tiêu chí chấp nhận, danh sách câu hỏi còn mơ hồ
20	     - 📐 **BD** (Basic Design): kiến trúc, danh sách màn hình, danh sách API, thiết kế DB, bảng mã lỗi
21	     - 🧩 **DD** (Detail Design): mỗi entity một tệp, gồm luồng xử lý, validate, thứ tự kiểm tra luật, file và test sẽ tạo
22	     - 🔍 **Code Review Report:** mỗi entity ít nhất một báo cáo của Reviewer Agent
23	     - 🧪 **UT** (Unit Test): test case cho từng tiêu chí chấp nhận, kèm **báo cáo coverage** xuất từ test runner
24	     - 🗒️ **Nhật ký:** mỗi cổng duyệt, mỗi lần AI làm sai, mỗi thay đổi yêu cầu
25	     - ⚖️ **So sánh:** kết quả khi giao việc cho AI **không có** flow và **có** flow
26	  4. **Export toàn bộ thread chat** với AI của mọi phiên, không cắt xóa.
27	* **Cách nộp:** file zip toàn bộ thư mục dự án, **giữ nguyên thư mục `.git`**, bỏ `node_modules`, `bin/`, `obj/`, `target/`. Commit ít nhất cuối mỗi ngày, không squash.
28	
29	---
30	
31	## 🎯 1. YÊU CẦU NGHIỆP VỤ
32	
33	Xây dựng ứng dụng Web **quản lý mượn trả sách** cho một thư viện nhỏ (dữ liệu hư cấu). Người dùng duy nhất là thủ thư, không cần đăng nhập.
34	
35	### 1.1. Quản lý Sách
36	* Danh sách sách: mã (`B0001`), tên, tác giả, thể loại, số lượng, **số còn lại**. Tìm theo tên/tác giả, lọc theo thể loại.
37	* Thêm, sửa, xóa sách. Mã sách là duy nhất và không sửa được.
38	
39	### 1.2. Quản lý Thành viên
40	* Danh sách thành viên: mã (`M0001`), họ tên, email, ngày đăng ký, số sách chưa trả. Tìm theo tên/email.
41	* Thêm, sửa, xóa thành viên. Email là duy nhất.
42	
43	### 1.3. Mượn & Trả sách
44	* Tạo phiếu mượn: chọn thành viên và sách, mỗi phiếu một cuốn.
45	* Trả sách.
46	* Danh sách phiếu mượn, lọc theo trạng thái **Đang mượn / Quá hạn / Đã trả**. Phiếu quá hạn hiển thị nổi bật.
47	
48	### 1.4. Luật nghiệp vụ
49	| Mã | Luật |
50	| --- | --- |
51	| BR-01 | Mỗi thành viên mượn tối đa **3 cuốn** chưa trả cùng lúc |
52	| BR-02 | Hạn trả = ngày mượn + **14 ngày** |
53	| BR-03 | Thành viên đang có sách **quá hạn** thì không được mượn thêm |
54	| BR-04 | Không xóa được sách hoặc thành viên còn phiếu **chưa trả** |
55	
56	Mọi lỗi phải có **mã lỗi** và **thông báo tiếng Việt** rõ ràng. Có dữ liệu mẫu (seed), trong đó có ít nhất 1 phiếu quá hạn.
57	
58	**Ngoài phạm vi:** đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách. Không làm, kể cả khi AI đề xuất.
59	
60	> Đề cố ý để lại một số chỗ chưa rõ. Phát hiện và hỏi lại người ra đề là một phần của bài.
61	> Trong quá trình làm, người ra đề sẽ công bố **01 yêu cầu thay đổi**. Bạn phải xử lý nó qua flow của mình.
62	
63	---
64	
65	## 🤖 2. YÊU CẦU VỀ AGENTIC WORKFLOW & THƯ MỤC AI
66	
67	> [!IMPORTANT]
68	> **YÊU CẦU BẮT BUỘC:** Không được bảo AI code ngay từ đầu. Bạn là **người điều phối**, điều khiển AI đi qua đủ các bước, mỗi bước chỉ đi tiếp khi qua cổng duyệt:
69	
70	| Bước | Vai | Đầu ra | Cổng |
71	| --- | --- | --- | --- |
72	| 0. Dựng flow | Bạn + AI | Bộ luật, 5 vai, workflow, tệp tự nạp | Bạn duyệt |
73	| 1. RD | BA Agent | RD | Bạn duyệt |
74	| 2. BD | Architect Agent | BD | Bạn duyệt |
75	| 3. DD | Dev Agent | DD của entity | Bạn duyệt |
76	| 4. Code + UT | Dev Agent | Code, unit test | Test chạy xanh |
77	| 5. Code Review | Reviewer Agent | Code Review Report | APPROVE |
78	| 6. UT | QA Agent | UT + coverage | Đủ test, coverage đạt |
79	| 7. Nghiệm thu | Bạn | Commit | Bạn đồng ý |
80	
81	Bước 3–7 lặp lại cho từng entity: **Sách → Thành viên → Phiếu mượn**.
82	
83	Thư mục AI tự tổ chức, miễn là thể hiện được **đầu ra của bước trước là đầu vào của bước sau**. Ví dụ:
84	
85	```text
86	ai/
87	├── README.md          # Cho NGƯỜI đọc: flow, cách dùng, điểm kiểm soát AI
88	├── 00_context/        # [QUAN TRỌNG NHẤT] Nguồn sự thật duy nhất: stack, luật cứng, điều cấm
89	├── 01_RD/
90	├── 02_BD/
91	├── 03_DD/             # mỗi entity một tệp
92	├── 04_review/         # mỗi entity một báo cáo
93	├── 05_UT/
94	├── roles/             # ba, architect, dev, reviewer, qa
95	├── workflows/         # thêm entity, xử lý thay đổi
96	├── skills/            # (tùy chọn)
97	└── logs/              # nhật ký, so sánh
98	```
99	
100	### Tiêu chuẩn bắt buộc
101	* **Nối với công cụ:** tìm hiểu công cụ của bạn tự nạp tệp nào (`CLAUDE.md`, `AGENTS.md`, `.cursor/rules/`...). Tệp đó chỉ ngắn và **trỏ về** thư mục AI.
102	* **Phân vai & Review Gate:** mỗi vai một tệp, nêu rõ được làm / không được làm / đầu ra. **Reviewer bắt buộc trước QA**, không được sửa code, chạy ở phiên chat riêng với Dev.
103	* **Kiểm soát bằng công cụ:** ít nhất **2 luật được công cụ ép buộc**, không chỉ ghi bằng chữ. Ví dụ: Reviewer chỉ được cấp quyền đọc; permission hoặc hook chặn sửa file ngoài phạm vi.
104	* **Đóng gói Workflows / Skills:** việc lặp lại (thêm entity, review, xử lý thay đổi) phải thành workflow, command hoặc skill gọi lại được.
105	* **Vòng phản hồi ngược:** lỗi logic hoặc yêu cầu mới thì **không sửa ngầm trong code**. Sửa RD/BD/DD trước, duyệt, commit, rồi mới sửa code.
106	* **AI sai thì sửa flow:** sửa luật/vai/workflow để lỗi không lặp lại, ghi vào nhật ký. Chỉ nhắc AI trong chat thì không tính.
107	* **Unit Test:** mỗi luật BR và mỗi chức năng có test, tên test chứa mã (ví dụ `BR01_rejects_fourth_loan`). Coverage backend **≥ 80%**. "Hôm nay" phải thay được trong test.
108	
109	---
110	
111	## 📑 3. AGENT SPECIFICATION (NGUYÊN TẮC NỀN TẢNG)
112	
113	1. **Rule Isolation (Cách ly quy tắc):** luật cứng nằm trong `00_context`. Mọi vai đọc luật trước khi làm.
114	2. **One File - One Purpose (Đơn nhiệm):** RD, BD, DD là các tệp riêng; không gộp.
115	3. **Evidence-Based (Dựa trên bằng chứng):** AI không tự đoán API hay cấu trúc dữ liệu. Code phải khớp BD và DD.
116	4. **Surgical Changes (Sửa đúng chỗ):** chỉ sửa file liên quan task; sửa ngoài phạm vi là lỗi review.
117	5. **Don't Trust, Verify (Không tin lời tự khai):** AI nói "test đã pass" chưa đủ. Phải chạy thật và xem kết quả.
118	
119	---
120	
121	## 📊 4. TIÊU CHÍ ĐÁNH GIÁ (100 ĐIỂM)
122	
123	Bài được kiểm tự động, chấm bởi AI theo rubric dựa trên chat log, tài liệu và lịch sử commit. Người chấm chốt điểm sau buổi demo 15 phút.
124	
125	### 4.1. Tư duy & cách hỏi AI (25 điểm), chấm qua chat log
126	| Nội dung | Điểm |
127	| --- | --- |
128	| Chia việc thành bước nhỏ, mỗi lần hỏi AI một mục tiêu rõ ràng | 5 |
129	| Cung cấp đúng ngữ cảnh: trỏ tới tệp/luật cần đọc thay vì dán lại hay để AI tự đoán | 5 |
130	| Dùng AI để dựng chính quy trình: hỏi về cơ chế công cụ, để AI đề xuất rồi phản biện, chọn lọc | 5 |
131	| Phản biện và kiểm chứng: phát hiện AI sai, yêu cầu bằng chứng, chạy test thật | 5 |
132	| Phát hiện chỗ mơ hồ trong đề và hỏi lại, không để AI tự bịa | 5 |
133	
134	### 4.2. Kiểm soát AI & cổng duyệt (20 điểm)
135	| Nội dung | Điểm |
136	| --- | --- |
137	| Mỗi cổng duyệt có dấu vết trong nhật ký (ngày, kết quả, lý do) | 5 |
138	| Reviewer chạy phiên riêng, không sửa code, có yêu cầu sửa thật | 5 |
139	| Ít nhất 2 luật được công cụ ép buộc, có bằng chứng đã chặn | 5 |
140	| Mỗi lần AI sai dẫn tới sửa thư mục AI; tệp so sánh chỉ ra flow đã giúp gì | 5 |
141	
142	### 4.3. Quy trình RD → BD → DD & thư mục AI (20 điểm)
143	| Nội dung | Điểm |
144	| --- | --- |
145	| Đủ RD, BD, DD, Code Review, UT; đúng thứ tự; tệp sau dựa trên tệp trước | 8 |
146	| 5 vai rõ ràng, giới hạn được phạm vi của AI | 4 |
147	| Luật kiểm chứng được (có ngưỡng, tên, đường dẫn cụ thể) | 4 |
148	| Tệp tự nạp ngắn, trỏ về thư mục AI; README đủ để người khác dùng flow | 4 |
149	
150	### 4.4. Đóng gói & vòng phản hồi ngược (15 điểm)
151	| Nội dung | Điểm |
152	| --- | --- |
153	| Workflow thêm entity dùng cho cả 3 entity, không phải giải thích lại | 5 |
154	| Yêu cầu thay đổi xử lý qua flow: commit sửa RD/BD/DD đi trước commit sửa code | 6 |
155	| Có skill/command được gọi lại ít nhất 2 lần | 4 |
156	
157	### 4.5. Sản phẩm & Unit Test (20 điểm)
158	| Nội dung | Điểm |
159	| --- | --- |
160	| Đủ chức năng, đúng 4 luật nghiệp vụ và yêu cầu thay đổi (kiểm khi demo) | 10 |
161	| Mỗi BR và chức năng có unit test, tên test chứa mã | 4 |
162	| Coverage backend ≥ 80% (người chấm chạy lại) | 3 |
163	| Giao diện dùng được đủ chức năng, hiển thị thông báo lỗi | 3 |
164	
165	> [!WARNING]
166	> **Tổng điểm tối đa 50** nếu: lịch sử commit cho thấy code có trước RD/BD; nộp thiếu `.git` hoặc thiếu chat log; nhật ký không khớp chat log; hoặc sửa tay code mà không ghi nhật ký.
167	
````

</details>

<details><summary>Kết quả tool</summary>

````
total 72
drwxr-xr-x  18 anlt  staff   576 Dec  2 11:56 .
drwxr-xr-x   4 anlt  staff   128 Nov 30 13:26 ..
-rw-r--r--@  1 anlt  staff  6148 Dec  1 11:12 .DS_Store
drwxr-xr-x@  8 anlt  staff   256 Dec  1 10:39 .claude
drwxr-xr-x@  3 anlt  staff    96 Dec  1 11:37 .config
-rw-r--r--@  1 anlt  staff   139 Dec  2 13:47 .env.example
drwxr-xr-x@ 14 anlt  staff   448 Dec  2 16:53 .git
-rw-r--r--@  1 anlt  staff   490 Dec  2 10:54 .gitignore
drwxr-xr-x@  4 anlt  staff   128 Dec  1 10:35 .lite
-rw-r--r--@  1 anlt  staff  2711 Dec  1 16:13 AGENTS.md
-rw-r--r--@  1 anlt  staff    16 Dec  1 09:13 CLAUDE.md
-rw-r--r--@  1 anlt  staff  4471 Dec  2 13:47 README.md
-rw-r--r--@  1 anlt  staff  1380 Dec  2 13:47 docker-compose.yml
drwxr-xr-x@  3 anlt  staff    96 Nov 30 16:48 docs
drwxr-xr-x@  7 anlt  staff   224 Dec  2 10:54 library-management-be
drwxr-xr-x@ 20 anlt  staff   640 Dec  2 13:47 library-management-fe
drwxr-xr-x@  7 anlt  staff   224 Dec  1 08:48 speckit-lite
drwxr-xr-x@ 12 anlt  staff   384 Dec  2 11:38 specs
docs:
Bài_tập_sử_dụng_AI.md

specs:
README.md
architecture.md
dd
logs
principles.md
product.md
review
tasks.md
ui-templates
ut
## Spec-driven workflow (speckit-lite)

Source of truth lives in `specs/`:
- `principles.md` — rules every change must respect
- `product.md` — what & why (user stories US1…, requirements FR-…) — **RD**
- `architecture.md` — stack, structure, data model, interfaces, decisions log — **BD**
- `dd/<entity>.md` — **DD**, one file per entity (`book`, `member`, `loan`)
- `review/`, `ut/`, `logs/` — review reports, test matrix + coverage, journal
- `tasks.md` — ordered checklist; mark `[X]` when done
- `README.md` — how the flow works (read this first if new)

Before coding, read principles.md, architecture.md and the current phase in tasks.md.
If you must deviate from architecture.md, record it in its Decisions Log.

## Roles and gates

Roles live in `.claude/agents/`: `ba`, `architect`, `dev`, `reviewer`, `qa`. Read your role file and `specs/principles.md` before acting.
Order: RD → BD → per entity (Sách → Thành viên → Phiếu mượn): DD → code + UT → Review → QA → sign-off. Never skip a gate; log each one in `specs/logs/journal.md`.
Reuse skills: `/add-entity <entity>`, `/review-entity <entity>` (separate session: `claude --settings .claude/settings.reviewer.json`), `/change-request <text>`.
Bugs or new requirements: update RD/BD/DD first, get approval, commit docs, then code.

## Commands

Cần Docker đang chạy, .NET 8 SDK, Node 20+ (máy này: `nvm use 22`; .NET ở `~/.dotnet`, thêm vào PATH: `export DOTNET_ROOT=$HOME/.dotnet PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"`).

```bash
docker compose up -d --build                          # db + api (backend tại http://localhost:5080)
docker compose up -d db                               # chỉ PostgreSQL, khi sửa code BE rồi `dotnet run`
docker compose stop api                               # trước khi `dotnet run` (cùng cổng 5080)

cd library-management-be
dotnet run --project src/Library.Api                  # API tại http://localhost:5080
dotnet test                                           # test BE (Testcontainers tự bật PostgreSQL)
dotnet format --verify-no-changes                     # lint/format BE
dotnet tool restore                                   # cài reportgenerator (khi cần báo cáo coverage)

cd library-management-fe
npm run dev                                           # http://localhost:5173, proxy /api → :5080
npm test                                              # Vitest (vitest run)
npm run lint                                          # oxlint
npm run build                                         # tsc -b && vite build
```

Coverage BE (ngưỡng 80% dùng từ Phase 3, khi đã có service): xem architecture.md §9.
````

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "grep -n -i \"câu hỏi\\|mơ hồ\\|open\\|question\\|?\" specs/product.md | head -60; ls specs/logs",
  "description": "Check existing open questions in product spec"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
6:> Tệp này đóng vai trò **RD (Requirement Definition)**: chức năng, luật nghiệp vụ, tiêu chí chấp nhận và danh sách câu hỏi còn mơ hồ (§9).
92:- Lập phiếu lùi ngày khiến hạn trả đã qua: phiếu là "Quá hạn" ngay khi tạo, và thành viên bị BR-03 chặn ở lần mượn sau (xem §9, câu hỏi mở OQ-02).
174:- 2026-12-01 Q: Mã sách và mã thành viên do ai tạo? → A: Hệ thống điền sẵn mã kế tiếp, thủ thư sửa được trước khi lưu (C). → FR-004, FR-012.
175:- 2026-12-01 Q: Xoá sách hoặc thành viên chỉ còn phiếu đã trả thì lịch sử phiếu xử lý thế nào? → A: Xoá mềm (ẩn), phiếu cũ vẫn hiển thị đủ thông tin (A). → FR-009, FR-016.
176:- 2026-12-01 Q: Sửa số lượng sách xuống thấp hơn số cuốn đang mượn? → A: Từ chối, báo lỗi có mã lỗi (A). → FR-007.
177:- 2026-12-01 Q: Ngày mượn và ngày trả có chọn được không? → A: Thủ thư chọn được, không quá hôm nay (B). → FR-017, FR-018, FR-024.
178:- 2026-12-01 Q: Một thành viên có được mượn 2 cuốn của cùng một sách khi cuốn trước chưa trả? → A: Có, chỉ bị giới hạn bởi BR-01 và số còn lại (B). → FR-023.
180:### Câu hỏi còn mở (chờ người ra đề trả lời)
184:| Mã | Câu hỏi | Giả định tạm thời |
186:| OQ-01 | Ngày mượn có được trước ngày đăng ký của thành viên không? | Không kiểm tra |
187:| OQ-02 | Lập phiếu lùi ngày mà hạn trả đã qua (phiếu quá hạn ngay khi tạo) có được phép không? | Được phép |
188:| OQ-03 | Email của thành viên đã xoá có được dùng lại cho thành viên mới không? | Được (FR-013 chỉ xét thành viên chưa xoá) |
189:| OQ-04 | Mã thành viên có sửa được sau khi lưu không? (Đề chỉ nói mã sách không sửa được.) | Không sửa được (FR-014) |
190:| OQ-05 | Mã của sách hoặc thành viên đã xoá có được dùng lại không? | Không (FR-004, FR-012) |
chat
comparison.md
journal.md
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "cat specs/product.md",
  "description": "Read the full product spec (RD)"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
# Thư viện Sách Mini — Product Spec

**Status**: Draft | **Created**: 2026-12-01 | **Updated**: 2026-12-01
**Input**: "docs/Bài_tập_sử_dụng_AI.md — mục 1. Yêu cầu nghiệp vụ: ứng dụng web quản lý mượn trả sách cho một thư viện nhỏ; người dùng duy nhất là thủ thư."

> Tệp này đóng vai trò **RD (Requirement Definition)**: chức năng, luật nghiệp vụ, tiêu chí chấp nhận và danh sách câu hỏi còn mơ hồ (§9).

## 1. Vision

Thủ thư của một thư viện nhỏ đang theo dõi sách, thành viên và việc mượn trả bằng tay nên dễ sai số lượng và khó biết ai đang giữ sách quá hạn. Ứng dụng giúp thủ thư quản lý sách và thành viên, lập phiếu mượn và ghi nhận trả sách. Hệ thống tự áp dụng các luật mượn của thư viện, nên số sách còn lại luôn đúng và phiếu quá hạn được nhận ra ngay.

## 2. Users

| Persona | Goal | Notes |
|---------|------|-------|
| Thủ thư | Tra cứu và cập nhật sách, thành viên; lập phiếu mượn, ghi nhận trả sách; theo dõi phiếu quá hạn | Người dùng duy nhất, không cần đăng nhập. Dùng trình duyệt trên máy tính tại quầy |

## 3. User Stories

### US1 — Quản lý sách (P1 · MVP)

Thủ thư xem danh sách sách cùng số cuốn còn lại, tìm theo tên hoặc tác giả, lọc theo thể loại, và thêm, sửa, xoá sách.

**Why P1**: chưa có sách thì không có gì để cho mượn; đây là entity đầu tiên trong thứ tự làm.
**Independent test**: chỉ với màn hình Sách, thủ thư thêm một sách, tìm thấy nó, sửa số lượng rồi xoá nó.

**Acceptance**:
1. **Given** có sách trong hệ thống, **When** thủ thư mở danh sách sách, **Then** mỗi dòng hiển thị mã, tên, tác giả, thể loại, số lượng và số còn lại.
2. **Given** có sách "Dế Mèn phiêu lưu ký" của Tô Hoài, **When** thủ thư tìm "dế mèn" hoặc "tô hoài", **Then** sách đó xuất hiện trong kết quả.
3. **Given** có sách thuộc nhiều thể loại, **When** thủ thư lọc theo một thể loại, **Then** chỉ hiện sách thuộc thể loại đó.
4. **Given** sách cuối cùng có mã `B0007`, **When** thủ thư mở form thêm sách, **Then** ô mã được điền sẵn `B0008` và thủ thư sửa được trước khi lưu.
5. **Given** form thêm sách hợp lệ, **When** thủ thư lưu, **Then** sách xuất hiện trong danh sách với số còn lại bằng số lượng.
6. **Given** mã nhập vào sai định dạng hoặc đã được dùng, **When** thủ thư lưu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** một sách đã lưu, **When** thủ thư mở form sửa, **Then** mã sách không sửa được.
8. **Given** sách có 5 cuốn và 3 cuốn đang được mượn, **When** thủ thư sửa số lượng thành 2, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
9. **Given** sách còn phiếu chưa trả, **When** thủ thư xoá sách, **Then** hệ thống từ chối theo BR-04 và hiện mã lỗi kèm thông báo tiếng Việt.
10. **Given** sách không còn phiếu chưa trả, **When** thủ thư xoá sách, **Then** sách biến mất khỏi danh sách và khỏi lựa chọn khi lập phiếu, còn các phiếu đã trả của sách vẫn hiển thị đủ tên sách.

### US2 — Quản lý thành viên (P1 · MVP)

Thủ thư xem danh sách thành viên cùng số sách họ chưa trả, tìm theo tên hoặc email, và thêm, sửa, xoá thành viên.

**Why P1**: phải có thành viên mới lập được phiếu mượn; đây là entity thứ hai trong thứ tự làm.
**Independent test**: chỉ với màn hình Thành viên, thủ thư thêm một thành viên, tìm thấy họ theo email, sửa họ tên rồi xoá họ.

**Acceptance**:
1. **Given** có thành viên trong hệ thống, **When** thủ thư mở danh sách thành viên, **Then** mỗi dòng hiển thị mã, họ tên, email, ngày đăng ký và số sách chưa trả.
2. **Given** có thành viên "Nguyễn Văn An" với email `an.nguyen@example.com`, **When** thủ thư tìm "văn an" hoặc "an.nguyen", **Then** thành viên đó xuất hiện trong kết quả.
3. **Given** thành viên cuối cùng có mã `M0012`, **When** thủ thư mở form thêm thành viên, **Then** ô mã được điền sẵn `M0013` và thủ thư sửa được trước khi lưu.
4. **Given** form thêm thành viên hợp lệ, **When** thủ thư lưu, **Then** thành viên xuất hiện với ngày đăng ký là hôm nay và số sách chưa trả là 0.
5. **Given** email đã thuộc về một thành viên khác, **When** thủ thư thêm hoặc sửa thành viên với email đó, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
6. **Given** email sai định dạng hoặc mã thành viên sai định dạng hay đã được dùng, **When** thủ thư lưu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** thành viên còn phiếu chưa trả, **When** thủ thư xoá thành viên, **Then** hệ thống từ chối theo BR-04 và hiện mã lỗi kèm thông báo tiếng Việt.
8. **Given** thành viên không còn phiếu chưa trả, **When** thủ thư xoá thành viên, **Then** thành viên biến mất khỏi danh sách và khỏi lựa chọn khi lập phiếu, còn các phiếu đã trả của họ vẫn hiển thị đủ họ tên.

### US3 — Mượn và trả sách (P1 · MVP)

Thủ thư lập phiếu mượn cho một thành viên và một cuốn sách, với ngày mượn do thủ thư chọn. Hệ thống tự tính hạn trả và áp dụng các luật mượn. Khi thành viên trả sách, thủ thư ghi nhận ngày trả.

**Why P1**: đây là nghiệp vụ chính của thư viện và là nơi áp dụng BR-01, BR-02, BR-03.
**Independent test**: với một sách và một thành viên có sẵn, thủ thư lập phiếu, thấy số còn lại giảm 1, ghi nhận trả, thấy số còn lại tăng lại; các trường hợp vi phạm luật đều bị từ chối.

**Acceptance**:
1. **Given** thành viên chưa có phiếu nào và sách còn ít nhất 1 cuốn, **When** thủ thư lập phiếu với ngày mượn 2026-12-01, **Then** phiếu được tạo với hạn trả 2026-12-15 (BR-02); số còn lại của sách giảm 1 và số sách chưa trả của thành viên tăng 1.
2. **Given** form lập phiếu, **When** thủ thư không chọn ngày mượn, **Then** ngày mượn mặc định là hôm nay.
3. **Given** ngày mượn sau hôm nay, **When** thủ thư lưu phiếu, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
4. **Given** thành viên đang có 3 phiếu chưa trả, **When** thủ thư lập phiếu thứ 4, **Then** hệ thống từ chối theo BR-01 và hiện mã lỗi kèm thông báo tiếng Việt.
5. **Given** thành viên đang có ít nhất 1 phiếu quá hạn, **When** thủ thư lập phiếu mới cho họ, **Then** hệ thống từ chối theo BR-03 và hiện mã lỗi kèm thông báo tiếng Việt.
6. **Given** sách có số còn lại là 0, **When** thủ thư lập phiếu cho sách đó, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
7. **Given** thành viên đang mượn chưa trả một cuốn của sách X, **When** thủ thư lập thêm phiếu cho cùng sách X và các luật khác đều thoả, **Then** phiếu được tạo.
8. **Given** một phiếu chưa trả, **When** thủ thư ghi nhận trả với ngày trả mặc định là hôm nay, **Then** phiếu chuyển sang "Đã trả"; số còn lại của sách tăng 1 và số sách chưa trả của thành viên giảm 1.
9. **Given** một phiếu chưa trả, **When** thủ thư chọn ngày trả trước ngày mượn hoặc sau hôm nay, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.
10. **Given** một phiếu đã trả, **When** thủ thư ghi nhận trả lần nữa, **Then** hệ thống từ chối và hiện mã lỗi kèm thông báo tiếng Việt.

### US4 — Danh sách phiếu mượn và theo dõi quá hạn (P2)

Thủ thư xem tất cả phiếu mượn, lọc theo trạng thái Đang mượn / Quá hạn / Đã trả. Phiếu quá hạn được hiển thị nổi bật.

**Why P2**: đề bài bắt buộc, nhưng chỉ dùng được khi đã lập được phiếu (US3).
**Independent test**: với dữ liệu mẫu có đủ ba trạng thái, thủ thư lọc từng trạng thái và nhận ra ngay phiếu quá hạn.

**Acceptance**:
1. **Given** có phiếu ở cả ba trạng thái, **When** thủ thư mở danh sách phiếu, **Then** mỗi dòng hiển thị mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả (nếu có) và trạng thái.
2. **Given** hôm nay là 2026-12-16 và một phiếu chưa trả có hạn trả 2026-12-15, **When** thủ thư xem danh sách, **Then** phiếu có trạng thái "Quá hạn" và được hiển thị nổi bật.
3. **Given** hôm nay là 2026-12-15 và một phiếu chưa trả có hạn trả 2026-12-15, **When** thủ thư xem danh sách, **Then** phiếu có trạng thái "Đang mượn".
4. **Given** có phiếu ở cả ba trạng thái, **When** thủ thư lọc theo một trạng thái, **Then** chỉ hiện phiếu thuộc trạng thái đó; mỗi phiếu thuộc đúng một trạng thái.
5. **Given** ứng dụng vừa được cài với dữ liệu mẫu, **When** thủ thư mở danh sách phiếu, **Then** có ít nhất 1 phiếu quá hạn.

### Edge cases

- Danh sách rỗng hoặc tìm kiếm không có kết quả: hiển thị thông báo "không có dữ liệu", không hiện bảng trống.
- Lập phiếu lùi ngày khiến hạn trả đã qua: phiếu là "Quá hạn" ngay khi tạo, và thành viên bị BR-03 chặn ở lần mượn sau (xem §9, câu hỏi mở OQ-02).
- Sách hoặc thành viên đã xoá không xuất hiện trong lựa chọn khi lập phiếu.
- Một lần lập phiếu vi phạm nhiều luật cùng lúc: hệ thống báo một lỗi theo thứ tự kiểm tra cố định (thứ tự này chốt trong DD của Phiếu mượn).
- Trả sách đúng vào hạn trả, hoặc sau hạn trả: phiếu đều chuyển sang "Đã trả". Không có tiền phạt.

## 4. Functional Requirements

**Sách**
- **FR-001** (US1): Danh sách sách MUST hiển thị mã, tên, tác giả, thể loại, số lượng và số còn lại. Số còn lại = số lượng − số phiếu chưa trả của sách.
- **FR-002** (US1): Thủ thư MUST tìm được sách theo tên hoặc tác giả, khớp một phần, không phân biệt hoa thường.
- **FR-003** (US1): Thủ thư MUST lọc được sách theo thể loại; bộ lọc kết hợp được với tìm kiếm.
- **FR-004** (US1): Khi thêm sách, ô mã MUST được điền sẵn mã kế tiếp; thủ thư sửa được trước khi lưu. Mã MUST có dạng `B` + 4 chữ số và chưa từng được dùng, kể cả bởi sách đã xoá.
- **FR-005** (US1): Tên, tác giả, thể loại MUST bắt buộc; số lượng MUST là số nguyên ≥ 1.
- **FR-006** (US1): Thủ thư MUST sửa được sách, trừ mã sách.
- **FR-007** (US1): Hệ thống MUST từ chối sửa số lượng xuống thấp hơn số phiếu chưa trả của sách.
- **FR-008** (US1, BR-04): Hệ thống MUST từ chối xoá sách còn phiếu chưa trả.
- **FR-009** (US1): Xoá sách MUST ẩn sách khỏi danh sách và khỏi lựa chọn khi lập phiếu, đồng thời giữ nguyên thông tin sách trên các phiếu cũ.

**Thành viên**
- **FR-010** (US2): Danh sách thành viên MUST hiển thị mã, họ tên, email, ngày đăng ký và số sách chưa trả.
- **FR-011** (US2): Thủ thư MUST tìm được thành viên theo họ tên hoặc email, khớp một phần, không phân biệt hoa thường.
- **FR-012** (US2): Khi thêm thành viên, ô mã MUST được điền sẵn mã kế tiếp; thủ thư sửa được trước khi lưu. Mã MUST có dạng `M` + 4 chữ số và chưa từng được dùng. Ngày đăng ký MUST là ngày tạo (hôm nay).
- **FR-013** (US2): Họ tên MUST bắt buộc. Email MUST bắt buộc, đúng định dạng và duy nhất trong số các thành viên chưa xoá.
- **FR-014** (US2): Thủ thư MUST sửa được họ tên và email của thành viên; mã và ngày đăng ký không sửa được.
- **FR-015** (US2, BR-04): Hệ thống MUST từ chối xoá thành viên còn phiếu chưa trả.
- **FR-016** (US2): Xoá thành viên MUST ẩn thành viên khỏi danh sách và khỏi lựa chọn khi lập phiếu, đồng thời giữ nguyên thông tin thành viên trên các phiếu cũ.

**Mượn và trả**
- **FR-017** (US3): Thủ thư MUST lập được phiếu mượn gồm đúng một thành viên chưa xoá, một sách chưa xoá và ngày mượn (mặc định hôm nay). Mỗi phiếu là một cuốn.
- **FR-018** (US3): Hệ thống MUST từ chối ngày mượn sau hôm nay.
- **FR-019** (US3, BR-02): Hạn trả MUST bằng ngày mượn + 14 ngày.
- **FR-020** (US3, BR-01): Hệ thống MUST từ chối lập phiếu khi thành viên đang có 3 phiếu chưa trả.
- **FR-021** (US3, BR-03): Hệ thống MUST từ chối lập phiếu khi thành viên đang có ít nhất 1 phiếu quá hạn.
- **FR-022** (US3): Hệ thống MUST từ chối lập phiếu khi sách có số còn lại là 0.
- **FR-023** (US3): Thành viên MUST được mượn nhiều cuốn của cùng một sách cùng lúc, miễn là thoả FR-020, FR-021, FR-022.
- **FR-024** (US3): Thủ thư MUST ghi nhận trả được một phiếu chưa trả với ngày trả do thủ thư chọn (mặc định hôm nay). Ngày trả không được trước ngày mượn và không được sau hôm nay.
- **FR-025** (US3): Hệ thống MUST từ chối ghi nhận trả một phiếu đã trả.

**Danh sách phiếu**
- **FR-026** (US4): Danh sách phiếu MUST hiển thị mã phiếu, thành viên, sách, ngày mượn, hạn trả, ngày trả (nếu có) và trạng thái.
- **FR-027** (US4): Trạng thái phiếu MUST được xác định như sau: **Đã trả** nếu đã có ngày trả; **Quá hạn** nếu chưa trả và hôm nay sau hạn trả; **Đang mượn** nếu chưa trả và hôm nay không sau hạn trả.
- **FR-028** (US4): Thủ thư MUST lọc được phiếu theo một trong ba trạng thái, hoặc xem tất cả.
- **FR-029** (US4): Phiếu quá hạn MUST được hiển thị nổi bật so với các phiếu khác.

**Chung**
- **FR-030** (US1–US4): Mọi lỗi MUST có mã lỗi và thông báo tiếng Việt rõ ràng, hiển thị cho thủ thư.
- **FR-031** (US4): Ứng dụng MUST có dữ liệu mẫu gồm sách, thành viên và phiếu ở cả ba trạng thái, trong đó có ít nhất 1 phiếu quá hạn.
- **FR-032** (US3, US4): Ngày "hôm nay" mà mọi luật sử dụng MUST đến từ một nguồn duy nhất và thay được khi kiểm thử.

## 5. Key Entities

- **Sách**: một đầu sách của thư viện. Có mã (`B0001`), tên, tác giả, thể loại, số lượng. Số còn lại được suy ra từ số lượng và các phiếu chưa trả. Có thể ở trạng thái đã xoá (ẩn).
- **Thành viên**: người được mượn sách. Có mã (`M0001`), họ tên, email, ngày đăng ký. Số sách chưa trả được suy ra từ các phiếu. Có thể ở trạng thái đã xoá (ẩn).
- **Phiếu mượn**: ghi nhận một thành viên mượn một cuốn của một sách. Có mã phiếu, ngày mượn, hạn trả, ngày trả (khi đã trả). Trạng thái được suy ra theo FR-027. Một thành viên có nhiều phiếu; một sách có nhiều phiếu.

## 6. Success Criteria

- **SC-001**: 100% thao tác vi phạm BR-01, BR-02, BR-03, BR-04 và các luật ở FR-004…FR-025 bị từ chối, kèm mã lỗi và thông báo tiếng Việt.
- **SC-002**: Sau mọi thao tác mượn, trả, sửa số lượng, số còn lại của sách và số sách chưa trả của thành viên luôn khớp với các phiếu (0 sai lệch khi kiểm tra trên dữ liệu mẫu).
- **SC-003**: Thủ thư lập xong một phiếu mượn trong không quá 30 giây và không quá 4 thao tác, tính từ màn hình danh sách phiếu.
- **SC-004**: Mở danh sách phiếu, thủ thư nhận ra mọi phiếu quá hạn mà không cần dùng bộ lọc.
- **SC-005**: Thủ thư tìm thấy một sách hoặc thành viên đã biết tên trong không quá 10 giây.

## 7. Scope

**In (MVP)**: US1, US2, US3. US4 cũng bắt buộc theo đề bài, làm ngay sau MVP. Dữ liệu mẫu, thông báo lỗi tiếng Việt có mã lỗi.

**Out (not now)**: đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách (đề bài cấm, không làm kể cả khi AI đề xuất). Ngoài ra không làm: sửa hoặc xoá phiếu mượn, quản lý nhiều chi nhánh, mã vạch, gửi thông báo hay email nhắc hạn, báo cáo thống kê, nhập/xuất dữ liệu, khôi phục sách hoặc thành viên đã xoá.

## 8. Assumptions

- Phiếu quá hạn là phiếu chưa trả mà hôm nay **sau** hạn trả; đúng ngày hạn trả vẫn là "Đang mượn".
- Ba trạng thái loại trừ nhau: phiếu quá hạn không đồng thời thuộc "Đang mượn".
- Sách có số còn lại là 0 thì không cho mượn (đề không ghi thành luật, nhưng không thể cho mượn cuốn không có).
- Thể loại là chữ tự do; bộ lọc thể loại lấy từ các giá trị đang có.
- Mã phiếu do hệ thống tự sinh; thủ thư không nhập.
- Phiếu mượn không sửa và không xoá được; chỉ ghi nhận trả.
- Tìm kiếm khớp một phần, không phân biệt hoa thường.
- Chỉ có một thủ thư thao tác tại một thời điểm; không xử lý nhiều người sửa cùng lúc.

## 9. Clarifications

- 2026-12-01 Q: Mã sách và mã thành viên do ai tạo? → A: Hệ thống điền sẵn mã kế tiếp, thủ thư sửa được trước khi lưu (C). → FR-004, FR-012.
- 2026-12-01 Q: Xoá sách hoặc thành viên chỉ còn phiếu đã trả thì lịch sử phiếu xử lý thế nào? → A: Xoá mềm (ẩn), phiếu cũ vẫn hiển thị đủ thông tin (A). → FR-009, FR-016.
- 2026-12-01 Q: Sửa số lượng sách xuống thấp hơn số cuốn đang mượn? → A: Từ chối, báo lỗi có mã lỗi (A). → FR-007.
- 2026-12-01 Q: Ngày mượn và ngày trả có chọn được không? → A: Thủ thư chọn được, không quá hôm nay (B). → FR-017, FR-018, FR-024.
- 2026-12-01 Q: Một thành viên có được mượn 2 cuốn của cùng một sách khi cuốn trước chưa trả? → A: Có, chỉ bị giới hạn bởi BR-01 và số còn lại (B). → FR-023.

### Câu hỏi còn mở (chờ người ra đề trả lời)

Hiện đang chạy theo giả định tạm thời. Khi có câu trả lời, MUST cập nhật tệp này trước rồi mới sửa code.

| Mã | Câu hỏi | Giả định tạm thời |
|----|---------|-------------------|
| OQ-01 | Ngày mượn có được trước ngày đăng ký của thành viên không? | Không kiểm tra |
| OQ-02 | Lập phiếu lùi ngày mà hạn trả đã qua (phiếu quá hạn ngay khi tạo) có được phép không? | Được phép |
| OQ-03 | Email của thành viên đã xoá có được dùng lại cho thành viên mới không? | Được (FR-013 chỉ xét thành viên chưa xoá) |
| OQ-04 | Mã thành viên có sửa được sau khi lưu không? (Đề chỉ nói mã sách không sửa được.) | Không sửa được (FR-014) |
| OQ-05 | Mã của sách hoặc thành viên đã xoá có được dùng lại không? | Không (FR-004, FR-012) |
```

</details>

### 🤖 Claude · 2026-12-02 17:20:11

Written for: người ra đề bài (để gửi hỏi lại). Mình chưa sửa tệp nào.

Mình đã đối chiếu đề trong `docs/Bài_tập_sử_dụng_AI.md` với RD hiện có tại `specs/product.md`. Các mục đánh dấu **[Đã có trong RD]** đã có giả định hoặc câu hỏi mở (OQ), nên chỉ cần xác nhận lại.

**A. Mã và dữ liệu**
1. Mã sách (`B0001`) và mã thành viên (`M0001`) do hệ thống tự sinh hay thủ thư nhập? Đề chỉ nói mã sách "duy nhất và không sửa được", không nói ai tạo. **[Đã có trong RD, §9]**
2. Mã sách hoặc thành viên đã xoá có được dùng lại không? **[OQ-05]**
3. Mã phiếu mượn có định dạng nào, và do ai tạo? Đề không nêu.
4. Mã thành viên có sửa được sau khi lưu không? Đề chỉ nói mã sách không sửa được. **[OQ-04]**
5. Email của thành viên đã xoá có dùng lại được không? **[OQ-03]**

**B. Tìm kiếm và lọc**
6. Tìm "khớp một phần" có cần bỏ dấu tiếng Việt không? Ví dụ gõ "de men" có tìm được "Dế Mèn"?
7. Thể loại là danh sách cố định hay nhập tự do? Nếu cố định, gồm những thể loại nào?
8. Tìm kiếm và lọc có cần sắp xếp hoặc phân trang không?

**C. Luật nghiệp vụ và trạng thái**
9. BR-01 "tối đa 3 cuốn chưa trả" có tính cả phiếu quá hạn không? RD hiện tính là có.
10. Phiếu được coi là "Quá hạn" từ ngày nào: ngay sau hạn trả, hay từ đúng ngày hạn trả? RD hiện chọn sau hạn trả.
11. Có cho lập phiếu lùi ngày khiến hạn trả đã qua không? **[OQ-02]**
12. Ngày mượn có được trước ngày đăng ký của thành viên không? **[OQ-01]**
13. Sách còn 0 cuốn có bị chặn mượn không? Đề không ghi thành luật. **[Đã có trong RD, §8]**
14. Khi một lần lập phiếu vi phạm nhiều luật cùng lúc, báo lỗi nào? Đề không nói thứ tự kiểm tra.
15. Có cho sửa số lượng sách xuống 0 không, khi sách không có phiếu đang mượn? **[Đã có trong RD, §9]**

**D. Xoá và sửa phiếu**
16. "Xóa" là xoá hẳn hay chỉ ẩn? Sách đã xoá nhưng còn phiếu đã trả thì hiển thị thế nào? **[Đã có trong RD, §9: xoá mềm]**
17. Phiếu mượn có sửa hoặc xoá được không? Đề không nói. RD hiện chọn là không. **[Đã có trong RD, §8]**

**E. Dữ liệu mẫu và môi trường**
18. Dữ liệu mẫu phải có ít nhất 1 phiếu quá hạn, nhưng "quá hạn" phụ thuộc ngày hôm nay. Dữ liệu mẫu nên dùng ngày cố định hay tương đối với ngày chạy?
19. "Hôm nay" lấy theo ngày của máy chủ hay múi giờ Việt Nam? Có cần cấu hình được khi kiểm thử không?
20. Dữ liệu mẫu cần bao nhiêu sách, thành viên và phiếu?
21. Giao diện chỉ dùng tiếng Việt không? Mã lỗi có quy ước đặt tên nào không?
22. Đề không chỉ định công nghệ. Có ràng buộc nào về stack, cơ sở dữ liệu hoặc cách triển khai (ví dụ Docker) không?

**Gợi ý tiếp theo:** Các mục chưa có trong RD là 1, 3, 6, 7, 8, 9, 10, 14, 18, 19, 20, 21, 22. Mình có thể thêm chúng vào mục "Câu hỏi còn mở" của `specs/product.md` (§9) và soạn sẵn bản gửi cho người ra đề. Bạn muốn mình làm bước nào?

### 🧑 Người dùng · 2026-12-03 08:15:28

```
<ide_opened_file>The user opened the file /Users/anlt/Downloads/answer_v1.md in the IDE. This may or may not be related to the current task.</ide_opened_file>
```

### 🧑 Người dùng · 2026-12-03 08:15:28

```
hãy soạn giúp tôi cho mục list danh sách qa và checklist chấm điểm có trong product
```

<details><summary>🔧 Read</summary>

```json
{
  "file_path": "/Users/anlt/Downloads/answer_v1.md"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
1	# Trả lời câu hỏi làm rõ yêu cầu
2	
3	**Bài tập:** Xây dựng ứng dụng Thư viện sách mini theo chuẩn AI Agentic Workflow
4	**Trả lời cho:** `QnA_Requirements.md` (31 câu). Mã câu hỏi giữ nguyên để đối chiếu.
5	**Phiên bản:** answer_v1, thay cho bản trả lời trước.
6	
7	**Điểm mới so với bản trước**
8	- **Bỏ buổi demo trực tiếp 15 phút, thay bằng video nghiệm thu** em quay sau khi nộp bài (mục E). Chỉ demo trực tiếp nếu video không hợp lệ.
9	- **Coverage không còn do người chấm chạy lại.** Em chạy test và coverage ngay trong video; điểm lấy theo số hiện trên màn hình (Q2-03, Q4-07).
10	- **Không còn giới hạn runtime** để người chấm chạy lại (Q2-01).
11	- **Yêu cầu thay đổi** có thể được công bố sau khi em đã hoàn tất bài, kèm thêm nửa ngày (Q1-20).
12	
13	**Lưu ý chung**
14	- Các câu trả lời dưới đây áp dụng **giống nhau cho mọi học viên**. Hãy đưa chúng vào RD (mục câu hỏi mơ hồ, ghi rõ "đã hỏi, người ra đề trả lời") và vào nhật ký.
15	- Câu nào trả lời "tùy em" nghĩa là đề không quy định. Em tự quyết, **ghi quyết định và lý do vào RD/BD**. Không thêm chức năng ngoài phạm vi.
16	- Chỗ nào chưa có ở đây mà em vẫn thấy mơ hồ thì cứ hỏi tiếp.
17	
18	---
19	
20	## A. Nghiệp vụ: Sách và Thành viên
21	
22	### Q1-01. Cách tạo mã sách và mã thành viên
23	1. **B. Thủ thư nhập.** Hệ thống kiểm tra:
24	   - định dạng: `B` + đúng 4 chữ số cho sách (`B0001`), `M` + đúng 4 chữ số cho thành viên (`M0001`);
25	   - không trùng với mã đang có.
26	   Mỗi lỗi có mã lỗi và thông báo tiếng Việt riêng.
27	2. Không tự sinh nên câu này không áp dụng. Vì xóa là xóa hẳn (xem Q1-13), mã của bản ghi đã xóa **được nhập lại** cho bản ghi mới.
28	3. Định dạng cố định 4 chữ số, không có `B10000`. Không cần xử lý trường hợp vượt `B9999`.
29	4. **Có.** Mã thành viên cũng không sửa được. Khi sửa thành viên, chỉ được sửa **họ tên và email**.
30	
31	### Q1-02. "Số còn lại" và việc sửa "số lượng"
32	1. **A.** Số còn lại = số lượng − số phiếu **chưa trả** của sách đó. Thủ thư không nhập hay chỉnh tay số này.
33	2. **A. Chặn và báo lỗi.** Số lượng mới không được nhỏ hơn số cuốn đang cho mượn. Ví dụ trong câu hỏi (đang mượn 4, sửa thành 3) phải bị chặn.
34	
35	### Q1-03. Mượn khi sách đã hết
36	1. **A. Chặn.** Số còn lại = 0 thì không tạo được phiếu mượn, báo lỗi hết sách.
37	   - Bảng luật nghiệp vụ giữ nguyên BR-01 đến BR-04. **Không cần đặt mã BR mới.** Đây là kiểm tra nghiệp vụ có **mã lỗi riêng** trong bảng mã lỗi của BD. Em có thể ghi nó trong RD như một tiêu chí chấp nhận của chức năng mượn sách.
38	2. Kiểm **trước** BR-03 và BR-01. Thứ tự đầy đủ ở Q1-12.
39	
40	### Q1-04. Thể loại sách
41	1. **A. Danh sách cố định**, không có màn hình quản lý thể loại:
42	   `Văn học`, `Khoa học`, `Công nghệ`, `Thiếu nhi`, `Khác`.
43	   Phương án C nằm ngoài phạm vi.
44	2. **Mỗi sách một thể loại.**
45	
46	### Q1-05. Kiểm tra dữ liệu khi thêm/sửa sách và thành viên
47	1. Trường bắt buộc:
48	   - Sách: mã, tên, tác giả, thể loại, số lượng.
49	   - Thành viên: mã, họ tên, email, ngày đăng ký (form điền sẵn ngày hôm nay, xem Q1-07).
50	2. Độ dài (tính sau khi bỏ khoảng trắng đầu/cuối; chỉ có khoảng trắng thì coi là để trống):
51	   | Trường | Độ dài |
52	   | --- | --- |
53	   | Tên sách | 1–200 ký tự |
54	   | Tác giả | 1–100 ký tự |
55	   | Họ tên thành viên | 1–100 ký tự |
56	   | Email | không quy định thêm, chỉ cần đúng định dạng |
57	3. Email chỉ cần **đúng định dạng cơ bản**: một ký tự `@`, có phần tên trước `@`, phần tên miền sau `@` có dấu chấm, không có khoảng trắng. Không cần kiểm chặt hơn.
58	4. Số lượng là **số nguyên ≥ 0**, không có giới hạn trên. Số lượng = 0 được phép (sách hết, không cho mượn).
59	5. **Được phép.** Hai sách trùng tên và tác giả vẫn là hai sách khác nhau, phân biệt bằng mã.
60	
61	### Q1-06. So sánh email trùng
62	1. **Có, coi là trùng.** So sánh email không phân biệt hoa thường.
63	2. **Có.** Bỏ khoảng trắng đầu/cuối trước khi kiểm và trước khi lưu. Lưu nguyên dạng hoa thường hay đổi hết sang chữ thường thì tùy em, ghi trong BD.
64	
65	### Q1-07. Ngày đăng ký của thành viên
66	1. Không theo đúng A hay B mà như sau:
67	   - Khi thêm: thủ thư **nhập được**, form **mặc định là ngày hôm nay**.
68	   - Sau khi tạo: **không sửa được** (sửa thành viên chỉ sửa họ tên và email, xem Q1-01).
69	2. **Không được** chọn ngày trong tương lai. Chọn ngày sau hôm nay thì báo lỗi.
70	
71	---
72	
73	## B. Nghiệp vụ: Mượn và trả sách
74	
75	### Q1-08. Ngày mượn và ngày trả
76	1. **A.** Ngày mượn luôn là ngày hôm nay, thủ thư không chọn được.
77	2. **A.** Ngày trả luôn là ngày hôm nay khi bấm "Trả".
78	3. **Đúng như em hiểu.** Hạn trả do hệ thống tính theo BR-02, **không nhập tay khi tạo phiếu và không sửa sau đó**. Gia hạn nằm ngoài phạm vi.
79	
80	### Q1-09. Định nghĩa "quá hạn"
81	1. **A.** Phiếu quá hạn khi **hôm nay > hạn trả**. Hạn trả 15/12 thì ngày 15/12 vẫn đúng hạn, ngày 16/12 mới quá hạn.
82	2. **Tính theo ngày**, không tính giờ phút.
83	3. Múi giờ **`Asia/Ho_Chi_Minh`**. Đề yêu cầu "hôm nay" phải thay được trong test. Test BR-03 cần kiểm cả trường hợp đúng ngày hạn trả (chưa quá hạn) và ngày hôm sau (quá hạn).
84	
85	### Q1-10. Các trạng thái của phiếu mượn
86	1. **A. Loại trừ nhau.** Mỗi phiếu thuộc đúng một trạng thái:
87	   - **Đã trả:** đã có ngày trả.
88	   - **Quá hạn:** chưa trả và hôm nay > hạn trả.
89	   - **Đang mượn:** chưa trả và chưa quá hạn.
90	
91	   Mỗi bộ lọc chỉ hiện phiếu đúng trạng thái đó.
92	2. **A.** Phiếu trả trễ chỉ là "Đã trả", không cần dấu hiệu "trả trễ".
93	3. "Quá hạn" và "Đang mượn" được **tính ra** từ hạn trả và ngày hôm nay mỗi lần dùng, không lưu thành trạng thái cố định. Một phiếu đang mượn hôm nay sẽ tự thành quá hạn vào ngày mai mà không ai cập nhật gì.
94	
95	### Q1-11. Cách đếm trong BR-01
96	1. **Có, đúng như em hiểu.** Phiếu quá hạn chưa trả vẫn tính vào 3 cuốn.
97	2. **Được.** Đề không cấm. Mỗi phiếu một cuốn, nên 2 phiếu cùng mã sách tính là 2 cuốn trong BR-01.
98	
99	### Q1-12. Khi một lần mượn vi phạm nhiều luật cùng lúc
100	1. **A.** Trả về **một lỗi duy nhất**, là lỗi đầu tiên theo thứ tự kiểm tra.
101	2. Thứ tự bắt buộc:
102	   1. Dữ liệu đầu vào hợp lệ (có chọn thành viên, có chọn sách)
103	   2. Thành viên và sách tồn tại
104	   3. Sách còn bản (số còn lại > 0)
105	   4. BR-03: thành viên không có phiếu quá hạn
106	   5. BR-01: thành viên chưa giữ đủ 3 cuốn chưa trả
107	
108	   Với ví dụ trong câu hỏi, hệ thống báo lỗi **hết sách**. Ghi thứ tự này trong DD Phiếu mượn và có test cho nó.
109	
110	### Q1-13. Cách xóa và lịch sử phiếu mượn
111	1. **A. Xóa hẳn khỏi DB.** Không làm xóa mềm.
112	2. **A. Xóa theo.** Sách hoặc thành viên chỉ còn phiếu đã trả thì **xóa được**, và các phiếu đã trả đó bị xóa cùng. Xóa không được gây lỗi khóa ngoại.
113	   (Còn phiếu chưa trả thì chặn theo BR-04.)
114	3. **Được.** Mã được nhập lại cho bản ghi mới (xem Q1-01).
115	
116	Xóa từ giao diện cần có hộp xác nhận trước khi xóa.
117	
118	### Q1-14. Sửa hoặc hủy phiếu mượn
119	1. **A.** Không có chức năng sửa hay hủy phiếu. Tạo nhầm thì thủ thư bấm "Trả" phiếu đó.
120	2. **Không** có hoàn tác trả. Bấm trả một phiếu đã trả thì **báo lỗi** (hoặc giao diện không cho thao tác; API vẫn phải trả về lỗi).
121	
122	### Q1-15. Hiển thị danh sách
123	1. Danh sách phiếu mượn cần đủ các cột em đề xuất: mã phiếu, thành viên (mã + tên), sách (mã + tên), ngày mượn, hạn trả, ngày trả, trạng thái. Phiếu quá hạn hiển thị nổi bật.
124	2. **Không bắt buộc** định dạng mã phiếu. Dùng `L0001` hay số tự tăng tùy em, ghi trong BD. Mã phiếu do hệ thống sinh, thủ thư không nhập.
125	3. **Không yêu cầu phân trang hay sắp xếp theo cột.** Đừng thêm. Sắp xếp mặc định:
126	   - Sách và thành viên: theo mã tăng dần.
127	   - Phiếu mượn: theo ngày mượn, mới nhất trước.
128	4. **Không yêu cầu.** Danh sách phiếu mượn chỉ cần lọc theo trạng thái.
129	
130	### Q1-19. Quy tắc tìm kiếm
131	1. **Khớp một phần** (chứa chuỗi).
132	2. **Không phân biệt** hoa thường.
133	3. **Không yêu cầu** bỏ dấu. "nguyen" không cần tìm ra "Nguyễn".
134	4. **Một ô tìm kiếm chung.** Sách: khớp nếu tên **hoặc** tác giả chứa chuỗi. Thành viên: khớp nếu họ tên **hoặc** email chứa chuỗi. Bộ lọc thể loại là một ô chọn riêng, dùng cùng lúc với ô tìm kiếm được.
135	
136	### Q1-20. Yêu cầu thay đổi
137	1. Yêu cầu thay đổi được công bố **trong thời gian làm bài**, không báo trước ngày giờ. Flow của em cần sẵn sàng xử lý nó bất cứ lúc nào.
138	   - Người ra đề có thể công bố yêu cầu thay đổi **sau khi em đã hoàn tất bài**. Khi đó em được **thêm nửa ngày** để xử lý, và phần này vẫn tính là thời gian làm bài.
139	   - Em làm tiếp trên **cùng repo**, chỉ thêm commit mới (không viết lại lịch sử), và vẫn xử lý qua flow: sửa RD/BD/DD, duyệt, commit, rồi mới sửa code. Nếu đã nộp, em nộp lại toàn bộ dự án (giữ `.git`), kèm chat log của các phiên mới.
140	2. Công bố qua **[kênh lớp, người ra đề điền]**. Khi nhận, ghi thời điểm nhận và nội dung vào nhật ký (mục "Thay đổi").
141	
142	---
143	
144	## C. Quy trình và công cụ
145	
146	### Q2-01. Công nghệ FE/BE/DB
147	1. **Không giới hạn** ngôn ngữ, framework hay runtime. Người chấm không chạy lại code của em; em tự chạy app và test trong video nghiệm thu (mục E). `README.md` vẫn phải đủ để người khác cài và chạy được.
148	2. **Được, và nên dùng** CSDL nhúng như SQLite: dễ xóa dữ liệu và nạp lại seed khi quay video.
149	3. **Không bắt buộc** tách thành hai ứng dụng riêng. Nhưng phải tách rõ phần backend (API, xử lý nghiệp vụ) với phần giao diện, vì coverage được đo trên backend. Khuyến nghị đặt ở hai thư mục `backend/` và `frontend/`. Nếu đặt khác thì ghi rõ trong `README.md`.
150	
151	### Q2-03. Coverage 80%
152	1. **B.** Điểm coverage tính trên **toàn bộ backend của bản đã nộp**, lấy theo số hiện trên màn hình khi em chạy test kèm coverage **trong video nghiệm thu** (mục E). Báo cáo coverage có sẵn trong repo không được dùng để tính điểm. Ở cổng bước 6, em tự đặt ngưỡng cho từng entity trong flow (khuyến nghị cũng ≥ 80% cho code của entity đó) và ghi kết quả vào nhật ký.
153	2. Đo theo **dòng (line)**. Báo cáo có thêm branch thì tốt, nhưng không bắt buộc.
154	3. **Được loại trừ** file seed, cấu hình, điểm khởi động ứng dụng, migration. Phải loại trừ bằng cấu hình của test runner (không xóa file) và liệt kê trong `README.md`. **Không được** loại trừ code nghiệp vụ (service, controller/route, truy cập dữ liệu, validate).
155	
156	### Q2-04. Reviewer "chạy ở phiên chat riêng"
157	1. **A. Có.** Subagent có ngữ cảnh riêng được tính là phiên riêng, với điều kiện:
158	   - Reviewer không nhận lại ngữ cảnh làm việc của Dev, chỉ nhận đầu vào cần review (DD, diff, đường dẫn file);
159	   - subagent Reviewer chỉ được cấp quyền đọc;
160	   - chat log nộp kèm có **cả transcript của subagent**. Claude Code lưu transcript subagent ở file riêng, nhớ export cả phần này.
161	2. Không bắt buộc mở phiên mới. Nếu em vẫn mở phiên mới thì mỗi entity một phiên hay một phiên chung cho 3 entity đều được.
162	
163	### Q2-08. Bài so sánh "không có flow" và "có flow"
164	1. **A. Một task nhỏ là đủ**, ví dụ một entity hoặc chức năng mượn sách với 4 luật. Hai bản phải làm **cùng một task** để so sánh được. Tệp so sánh cần chỉ ra **ít nhất 3 điểm khác cụ thể** (ví dụ: luật nào bị làm sai, ranh giới ngày, thứ tự kiểm luật, test thiếu), có dẫn chứng. Nhận xét chung chung không tính.
165	2. **A.** Code bản "không flow" để ở **thư mục hoặc repo riêng, ngoài dự án nộp**. Trong dự án chỉ nộp tệp so sánh (trong thư mục nhật ký/so sánh) và chat log. Muốn đính kèm code bản đó thì nén thành một file zip riêng, nộp cùng bài, không commit vào repo.
166	3. **Có.** Phiên "không flow" cũng là một phiên chat với AI, phải export và nộp như mọi phiên khác.
167	
168	### Q3-01 (gộp QX-02). Tên thư mục `00_context`
169	1. **B.** Được đặt tên khác. Điều kiện: có **một nơi duy nhất** chứa luật cứng (stack, luật, điều cấm), README của thư mục AI và tệp tự nạp trỏ rõ tới nơi đó, và mọi vai đều đọc nó trước khi làm. Tên thư mục AI (`ai/`, `.agent/`...) cũng tự chọn, ghi rõ trong `README.md` ở gốc dự án.
170	
171	---
172	
173	## D. Chấm điểm và nộp bài
174	
175	### Q4-01. "Có yêu cầu sửa thật" ở bước Review
176	1. Một entity được APPROVE ngay lần đầu thì **không bị trừ** vì riêng entity đó, nếu báo cáo review cho thấy đã kiểm thật (đối chiếu DD, luật, test).
177	2. Cần **ít nhất một** yêu cầu sửa thật **trong cả bài**, dẫn tới Dev sửa code và Reviewer review lại. Cả bài không có yêu cầu sửa nào thì mục này không được điểm tối đa. **Đừng bịa lỗi** để có yêu cầu sửa. Yêu cầu sửa hình thức dễ bị nhận ra khi đọc chat log.
178	
179	### Q4-02. Bằng chứng "công cụ đã chặn"
180	1. Chấp nhận **A** hoặc **B**. Với B, nhật ký phải chỉ được đoạn tương ứng trong chat log. Ảnh chụp màn hình (C) chỉ là bổ sung, không thay được chat log.
181	2. **Được** tạo tình huống thử có chủ đích, miễn là ghi rõ trong nhật ký đó là lần kiểm thử cơ chế chặn. Một lần chặn xảy ra tự nhiên trong lúc làm thì càng tốt.
182	
183	### Q4-03. "Nhật ký không khớp chat log"
184	1. Chủ yếu là **A**: mỗi mục nhật ký (cổng duyệt, lỗi AI, thay đổi yêu cầu) phải tìm được đoạn tương ứng trong chat log. Không cần ngày giờ trùng đến từng phút, nhưng **ngày và thứ tự** phải khớp với chat log và lịch sử commit.
185	2. **Được ghi bù** trong cùng ngày nếu nội dung đúng với chat log. Ghi bù sang ngày khác thì ghi rõ "ghi bù ngày …". Không được viết nhật ký cho việc không có trong chat log.
186	3. **Đều được.** Em chịu trách nhiệm về nội dung. Nhật ký là tài liệu, không phải code, nên em tự ghi hoặc tự sửa được.
187	
188	### Q4-04. Cái gì được tính là "code có trước RD/BD"
189	1. Từng loại:
190	   - **a. Không tính là code.** Script hook, file cấu hình quyền, subagent, command là một phần của bước 0 (dựng flow), được commit trước RD. Script hook vẫn phải do AI viết.
191	   - **b. Tính là code.** Chọn stack và cấu trúc dự án là việc của BD, nên khung dự án (`package.json`, cấu trúc `src/`...) phải tạo **sau khi BD được duyệt và commit**.
192	   - **c. Không tính là code.** `.gitignore` và `README.md` được commit lúc nào cũng được.
193	2. Khung dự án và phần dùng chung (kết nối DB, cấu trúc lỗi chung) được tạo sau khi **RD và BD** được duyệt và commit. Code nghiệp vụ của từng entity phải đi sau **DD của entity đó** được duyệt và commit (thứ tự RD → BD → DD → code cho từng entity).
194	
195	### Q4-05. Export chat log
196	1. **C. Cả hai đều được**, miễn là **đầy đủ, không cắt lượt**. Khuyến nghị nộp file gốc `.jsonl` (kể cả transcript subagent) và thêm bản Markdown/HTML để dễ đọc nếu có.
197	2. Đặt trong thư mục **`_chat/`** ở gốc dự án, có một `README` ngắn liệt kê các phiên (ngày, mục đích, vai). **Không bắt buộc** commit vào git, chỉ cần có trong file zip. Nếu commit thì commit ở cuối.
198	3. **Được che** thông tin cá nhân (email, đường dẫn máy, tên máy, token/API key): thay bằng chữ giữ chỗ như `[REDACTED]`, không xóa lượt chat nào. Liệt kê các loại thông tin đã che trong `_chat/README`. Làm như vậy **không** bị coi là cắt xóa.
199	
200	### Q4-06. "Commit ít nhất cuối mỗi ngày"
201	1. **Ngày lịch** theo giờ commit. Mỗi ngày trong 3 ngày làm bài phải có ít nhất một commit.
202	2. Hầu như ngày nào cũng có thay đổi, ít nhất là nhật ký. Nếu thật sự không có gì thì không cần commit rỗng, nhưng ghi lý do vào nhật ký. Nhắc lại: không squash, không viết lại lịch sử.
203	
204	### Q4-07. Môi trường người chấm chạy lại
205	1. **Người chấm không chạy lại.** Em chạy test và coverage trên máy của em, trong video nghiệm thu (mục E).
206	2. **Không bắt buộc Docker.** `README.md` vẫn phải hướng dẫn đủ: cài, xóa dữ liệu và nạp seed, chạy app, chạy test, chạy coverage. Em sẽ làm đúng theo các bước đó trong video.
207	3. **Không bắt buộc** một lệnh duy nhất, nhưng nên có một lệnh chạy test kèm coverage, in ra **tổng coverage backend** trên terminal để quay được. Báo cáo coverage xuất ra file theo định dạng chuẩn của test runner (`lcov.info`, `coverage-summary.json`, Cobertura hoặc JaCoCo XML). Ghi rõ đường dẫn trong README.
208	
209	### QX-03. Sửa tay code có ghi nhật ký
210	1. **A, kèm điều kiện.** Nguyên tắc vẫn là không sửa tay code. Nếu buộc phải sửa và **có ghi nhật ký** (lý do, file, nội dung sửa, đoạn chat cho thấy AI không sửa được) thì **không bị trần 50 điểm**. Tuy vậy, đó là dấu hiệu flow chưa ngăn được lỗi:
211	   - ở mục "AI sai thì sửa flow" (4.2), em cần chỉ ra đã sửa luật/vai/workflow thế nào để lỗi không lặp lại;
212	   - người chấm sẽ hỏi về lần sửa tay đó khi demo.
213	
214	   Sửa tay nhiều lần sẽ ảnh hưởng tới điểm phần kiểm soát AI.
215	2. Theo loại file:
216	   - **Tài liệu** (RD/BD/DD, nhật ký, README): đề cho phép em "định hướng, phản biện, duyệt và chỉnh", nên sửa tay được và không cần ghi từng lần. Nên ghi các chỉnh sửa quan trọng ở mục duyệt tương ứng.
217	   - **File cấu hình của flow** (settings, quyền, luật, vai, workflow): sửa tay được, nhưng **phải ghi nhật ký**, vì chúng là bằng chứng cho mục "AI sai thì sửa flow" và "luật được công cụ ép buộc".
218	   - **Script hook và file cấu hình build/test của app:** tính là code, áp dụng như câu 1.
219	
220	### QX-04. Thứ tự "UT" trong tiêu chí 4.3
221	1. **A.** "UT" trong mục 4.3 là **tài liệu UT** (test case theo từng tiêu chí chấp nhận) **và báo cáo coverage** của bước 6.
222	2. Không áp dụng vì câu 1 chọn A. Dev viết unit test ở bước 4 là **đúng thứ tự**.
223	3. QA **được viết thêm test** để đủ tiêu chí chấp nhận và đạt coverage, nhưng **chỉ được sửa file test**, không sửa code sản phẩm. Nếu test của QA phát hiện lỗi thì trả về Dev sửa, và code đã sửa phải qua Reviewer lại trước khi QA chạy tiếp.
224	
225	---
226	
227	## E. Nghiệm thu bằng video (mới)
228	
229	Thay cho buổi demo trực tiếp 15 phút. Dùng để chấm phần chức năng (10 điểm), coverage (3 điểm) và giao diện (3 điểm).
230	
231	1. **Khi nào:** sau khi em nộp bài, người ra đề gửi em hướng dẫn quay video, gồm danh sách kịch bản cần làm và 3 câu hỏi riêng cho bài của em. Em nộp video trong **24 giờ** kể từ khi nhận hướng dẫn.
232	2. **Nội dung video**, theo trình tự:
233	   - chứng minh đúng bản đã nộp (`git log -1`, `git status` sạch);
234	   - xóa báo cáo coverage cũ, chạy test kèm coverage, để màn hình dừng ở kết quả test và tổng coverage backend;
235	   - xóa dữ liệu, nạp seed, khởi động app;
236	   - làm lần lượt các kịch bản trên giao diện, vừa làm vừa nói số thứ tự;
237	   - mở test BR-03, chỉ ra chỗ dùng clock giả lập để kiểm đúng ngày hạn trả;
238	   - trả lời 5 câu hỏi chung về flow và 3 câu hỏi riêng.
239	3. **Yêu cầu:**
240	   - quay **một lần liền mạch**, không cắt ghép, không tua nhanh;
241	   - dùng **đúng bản đã nộp**, không sửa code sau khi nộp;
242	   - đủ rõ để đọc chữ trong terminal và trên giao diện;
243	   - nộp kèm `test-output.txt`: toàn bộ output của lệnh chạy test kèm coverage trong video.
244	4. **Video không hợp lệ** (bị cắt, sai bản nộp, không thấy chạy coverage, không nạp seed): em được quay lại **một lần**, hoặc chuyển sang demo trực tiếp.
245	5. **Chuẩn bị từ bây giờ:** `README.md` có đủ lệnh để xóa dữ liệu và nạp seed, chạy app, chạy test kèm coverage. Danh sách kịch bản cụ thể chỉ được gửi sau khi em nộp bài.
246	
247	
```

</details>

### 🧑 Người dùng · 2026-12-03 08:15:39

```
[Request interrupted by user]
```

### 🧑 Người dùng · 2026-12-03 08:19:31

```
<ide_opened_file>The user opened the file /Users/anlt/du3-ai/library-management/specs/product.md in the IDE. This may or may not be related to the current task.</ide_opened_file>
```

### 🧑 Người dùng · 2026-12-03 08:19:31

```
hãy soạn giúp tôi cho mục list danh sách qa và checklist chấm điểm có trong giai đoạn inception dự án
```

### 🤖 Claude · 2026-12-03 08:19:41

Written for: bạn (sinh viên) và các vai BA/Reviewer/QA trong flow, dùng để kiểm tra từng mục trước các cổng duyệt.

Mình sẽ tạo một tệp mới, `specs/inception-checklist.md`, thay vì thêm vào `product.md`. Lý do: AGENTS.md quy định mỗi tệp một mục đích, và `product.md` là RD.

<details><summary>🔧 Write</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/inception-checklist.md",
  "content": "# Thư viện Sách Mini — Checklist Inception: QA và Chấm điểm\n\n**Status**: Draft | **Created**: 2026-12-03\n**Nguồn**: `specs/product.md` (RD), `docs/Bài_tập_sử_dụng_AI.md` (đề, mục 2 và 4), `answer_v1` (trả lời của người ra đề).\n\n> Tệp này gồm hai phần: **A. Danh sách QA** (kịch bản chấp nhận ↔ test) và **B. Checklist chấm điểm** (theo rubric 100 điểm). Mỗi mục đánh dấu `[ ]` và chỉ tick khi có bằng chứng (test chạy xanh, dòng chat log, dòng nhật ký, commit).\n\n## 0. Xung đột cần xử lý trước khi QA\n\n`answer_v1` thay đổi một số giả định trong RD. Các điểm dưới đây cần sửa `product.md` (qua flow change-request) trước khi viết test, vì hiện RD và câu trả lời mâu thuẫn nhau.\n\n| # | RD hiện tại | answer_v1 | Hành động |\n|---|-------------|-----------|-----------|\n| X-01 | FR-009, FR-016: xoá mềm (ẩn), giữ thông tin trên phiếu cũ | Q1-13: xoá hẳn; phiếu đã trả của sách/thành viên bị xoá theo | Sửa FR-009, FR-016, US1-10, US2-8, §9 |\n| X-02 | FR-004, FR-012: mã không được dùng lại, kể cả bản ghi đã xoá | Q1-01.2: mã của bản ghi đã xoá được nhập lại | Sửa FR-004, FR-012, OQ-05 |\n| X-03 | FR-004, FR-012: hệ thống điền sẵn mã kế tiếp, thủ thư sửa được | Q1-01.1: thủ thư nhập mã, hệ thống kiểm định dạng và trùng | Sửa FR-004, FR-012, US1-4, US2-3 |\n| X-04 | FR-024: thủ thư chọn ngày trả (mặc định hôm nay) | Q1-08.2: ngày trả luôn là hôm nay | Sửa FR-024, US3-8, US3-9 |\n| X-05 | §9: thủ thư chọn được ngày mượn (không quá hôm nay) | Q1-08.1: ngày mượn luôn là hôm nay | Sửa FR-017, FR-018, US3-1, US3-2, US3-3 |\n| X-06 | §8: thể loại là chữ tự do | Q1-04: 5 thể loại cố định (Văn học, Khoa học, Công nghệ, Thiếu nhi, Khác) | Sửa §8, FR-003, US1-3 |\n| X-07 | FR-014: thành viên sửa được họ tên và email | Q1-01.4 và Q1-07: mã và ngày đăng ký không sửa được | Đã khớp; ghi rõ trong FR-014 |\n| X-08 | FR-011, FR-002: tìm theo tên/tác giả, khớp một phần | Q1-19: một ô tìm chung; sách khớp tên hoặc tác giả; không bỏ dấu | Đã khớp; ghi rõ \"một ô\" trong FR-002 và FR-011 |\n| X-09 | §7 Out: \"sửa hoặc xoá phiếu mượn\" | Q1-14: không sửa, không huỷ; chỉ có trả. Trả phiếu đã trả thì báo lỗi | Đã khớp; bổ sung FR cho lỗi trả lần hai |\n| X-10 | Không có | Q1-05: giới hạn độ dài (tên sách 1–200, tác giả 1–100, họ tên 1–100) và số lượng ≥ 0 | Thêm FR-005 chi tiết |\n| X-11 | Không có | Q1-06: email so sánh không phân biệt hoa thường; cắt khoảng trắng đầu/cuối | Thêm vào FR-013 |\n| X-12 | Không có | Q1-03: sách còn 0 báo lỗi \"hết sách\" (mã lỗi riêng); Q1-12: thứ tự kiểm luật | Thêm vào FR-022 và DD Phiếu mượn |\n| X-13 | Không có | Q1-09: múi giờ Asia/Ho_Chi_Minh; quá hạn tính theo ngày | Thêm vào FR-027 và FR-032 |\n| X-14 | Không có | Q1-07.2: ngày đăng ký không được ở tương lai | Thêm vào FR-012 |\n| X-15 | Không có | Q1-15.2: mã phiếu do hệ thống sinh | Thêm vào §5 |\n| X-16 | Chưa có | E (video): nghiệm thu bằng video, coverage đo trên màn hình khi quay | Thêm vào §6 và §B |\n| X-17 | §8: \"Tiêu chí xác nhận\" tự do | Q4-07 và Q2-03: coverage đo theo line, loại trừ seed/config/migration bằng cấu hình | Ghi vào BD mục coverage |\n\nNếu chưa sửa RD: QA chỉ viết test theo RD đã được duyệt; các mục X-01 đến X-17 được đánh dấu `[?]`, chờ quyết định.\n\n---\n\n## A. Danh sách QA (kịch bản chấp nhận ↔ test)\n\nQuy ước tên test: `<Mã>_<mô tả>`, ví dụ `BR01_rejects_fourth_loan`. Cột **Loại**: U = unit, I = integration (API + DB), E = end-to-end (giao diện hoặc video). Cột **Trạng thái**: `[ ]` chưa viết, `[T]` đã viết, `[P]` đã pass khi chạy thật.\n\n### A1. Sách (US1)\n\n| Mã QA | Nguồn | Kịch bản (Given / When / Then rút gọn) | Tên test | Loại | Trạng thái |\n|-------|-------|----------------------------------------|----------|------|-----------|\n| QA-SACH-01 | US1-1, FR-001 | Danh sách hiện đủ mã, tên, tác giả, thể loại, số lượng, số còn lại | `FR001_book_list_shows_all_columns` | I, E | `[ ]` |\n| QA-SACH-02 | US1-2, FR-002 | Tìm \"dế mèn\" và \"tô hoài\" đều ra sách Dế Mèn | `FR002_search_matches_title_or_author_partial` | U, I | `[ ]` |\n| QA-SACH-03 | US1-3, FR-003 | Lọc theo thể loại chỉ ra sách đúng thể loại; kết hợp với tìm kiếm | `FR003_filter_by_category_combined_with_search` | I | `[ ]` |\n| QA-SACH-04 | US1-4, FR-004 | Form thêm sách có ô mã (theo X-03) | `FR004_add_form_requires_book_code` | E | `[ ]` |\n| QA-SACH-05 | US1-5, FR-005 | Lưu form hợp lệ, số còn lại bằng số lượng | `FR005_create_book_sets_remaining_to_quantity` | I | `[ ]` |\n| QA-SACH-06 | US1-6, FR-004 | Mã sai định dạng hoặc trùng bị từ chối, có mã lỗi tiếng Việt | `FR004_rejects_invalid_or_duplicate_book_code` | U, I | `[ ]` |\n| QA-SACH-07 | US1-7, FR-006 | API sửa sách không đổi được mã | `FR006_update_book_ignores_code_change` | I | `[ ]` |\n| QA-SACH-08 | US1-8, FR-007 | Sách 5 cuốn, 3 đang mượn, sửa về 2 bị từ chối | `FR007_rejects_quantity_below_loaned` | U, I | `[ ]` |\n| QA-SACH-09 | US1-9, FR-008, BR-04 | Sách còn phiếu chưa trả không xoá được | `BR04_rejects_delete_book_with_unreturned_loan` | I | `[ ]` |\n| QA-SACH-10 | US1-10, FR-009 | Sách không còn phiếu chưa trả bị xoá; biến khỏi danh sách và lựa chọn lập phiếu (theo X-01) | `FR009_delete_book_without_open_loans` | I, E | `[ ]` |\n| QA-SACH-11 | Q1-05.2 | Tên sách 201 ký tự bị từ chối; chỉ có khoảng trắng coi là để trống | `FR005_rejects_book_title_over_200_chars` | U | `[ ]` |\n| QA-SACH-12 | Q1-05.4 | Số lượng âm bị từ chối; số lượng 0 được lưu | `FR005_quantity_zero_allowed_negative_rejected` | U | `[ ]` |\n| QA-SACH-13 | Q1-04 | Thể loại ngoài 5 giá trị cố định bị từ chối (theo X-06) | `FR005_rejects_unknown_category` | U | `[ ]` |\n| QA-SACH-14 | Q1-05.5 | Hai sách trùng tên và tác giả vẫn lưu được, khác mã | `FR005_duplicate_title_author_allowed_distinct_codes` | I | `[ ]` |\n| QA-SACH-15 | Edge | Danh sách rỗng hoặc tìm không ra: hiện \"không có dữ liệu\", không hiện bảng trống | `Edge_empty_list_shows_message` | E | `[ ]` |\n\n### A2. Thành viên (US2)\n\n| Mã QA | Nguồn | Kịch bản | Tên test | Loại | Trạng thái |\n|-------|-------|----------|----------|------|-----------|\n| QA-TV-01 | US2-1, FR-010 | Danh sách hiện đủ mã, họ tên, email, ngày đăng ký, số sách chưa trả | `FR010_member_list_shows_all_columns` | I, E | `[ ]` |\n| QA-TV-02 | US2-2, FR-011 | Tìm \"văn an\" và \"an.nguyen\" ra \"Nguyễn Văn An\" | `FR011_search_matches_name_or_email_partial` | U, I | `[ ]` |\n| QA-TV-03 | US2-3, FR-012 | Form thêm có ô mã (theo X-03) | `FR012_add_form_requires_member_code` | E | `[ ]` |\n| QA-TV-04 | US2-4, FR-012 | Thành viên mới có ngày đăng ký là hôm nay, số sách chưa trả là 0 | `FR012_create_member_defaults_today_and_zero_loans` | I | `[ ]` |\n| QA-TV-05 | US2-5, FR-013 | Email trùng (không phân biệt hoa thường) bị từ chối khi thêm và khi sửa | `FR013_rejects_duplicate_email_case_insensitive` | U, I | `[ ]` |\n| QA-TV-06 | US2-6, FR-013 | Email sai định dạng, mã sai định dạng hoặc trùng bị từ chối | `FR013_rejects_invalid_email_and_member_code` | U, I | `[ ]` |\n| QA-TV-07 | US2-7, FR-015, BR-04 | Thành viên còn phiếu chưa trả không xoá được | `BR04_rejects_delete_member_with_unreturned_loan` | I | `[ ]` |\n| QA-TV-08 | US2-8, FR-016 | Thành viên không còn phiếu chưa trả bị xoá; các phiếu đã trả bị xoá theo (X-01) | `FR016_delete_member_cascades_returned_loans` | I, E | `[ ]` |\n| QA-TV-09 | Q1-06.2 | Email có khoảng trắng đầu/cuối được cắt trước khi kiểm và lưu | `FR013_trims_email_before_validate_and_save` | U | `[ ]` |\n| QA-TV-10 | Q1-07.2 | Ngày đăng ký chọn ngày tương lai bị từ chối | `FR012_rejects_future_registration_date` | U | `[ ]` |\n| QA-TV-11 | Q1-05.2 | Họ tên 101 ký tự bị từ chối | `FR013_rejects_member_name_over_100_chars` | U | `[ ]` |\n| QA-TV-12 | FR-014 | Sửa họ tên và email được; mã và ngày đăng ký không đổi được | `FR014_update_member_keeps_code_and_date` | I | `[ ]` |\n\n### A3. Mượn và trả (US3)\n\n| Mã QA | Nguồn | Kịch bản | Tên test | Loại | Trạng thái |\n|-------|-------|----------|----------|------|-----------|\n| QA-MUON-01 | US3-1, FR-019 | Mượn ngày 2026-12-01 thì hạn trả là 2026-12-15; số còn lại giảm 1; số chưa trả của thành viên tăng 1 | `BR02_due_date_is_loan_plus_14_days` | U, I | `[ ]` |\n| QA-MUON-02 | US3-2, X-05 | Ngày mượn luôn là hôm nay; không chọn được ngày khác | `FR017_loan_date_is_today` | E | `[ ]` |\n| QA-MUON-03 | US3-3, FR-018 | Ngày mượn sau hôm nay bị từ chối (nếu còn áp dụng sau X-05) | `FR018_rejects_future_loan_date` | U | `[ ]` |\n| QA-MUON-04 | US3-4, FR-020, BR-01 | Thành viên đang có 3 phiếu chưa trả, lập phiếu thứ 4 bị từ chối | `BR01_rejects_fourth_loan` | I | `[ ]` |\n| QA-MUON-05 | US3-5, FR-021, BR-03 | Thành viên có phiếu quá hạn không mượn thêm được | `BR03_rejects_loan_when_overdue` | I | `[ ]` |\n| QA-MUON-06 | US3-6, FR-022, Q1-03 | Sách còn 0 báo lỗi \"hết sách\" với mã lỗi riêng | `FR022_rejects_loan_when_no_copy_left` | I | `[ ]` |\n| QA-MUON-07 | US3-7, FR-023 | Cùng một sách, cuốn trước chưa trả, vẫn mượn được cuốn thứ hai nếu thoả luật | `FR023_same_book_allowed_twice_when_within_limits` | I | `[ ]` |\n| QA-MUON-08 | US3-8, FR-024 | Trả phiếu chưa trả: trạng thái \"Đã trả\"; số còn lại +1; số chưa trả của thành viên −1 | `FR024_return_restores_counts` | I | `[ ]` |\n| QA-MUON-09 | US3-9, FR-024 | Ngày trả trước ngày mượn hoặc sau hôm nay bị từ chối (nếu còn áp dụng sau X-04) | `FR024_rejects_return_date_out_of_range` | U | `[ ]` |\n| QA-MUON-10 | US3-10, FR-025 | Trả phiếu đã trả lần nữa bị từ chối, có mã lỗi | `FR025_rejects_double_return` | U, I | `[ ]` |\n| QA-MUON-11 | Q1-14 | Không có API sửa hoặc huỷ phiếu mượn (trả 404 hoặc 405) | `Q1_14_loan_has_no_update_or_cancel_endpoint` | I | `[ ]` |\n| QA-MUON-12 | Q1-12 | Vi phạm nhiều luật cùng lúc: chỉ trả đúng một lỗi theo thứ tự cố định (ví dụ hết sách trước BR-03, BR-01) | `Q1_12_reports_first_violated_rule_only` | U, I | `[ ]` |\n| QA-MUON-13 | Q1-09 | Hạn trả 15/12: ngày 15/12 vẫn \"Đang mượn\"; ngày 16/12 là \"Quá hạn\" (dùng clock giả) | `BR03_due_day_not_overdue_next_day_overdue` | U | `[ ]` |\n| QA-MUON-14 | Q1-11.2 | Hai phiếu cùng mã sách tính là hai cuốn trong BR-01 | `BR01_two_loans_same_book_count_as_two` | I | `[ ]` |\n| QA-MUON-15 | Edge | Trả đúng hạn hoặc sau hạn đều chuyển \"Đã trả\", không có tiền phạt | `Edge_return_after_due_no_fine` | I | `[ ]` |\n\n### A4. Danh sách phiếu và quá hạn (US4)\n\n| Mã QA | Nguồn | Kịch bản | Tên test | Loại | Trạng thái |\n|-------|-------|----------|----------|------|-----------|\n| QA-PHIEU-01 | US4-1, FR-026 | Danh sách phiếu hiện đủ cột (theo Q1-15.1) | `FR026_loan_list_shows_all_columns` | I, E | `[ ]` |\n| QA-PHIEU-02 | US4-2, FR-027 | Hôm nay 16/12, phiếu hạn 15/12 chưa trả hiện \"Quá hạn\" và nổi bật | `FR027_overdue_when_today_after_due` | U, E | `[ ]` |\n| QA-PHIEU-03 | US4-3, FR-027 | Hôm nay 15/12, phiếu hạn 15/12 chưa trả hiện \"Đang mượn\" | `FR027_not_overdue_on_due_day` | U | `[ ]` |\n| QA-PHIEU-04 | US4-4, FR-028 | Lọc từng trạng thái; mỗi phiếu chỉ thuộc đúng một trạng thái | `FR028_filter_status_mutually_exclusive` | I | `[ ]` |\n| QA-PHIEU-05 | US4-5, FR-031 | Dữ liệu mẫu có đủ ba trạng thái và ít nhất 1 phiếu quá hạn | `FR031_seed_has_all_statuses_and_overdue` | I | `[ ]` |\n| QA-PHIEU-06 | FR-029 | Phiếu quá hạn hiện nổi bật (kiểm bằng giao diện) | `FR029_overdue_row_highlighted` | E | `[ ]` |\n| QA-PHIEU-07 | Q1-10.3 | Trạng thái không lưu cố định; đổi ngày hệ thống là trạng thái đổi theo | `FR027_status_computed_not_stored` | U | `[ ]` |\n\n### A5. Chung\n\n| Mã QA | Nguồn | Kịch bản | Tên test | Loại | Trạng thái |\n|-------|-------|----------|----------|------|-----------|\n| QA-CHUNG-01 | FR-030 | Mọi lỗi có mã lỗi và thông báo tiếng Việt | `FR030_every_error_has_code_and_vi_message` | U, I | `[ ]` |\n| QA-CHUNG-02 | FR-032 | Mọi luật lấy \"hôm nay\" từ một nguồn duy nhất, thay được trong test | `FR032_today_comes_from_single_clock` | U | `[ ]` |\n| QA-CHUNG-03 | Q1-09.3 | Múi giờ Asia/Ho_Chi_Minh khi tính \"hôm nay\" | `FR032_today_uses_ho_chi_minh_timezone` | U | `[ ]` |\n| QA-CHUNG-04 | SC-002 | Sau mỗi thao tác mượn, trả, sửa số lượng, số còn lại và số chưa trả khớp các phiếu | `SC002_counts_match_loans_after_each_operation` | I | `[ ]` |\n| QA-CHUNG-05 | Q1-13.2 | Xoá sách hoặc thành viên không gây lỗi khoá ngoại | `Q1_13_delete_has_no_foreign_key_error` | I | `[ ]` |\n| QA-CHUNG-06 | Q2-03.3 | Các file seed, cấu hình, migration được loại trừ khỏi coverage; service, controller, truy cập dữ liệu và validate thì không | (cấu hình test runner) | — | `[ ]` |\n\n---\n\n## B. Checklist chấm điểm (100 điểm)\n\nMỗi dòng ghi rõ **bằng chứng** người chấm cần thấy. Điểm theo rubric trong `docs/Bài_tập_sử_dụng_AI.md`, mục 4. Cập nhật theo answer_v1: nghiệm thu bằng video thay cho demo 15 phút, coverage đo trên màn hình khi quay.\n\n### B1. Tư duy và cách hỏi AI (25 điểm, chấm qua chat log)\n\n| Tiêu chí | Điểm | Bằng chứng | Trạng thái |\n|----------|------|-----------|-----------|\n| Chia việc thành bước nhỏ, mỗi lần hỏi một mục tiêu rõ | 5 | Chat log có chuỗi bước RD → BD → DD → code, mỗi phiên một mục tiêu | `[ ]` |\n| Cung cấp đúng ngữ cảnh, trỏ tới tệp và luật | 5 | Chat log trỏ tới `specs/`, `AGENTS.md`, không dán lại toàn bộ | `[ ]` |\n| Dùng AI dựng quy trình, phản biện và chọn lọc | 5 | Chat log có đề xuất AI bị loại và lý do | `[ ]` |\n| Phản biện và kiểm chứng, chạy test thật | 5 | Chat log có lần AI sai, yêu cầu bằng chứng, output test | `[ ]` |\n| Phát hiện chỗ mơ hồ trong đề và hỏi lại | 5 | RD có mục câu hỏi và trả lời (product.md §9), chat log hỏi người ra đề | `[ ]` |\n\n### B2. Kiểm soát AI và cổng duyệt (20 điểm)\n\n| Tiêu chí | Điểm | Bằng chứng | Trạng thái |\n|----------|------|-----------|-----------|\n| Mỗi cổng duyệt có dấu vết trong nhật ký (ngày, kết quả, lý do) | 5 | `specs/logs/journal.md` khớp chat log | `[ ]` |\n| Reviewer chạy phiên riêng, không sửa code, có yêu cầu sửa thật | 5 | Transcript subagent Reviewer, review report có yêu cầu sửa (Q4-01), Dev sửa và Reviewer duyệt lại | `[ ]` |\n| Ít nhất 2 luật được công cụ ép buộc, có bằng chứng đã chặn | 5 | Hook hoặc permission chặn có log trong chat | `[ ]` |\n| Mỗi lần AI sai dẫn tới sửa thư mục AI; có tệp so sánh | 5 | Nhật ký ghi lỗi và sửa flow; `specs/logs/comparison.md` có ≥ 3 điểm khác cụ thể (Q2-08) | `[ ]` |\n\n### B3. Quy trình RD → BD → DD và thư mục AI (20 điểm)\n\n| Tiêu chí | Điểm | Bằng chứng | Trạng thái |\n|----------|------|-----------|-----------|\n| Đủ RD, BD, DD, Code Review, UT; đúng thứ tự | 8 | Commit theo thứ tự; `specs/product.md`, `architecture.md`, `dd/`, `review/`, `ut/` | `[ ]` |\n| 5 vai rõ ràng, giới hạn được phạm vi | 4 | `.claude/agents/` hoặc `roles/` có làm / không làm / đầu ra | `[ ]` |\n| Luật kiểm chứng được (có ngưỡng, tên, đường dẫn) | 4 | `principles.md` có ngưỡng coverage 80% và đường dẫn cụ thể | `[ ]` |\n| Tệp tự nạp ngắn, trỏ về thư mục AI; README đủ dùng | 4 | `CLAUDE.md` và `AGENTS.md` ngắn; `README.md` gốc có hướng dẫn flow | `[ ]` |\n\n### B4. Đóng gói và vòng phản hồi ngược (15 điểm)\n\n| Tiêu chí | Điểm | Bằng chứng | Trạng thái |\n|----------|------|-----------|-----------|\n| Workflow thêm entity dùng cho cả 3 entity | 5 | Skill `add-entity` được gọi với book, member, loan | `[ ]` |\n| Yêu cầu thay đổi qua flow: commit RD/BD/DD trước commit code | 6 | Hai commit liên tiếp, docs trước code, có ghi nhật ký \"Thay đổi\" | `[ ]` |\n| Có skill hoặc command được gọi lại ít nhất 2 lần | 4 | Chat log hoặc nhật ký ghi hai lần gọi trở lên | `[ ]` |\n\n### B5. Sản phẩm và Unit Test (20 điểm)\n\n| Tiêu chí | Điểm | Bằng chứng | Trạng thái |\n|----------|------|-----------|-----------|\n| Đủ chức năng, đúng 4 luật và yêu cầu thay đổi (kiểm trong video) | 10 | Video nghiệm thu, kịch bản A1–A4 chạy được | `[ ]` |\n| Mỗi BR và chức năng có unit test, tên test chứa mã | 4 | Danh sách test có `BR01_`…`BR04_`, `FR0xx_` | `[ ]` |\n| Coverage backend ≥ 80% | 3 | `test-output.txt` và số hiện trong video (Q2-03, Q4-07) | `[ ]` |\n| Giao diện dùng được đủ chức năng, hiển thị lỗi | 3 | Video nghiệm thu | `[ ]` |\n\n### B6. Điều kiện trừ điểm (kiểm trước khi nộp)\n\n| Điều kiện | Hậu quả | Kiểm tra | Trạng thái |\n|-----------|---------|----------|-----------|\n| Code có trước RD hoặc BD trong lịch sử commit | Tổng tối đa 50 | `git log --reverse` | `[ ]` |\n| Thiếu `.git` hoặc thiếu chat log | Tổng tối đa 50 | Nén zip giữ `.git`; có `_chat/` (Q4-05) | `[ ]` |\n| Nhật ký không khớp chat log | Tổng tối đa 50 | So ngày và thứ tự (Q4-03) | `[ ]` |\n| Sửa tay code không ghi nhật ký | Tổng tối đa 50 | Mọi sửa tay có nhật ký (QX-03) | `[ ]` |\n| Sửa tay code có ghi nhật ký | Không trần 50, nhưng trừ điểm kiểm soát AI | Nhật ký chỉ rõ lý do và file | `[ ]` |\n| Commit mỗi ngày làm bài | Trừ theo rubric | Mỗi ngày trong 3 ngày có ít nhất một commit (Q4-06) | `[ ]` |\n\n### B7. Checklist video nghiệm thu (sau khi nộp)\n\n| Bước | Bằng chứng | Trạng thái |\n|------|-----------|-----------|\n| Chứng minh đúng bản đã nộp: `git log -1`, `git status` sạch | Video | `[ ]` |\n| Xoá báo cáo coverage cũ, chạy test kèm coverage, dừng ở tổng coverage backend | Video, `test-output.txt` | `[ ]` |\n| Xoá dữ liệu, nạp seed, khởi động app theo đúng `README.md` | Video | `[ ]` |\n| Làm lần lượt kịch bản A1–A4 trên giao diện, nói số thứ tự | Video | `[ ]` |\n| Mở test BR-03, chỉ chỗ dùng clock giả lập | Video | `[ ]` |\n| Trả lời 5 câu hỏi chung và 3 câu hỏi riêng trong 24 giờ | Video | `[ ]` |\n| Quay một lần liền mạch, không cắt ghép, dùng đúng bản đã nộp | Video | `[ ]` |\n"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
File created successfully at: /Users/anlt/du3-ai/library-management/specs/inception-checklist.md (file state is current in your context — no need to Read it back)
```

</details>

### 🤖 Claude · 2026-12-03 08:20:22

Mình đã soạn xong checklist inception tại [specs/inception-checklist.md](specs/inception-checklist.md). Mình đặt trong tệp riêng thay vì `product.md`, vì AGENTS.md quy định RD chỉ chứa yêu cầu. Nếu bạn muốn gộp vào RD thì mình chuyển.

Tệp gồm hai phần chính:

- **A. Danh sách QA** (khoảng 60 kịch bản): mỗi dòng nối với một mục US, FR, BR hoặc câu trả lời Q, kèm tên test theo quy ước `BR01_…`, `FR0xx_…`, loại test và trạng thái.
- **B. Checklist chấm điểm**: bám theo rubric 100 điểm trong đề. Mỗi tiêu chí có bằng chứng cần có và ô tick. Phần B6 liệt kê các điều kiện trừ điểm, phần B7 là checklist video nghiệm thu.

**Quan trọng:** `answer_v1` mâu thuẫn với RD ở 17 điểm, và tệp có bảng mục 0 để liệt kê chúng. Các mâu thuẫn quan trọng nhất:

- **Xóa:** RD ghi xóa mềm (FR-009, FR-016), nhưng answer_v1 ghi xóa hẳn và xóa theo các phiếu đã trả (Q1-13).
- **Mã đã xóa:** RD cấm dùng lại, answer_v1 cho phép (Q1-01).
- **Mã sách:** RD tự sinh mã kế tiếp, answer_v1 để thủ thư nhập (Q1-01).
- **Ngày mượn và ngày trả:** RD cho thủ thư chọn, answer_v1 cố định là hôm nay (Q1-08).
- **Thể loại:** RD là chữ tự do, answer_v1 là 5 giá trị cố định (Q1-04).

Các QA mang tính xung đột này được đánh dấu cần chờ RD được sửa qua change-request. Nếu chưa sửa, QA chỉ nên viết test theo RD đã duyệt.

Mình chưa commit tệp này, vì bạn chưa yêu cầu commit. Bước tiếp theo đề xuất là sửa `product.md` theo answer_v1 qua flow change-request, rồi mới viết test.
