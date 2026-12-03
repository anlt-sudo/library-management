# Chat log 2026-12-03_02_qa-questions

- Phiên: `3a5613bd-ad0e-48f3-8264-ad8cfd04045d`
- Nội dung: Soạn câu hỏi nghiệp vụ và thang chấm điểm (chỉ hỏi đáp)
- Thời gian: 2026-12-03 08:36 → 2026-12-03 09:14 (giờ VN)
- Bản gốc: [raw/3a5613bd-ad0e-48f3-8264-ad8cfd04045d.jsonl](raw/3a5613bd-ad0e-48f3-8264-ad8cfd04045d.jsonl)
- Sinh tự động bởi `export_chat.py`, không sửa tay.


### 🧑 Người dùng · 2026-12-03 08:36:46

```
@docs/Bài_tập_sử_dụng_AI.md  soạn list câu hỏi có trong bài tập liên quan đến nghiệp vụ và thang chấm điểm trong bài, giả định là ứng dụng của tôi chưa hoàn thiện và chỉ đang trong giai đoạn init nên bạn hãy loại bỏ đi những evidence liên quan.
```

### 🤖 Claude · 2026-12-03 08:37:48

# Câu hỏi nghiệp vụ và thang điểm (bản cho giai đoạn init)

## A. Những chỗ đề chưa rõ, cần hỏi lại người ra đề

Đề ghi rõ: *"Đề cố ý để lại một số chỗ chưa rõ. Phát hiện và hỏi lại người ra đề là một phần của bài."* Dưới đây là các câu hỏi rút từ mục 1, xếp theo từng phần.

### 1. Quản lý Sách (mục 1.1)
| # | Câu hỏi |
|---|---|
| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Khi xoá một sách, mã đó có được dùng lại không? |
| S2 | "Số còn lại" được tính ra (số lượng trừ số phiếu chưa trả) hay lưu thành một cột riêng? |
| S3 | Số lượng nhỏ nhất là 0 hay 1? Có giới hạn trên không? |
| S4 | Nếu sửa số lượng xuống thấp hơn số cuốn đang cho mượn thì chặn hay cho phép? |
| S5 | Thể loại chọn từ danh sách cố định hay nhập tự do? Có cần màn hình quản lý thể loại không? |
| S6 | Có cho phép hai sách trùng cả tên lẫn tác giả không? |
| S7 | Tìm kiếm có phân biệt hoa thường và dấu tiếng Việt không? Khớp một phần hay khớp toàn bộ? Một ô tìm chung cho tên và tác giả, hay hai ô riêng? |
| S8 | Trường nào bắt buộc, và mỗi trường dài tối đa bao nhiêu ký tự? |
| S9 | Sách chỉ còn phiếu **đã trả** thì có xoá được không? Nếu được, lịch sử phiếu mượn của sách đó xử lý thế nào (xoá cứng hay xoá mềm)? |

### 2. Quản lý Thành viên (mục 1.2)
| # | Câu hỏi |
|---|---|
| M1 | Mã `M0001` có tự sinh không? Có dùng lại mã sau khi xoá không? |
| M2 | Khi kiểm tra email trùng, có phân biệt hoa thường không? Có bỏ khoảng trắng đầu cuối không? Kiểm tra định dạng email đến mức nào? |
| M3 | "Ngày đăng ký" tự lấy ngày hôm nay hay thủ thư nhập? Có được sửa không? Có được là ngày trong tương lai không? |
| M4 | "Số sách chưa trả" có tính cả phiếu đang quá hạn không? |
| M5 | Thành viên chỉ còn phiếu đã trả thì có xoá được không? Lịch sử phiếu của họ xử lý thế nào? |
| M6 | Họ tên có bắt buộc không? Giới hạn độ dài và ký tự cho phép là gì? |

### 3. Mượn & Trả (mục 1.3)
| # | Câu hỏi |
|---|---|
| L1 | Ngày mượn luôn là hôm nay, hay thủ thư được chọn ngày trong quá khứ? |
| L2 | Ngày trả luôn là hôm nay, hay được chọn? |
| L3 | Lọc "Đang mượn" có gồm cả phiếu quá hạn không, hay ba trạng thái tách rời nhau? |
| L4 | Phiếu trả trễ, sau khi đã trả, có cần đánh dấu "trả trễ" không, hay chỉ hiện "Đã trả"? |
| L5 | Một thành viên có được mượn hai cuốn của cùng một đầu sách cùng lúc không? |
| L6 | Khi sách có số còn lại bằng 0 thì chặn mượn với mã lỗi nào? (Đề không có BR cho trường hợp này) |
| L7 | Trả một phiếu đã trả rồi thì báo lỗi gì? |
| L8 | Có được sửa, huỷ hoặc xoá phiếu tạo nhầm không? |
| L9 | "Hiển thị nổi bật" cụ thể là gì (màu, nhãn)? Có cần hiện số ngày quá hạn không? Chỉ ở danh sách phiếu, hay cả ở màn hình thành viên? |
| L10 | Danh sách phiếu có cần tìm theo thành viên hoặc sách không? Sắp xếp theo tiêu chí nào? |

### 4. Luật nghiệp vụ (mục 1.4)
| # | Câu hỏi |
|---|---|
| BR-a | **BR-01**: phiếu quá hạn có được tính vào giới hạn 3 cuốn không? |
| BR-b | **BR-02**: 14 ngày tính theo ngày lịch hay ngày làm việc? Ví dụ mượn ngày 1, hạn trả là ngày 15: vậy đến ngày 15 đã tính là quá hạn chưa, hay phải từ ngày 16? |
| BR-c | **BR-03**: "quá hạn" nghĩa là hôm nay lớn hơn hạn trả, hay lớn hơn hoặc bằng? "Hôm nay" lấy theo múi giờ nào? |
| BR-d | Khi một yêu cầu vi phạm cùng lúc BR-01, BR-03 và hết sách, hệ thống trả mã lỗi nào trước? (thứ tự kiểm tra luật) |
| BR-e | **BR-04**: chỉ chặn xoá khi còn phiếu chưa trả. Còn khi chỉ có phiếu đã trả thì sao? (liên quan S9, M5) |
| BR-f | "Quá hạn" là một trạng thái lưu trong DB, hay được suy ra từ ngày mỗi lần truy vấn? |

### 5. Phần chung
| # | Câu hỏi |
|---|---|
| G1 | Mã lỗi theo định dạng nào (ví dụ `BOOK_NOT_FOUND` hay `E001`)? Lỗi validate có cần chỉ rõ từng trường không? |
| G2 | Các danh sách có cần phân trang không? Mỗi trang bao nhiêu dòng? |
| G3 | Dữ liệu mẫu cần bao nhiêu sách, thành viên và phiếu? Ngoài một phiếu quá hạn, có cần thêm trường hợp nào (thành viên đã đủ 3 cuốn, sách đã hết)? |
| G4 | Giao diện có phải toàn bộ bằng tiếng Việt không? Ngày hiển thị theo định dạng nào (`dd/MM/yyyy`)? |

---

## B. Thang điểm, đã bỏ phần bằng chứng

Tôi đã bỏ các tiêu chí chỉ chấm được bằng dấu vết phát sinh trong quá trình làm (nhật ký cổng duyệt, lần AI làm sai, tệp so sánh, demo, người chấm chạy lại), và bỏ các vế "có bằng chứng…" trong các tiêu chí còn lại. Phần còn lại là **90 điểm**.

### 4.1. Tư duy & cách hỏi AI (25)
| Nội dung | Điểm |
|---|---|
| Chia việc thành bước nhỏ, mỗi lần hỏi AI một mục tiêu rõ ràng | 5 |
| Trỏ tới tệp hoặc luật cần đọc, thay vì dán lại hay để AI tự đoán | 5 |
| Dùng AI để dựng chính quy trình: hỏi về cơ chế công cụ, để AI đề xuất rồi phản biện và chọn lọc | 5 |
| Phản biện và kiểm chứng đầu ra của AI, chạy test thật | 5 |
| Phát hiện chỗ mơ hồ trong đề và hỏi lại, không để AI tự bịa (xem phần A) | 5 |

### 4.2. Kiểm soát AI & cổng duyệt (10)
| Nội dung | Điểm |
|---|---|
| Reviewer chạy phiên riêng và không được sửa code | 5 |
| Có ít nhất 2 luật được công cụ ép buộc (permission hoặc hook) | 5 |

### 4.3. Quy trình RD → BD → DD & thư mục AI (20)
| Nội dung | Điểm |
|---|---|
| Đủ RD, BD, DD, Code Review, UT; đúng thứ tự; tệp sau dựa trên tệp trước | 8 |
| 5 vai rõ ràng, giới hạn được phạm vi của AI | 4 |
| Luật kiểm chứng được (có ngưỡng, tên, đường dẫn cụ thể) | 4 |
| Tệp tự nạp ngắn, trỏ về thư mục AI; README đủ để người khác dùng flow | 4 |

### 4.4. Đóng gói & vòng phản hồi ngược (15)
| Nội dung | Điểm |
|---|---|
| Một workflow thêm entity dùng chung cho cả 3 entity | 5 |
| Yêu cầu thay đổi đi qua flow: sửa RD/BD/DD trước, sửa code sau | 6 |
| Có skill hoặc command gọi lại được | 4 |

### 4.5. Sản phẩm & Unit Test (20)
| Nội dung | Điểm |
|---|---|
| Đủ chức năng, đúng 4 luật BR và yêu cầu thay đổi | 10 |
| Mỗi BR và mỗi chức năng có unit test, tên test chứa mã (ví dụ `BR01_rejects_fourth_loan`) | 4 |
| Coverage backend ≥ 80%, "hôm nay" thay được trong test | 3 |
| Giao diện dùng được đủ chức năng và hiển thị thông báo lỗi | 3 |

### Các trường hợp bị giới hạn tối đa 50 điểm
Vẫn cần lưu ý ngay từ giai đoạn init:
- Code có trước RD/BD trong lịch sử commit.
- Sửa tay code mà không ghi nhật ký.

**Đã bỏ khỏi thang điểm** (10đ): nhật ký từng cổng duyệt (5đ) và việc "mỗi lần AI sai dẫn tới sửa thư mục AI, kèm tệp so sánh" (5đ). Cũng đã bỏ các điều kiện kiểm khi nộp bài như thiếu `.git` hay thiếu chat log.

Nếu bạn muốn, tôi có thể lưu phần A thành một tệp trong `specs/` để dùng làm mục "câu hỏi còn mơ hồ" của RD.

### 🧑 Người dùng · 2026-12-03 08:41:51

```
cập nhật lại phần B giúp tôi vì hiện tại tôi cần câu hỏi liên quan đến mục chấm điểm
```

### 🤖 Claude · 2026-12-03 08:42:25

# Phần B (cập nhật): Câu hỏi cần làm rõ về thang chấm điểm

Các câu hỏi bám theo 90 điểm còn lại sau khi bỏ phần bằng chứng. Mỗi câu nhằm làm rõ **thế nào thì được tính là đạt**, để bạn dựng flow đúng hướng ngay từ giai đoạn init.

### 4.1. Tư duy & cách hỏi AI (25đ)
| # | Tiêu chí (điểm) | Câu hỏi cần làm rõ |
|---|---|---|
| Q1 | Chia việc thành bước nhỏ (5) | "Một mục tiêu rõ ràng" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu AI làm nhiều việc liên quan nhau thì có bị trừ điểm không? |
| Q2 | Trỏ đúng ngữ cảnh (5) | Nhắc tên tệp trong prompt (ví dụ `@specs/product.md`) là đủ, hay phải trỏ tới từng mục hoặc mã luật cụ thể? Dán một đoạn ngắn từ đề vào prompt thì có bị coi là "dán lại" không? |
| Q3 | Dùng AI dựng quy trình (5) | Dùng skill hoặc template có sẵn của công cụ (ví dụ `/init`) để sinh flow thì có được tính không, hay phải để AI đề xuất từ đầu? Mức "phản biện, chọn lọc" tối thiểu là bao nhiêu lần bác bỏ hoặc chỉnh sửa đề xuất của AI? |
| Q4 | Phản biện và kiểm chứng (5) | Bảo AI tự chạy test rồi đọc output có được tính là "chạy test thật" không, hay người học phải tự chạy trong terminal? |
| Q5 | Hỏi lại chỗ mơ hồ (5) | Câu hỏi gửi cho ai và qua kênh nào? Có cần một số lượng tối thiểu không? Câu hỏi chưa được trả lời thì ghi giả định vào RD có được chấp nhận không? |

### 4.2. Kiểm soát AI & cổng duyệt (10đ)
| # | Tiêu chí (điểm) | Câu hỏi cần làm rõ |
|---|---|---|
| Q6 | Reviewer phiên riêng, không sửa code (5) | "Phiên riêng" có nghĩa là bắt buộc một cửa sổ hoặc tiến trình CLI khác, hay một subagent có context riêng (ví dụ Agent tool) cũng được tính? Reviewer có được ghi tệp báo cáo không, và có bắt buộc chỉ ghi được vào thư mục review không? |
| Q7 | ≥ 2 luật được công cụ ép buộc (5) | Những cơ chế nào được tính: permission `deny` trong settings, hook, giới hạn tools của agent, pre-commit git hook, CI? Hai luật dùng chung một cơ chế (ví dụ hai dòng `deny`) có được tính là 2 không? Pre-commit hook chạy lint/test có được tính là "công cụ AI ép buộc" không? |

### 4.3. Quy trình RD → BD → DD & thư mục AI (20đ)
| # | Tiêu chí (điểm) | Câu hỏi cần làm rõ |
|---|---|---|
| Q8 | Đủ tài liệu, đúng thứ tự, tệp sau dựa trên tệp trước (8) | "Dựa trên tệp trước" được đánh giá thế nào: phải dẫn chiếu mã (BR-xx, AC-xx) giữa các tệp, hay chỉ cần nội dung khớp? Thư mục có bắt buộc theo ví dụ `ai/01_RD…` không, hay đặt ở chỗ khác (ví dụ `specs/`) và có README trỏ tới là được? RD/BD có được tách thành nhiều tệp không? |
| Q9 | 5 vai rõ ràng (4) | 5 vai bắt buộc đúng tên BA, Architect, Dev, Reviewer, QA, hay được đổi tên hoặc gộp vai? Mỗi vai có bắt buộc là một subagent thật của công cụ không, hay một tệp mô tả là đủ? |
| Q10 | Luật kiểm chứng được (4) | Cần bao nhiêu luật cứng thì đạt? Mỗi luật có bắt buộc đủ cả ba yếu tố (ngưỡng, tên, đường dẫn) không? Luật dạng "code phải khớp BD" có được coi là kiểm chứng được không? |
| Q11 | Tệp tự nạp ngắn, README đủ dùng (4) | "Ngắn" là tối đa bao nhiêu dòng? Có được dùng `CLAUDE.md` trỏ sang `AGENTS.md` rồi mới trỏ về thư mục AI (hai tầng) không? README dành cho người học chấm bằng tiêu chí gì: người khác clone về chạy được flow mà không cần hỏi thêm? |

### 4.4. Đóng gói & vòng phản hồi ngược (15đ)
| # | Tiêu chí (điểm) | Câu hỏi cần làm rõ |
|---|---|---|
| Q12 | Workflow thêm entity dùng cho cả 3 entity (5) | Nếu entity Phiếu mượn cần thêm bước riêng (ví dụ kiểm tra BR liên entity), thì thêm tham số hoặc nhánh vào workflow có còn được tính là "không phải giải thích lại" không? |
| Q13 | Yêu cầu thay đổi đi qua flow (6) | Chỉ cần commit tài liệu đứng trước commit code, hay bắt buộc mỗi bước sửa RD, BD, DD là một commit riêng? Nếu yêu cầu thay đổi chỉ ảnh hưởng DD (không đụng RD/BD) thì có được bỏ qua RD/BD không? |
| Q14 | Skill/command gọi lại được (4) | Workflow ở dạng tệp markdown mà người học bảo AI "đọc và làm theo" có được tính không, hay bắt buộc là skill hoặc slash command gọi được trực tiếp? |

### 4.5. Sản phẩm & Unit Test (20đ)
| # | Tiêu chí (điểm) | Câu hỏi cần làm rõ |
|---|---|---|
| Q15 | Đủ chức năng, đúng 4 BR và yêu cầu thay đổi (10) | Chấm theo từng chức năng (mỗi chức năng một mức điểm) hay đạt hoặc không đạt cả mục? Một quyết định nghiệp vụ người học tự chọn khi đề mơ hồ (đã ghi trong RD) có bị coi là sai nếu khác ý người ra đề không? |
| Q16 | Test có tên chứa mã (4) | Mã ở đây là mã BR (BR01) hay cả mã chức năng hoặc tiêu chí chấp nhận (ví dụ `F-BOOK-01`, `AC-03`)? Test frontend có bắt buộc không, hay chỉ backend? |
| Q17 | Coverage backend ≥ 80% (3) | Coverage theo line, branch hay statement? Được loại trừ những gì (seed, migration, tệp cấu hình, `main`)? Chỉ tính unit test, hay cả integration test (ví dụ test API với DB thật)? |
| Q18 | Giao diện dùng được, hiển thị lỗi (3) | Thông báo lỗi chỉ cần hiện message tiếng Việt, hay phải hiện kèm mã lỗi? Có yêu cầu responsive hoặc chuẩn UI tối thiểu nào không? |

### Câu hỏi chung về cách chấm
| # | Câu hỏi |
|---|---|
| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? |
| Q20 | Điều kiện giới hạn tối đa 50 điểm vì "code có trước RD/BD": các commit scaffold dự án (khởi tạo framework, docker, cấu hình) trước khi có RD/BD có bị tính là "code" không? |
| Q21 | Nhờ AI sửa một lỗi nhỏ, ví dụ lỗi chính tả trong code, có bị coi là "sửa tay" nếu người học tự gõ lại không? Cấu hình (`.json`, `.env`) có nằm trong quy định "không tự viết hay sửa tay code" không? |

Q20 đáng hỏi sớm nhất. Lịch sử commit gần đây của bạn có các commit về docker compose (T121–T126), và nếu người chấm coi scaffold là "code" thì có nguy cơ bị giới hạn ở 50 điểm.

### 🧑 Người dùng · 2026-12-03 08:45:39

```
tạo file qa_requirement trong thư mục specs
```

<details><summary>🔧 Bash</summary>

```json
{
  "command": "ls /Users/anlt/du3-ai/library-management/specs; head -30 /Users/anlt/du3-ai/library-management/specs/product.md 2>/dev/null",
  "description": "List specs folder and peek product spec style"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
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
```

</details>

<details><summary>🔧 Write</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_requirement.md",
  "content": "# Thư viện Sách Mini — Câu hỏi làm rõ yêu cầu\n\n**Status**: Draft | **Created**: 2026-12-03 | **Updated**: 2026-12-03\n**Input**: \"docs/Bài_tập_sử_dụng_AI.md — mục 1 (Yêu cầu nghiệp vụ) và mục 4 (Tiêu chí đánh giá).\"\n\n> Danh sách câu hỏi gửi người ra đề. Phần A làm rõ nghiệp vụ, phần B làm rõ cách chấm điểm.\n> Phần B chỉ giữ các tiêu chí không phụ thuộc bằng chứng phát sinh trong quá trình làm (nhật ký cổng duyệt, lần AI sai, tệp so sánh, demo) vì dự án đang ở giai đoạn init.\n> Khi có trả lời, ghi vào cột **Trả lời** kèm ngày; câu nào ảnh hưởng RD/BD/DD thì cập nhật tài liệu đó qua flow change-request.\n\n## A. Câu hỏi nghiệp vụ\n\n### A1. Quản lý Sách (mục 1.1)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Xoá sách rồi có dùng lại mã không? | |\n| S2 | \"Số còn lại\" được tính (số lượng − số phiếu chưa trả) hay lưu thành cột riêng? | |\n| S3 | Số lượng nhỏ nhất là 0 hay 1? Có giới hạn trên không? | |\n| S4 | Sửa số lượng xuống thấp hơn số cuốn đang cho mượn thì chặn hay cho phép? | |\n| S5 | Thể loại chọn từ danh sách cố định hay nhập tự do? Có cần màn hình quản lý thể loại không? | |\n| S6 | Có cho phép hai sách trùng cả tên lẫn tác giả không? | |\n| S7 | Tìm kiếm có phân biệt hoa thường và dấu tiếng Việt không? Khớp một phần hay toàn bộ? Một ô tìm chung cho tên và tác giả hay hai ô riêng? | |\n| S8 | Trường nào bắt buộc, mỗi trường dài tối đa bao nhiêu ký tự? | |\n| S9 | Sách chỉ còn phiếu **đã trả** thì có xoá được không? Nếu được, lịch sử phiếu xử lý thế nào (xoá cứng hay xoá mềm)? | |\n\n### A2. Quản lý Thành viên (mục 1.2)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| M1 | Mã `M0001` có tự sinh không? Có dùng lại mã sau khi xoá không? | |\n| M2 | Kiểm tra email trùng có phân biệt hoa thường không? Có bỏ khoảng trắng đầu cuối không? Kiểm tra định dạng email đến mức nào? | |\n| M3 | \"Ngày đăng ký\" tự lấy ngày hôm nay hay thủ thư nhập? Có được sửa không? Có được là ngày trong tương lai không? | |\n| M4 | \"Số sách chưa trả\" có tính cả phiếu đang quá hạn không? | |\n| M5 | Thành viên chỉ còn phiếu đã trả thì có xoá được không? Lịch sử phiếu xử lý thế nào? | |\n| M6 | Họ tên có bắt buộc không? Giới hạn độ dài và ký tự cho phép? | |\n\n### A3. Mượn & Trả (mục 1.3)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| L1 | Ngày mượn luôn là hôm nay hay thủ thư được chọn ngày trong quá khứ? | |\n| L2 | Ngày trả luôn là hôm nay hay được chọn? | |\n| L3 | Lọc \"Đang mượn\" có gồm phiếu quá hạn không, hay ba trạng thái tách rời nhau? | |\n| L4 | Phiếu trả trễ, sau khi trả, có cần đánh dấu \"trả trễ\" không hay chỉ hiện \"Đã trả\"? | |\n| L5 | Một thành viên có được mượn hai cuốn của cùng một đầu sách cùng lúc không? | |\n| L6 | Sách có số còn lại bằng 0 thì chặn mượn với mã lỗi nào? (đề không có BR cho trường hợp này) | |\n| L7 | Trả một phiếu đã trả rồi thì báo lỗi gì? | |\n| L8 | Có được sửa, huỷ hoặc xoá phiếu tạo nhầm không? | |\n| L9 | \"Hiển thị nổi bật\" cụ thể là gì (màu, nhãn)? Có cần hiện số ngày quá hạn không? Chỉ ở danh sách phiếu hay cả ở màn hình thành viên? | |\n| L10 | Danh sách phiếu có cần tìm theo thành viên hoặc sách không? Sắp xếp theo tiêu chí nào? | |\n\n### A4. Luật nghiệp vụ (mục 1.4)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| BR-a | **BR-01**: phiếu quá hạn có được tính vào giới hạn 3 cuốn không? | |\n| BR-b | **BR-02**: 14 ngày tính theo ngày lịch hay ngày làm việc? Mượn ngày 1, hạn trả ngày 15: ngày 15 đã quá hạn chưa, hay từ ngày 16? | |\n| BR-c | **BR-03**: \"quá hạn\" là hôm nay > hạn trả hay ≥ hạn trả? \"Hôm nay\" lấy theo múi giờ nào? | |\n| BR-d | Khi một yêu cầu vi phạm cùng lúc BR-01, BR-03 và hết sách, trả mã lỗi nào trước? (thứ tự kiểm tra luật) | |\n| BR-e | **BR-04** chỉ chặn xoá khi còn phiếu chưa trả. Còn khi chỉ có phiếu đã trả thì sao? (liên quan S9, M5) | |\n| BR-f | \"Quá hạn\" là trạng thái lưu trong DB hay suy ra từ ngày mỗi lần truy vấn? | |\n\n### A5. Chung\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| G1 | Mã lỗi theo định dạng nào (ví dụ `BOOK_NOT_FOUND` hay `E001`)? Lỗi validate có cần chỉ rõ từng trường không? | |\n| G2 | Các danh sách có cần phân trang không? Mỗi trang bao nhiêu dòng? | |\n| G3 | Dữ liệu mẫu cần bao nhiêu sách, thành viên, phiếu? Ngoài một phiếu quá hạn, có cần thêm trường hợp nào (thành viên đủ 3 cuốn, sách đã hết)? | |\n| G4 | Giao diện có phải toàn bộ bằng tiếng Việt không? Ngày hiển thị theo định dạng nào (`dd/MM/yyyy`)? | |\n\n## B. Câu hỏi về thang chấm điểm\n\nBám theo 90 điểm còn lại sau khi bỏ hai tiêu chí chỉ chấm được bằng bằng chứng: nhật ký từng cổng duyệt (4.2, 5đ) và \"mỗi lần AI sai dẫn tới sửa thư mục AI, kèm tệp so sánh\" (4.2, 5đ).\n\n### B1. Tư duy & cách hỏi AI (4.1 — 25đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q1 | Chia việc thành bước nhỏ (5) | \"Một mục tiêu rõ ràng\" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu nhiều việc liên quan nhau có bị trừ điểm không? | |\n| Q2 | Trỏ đúng ngữ cảnh (5) | Nhắc tên tệp (ví dụ `@specs/product.md`) là đủ, hay phải trỏ tới từng mục hoặc mã luật cụ thể? Dán một đoạn ngắn từ đề có bị coi là \"dán lại\" không? | |\n| Q3 | Dùng AI dựng quy trình (5) | Dùng skill hoặc template có sẵn của công cụ (ví dụ `/init`) để sinh flow có được tính không, hay phải để AI đề xuất từ đầu? Mức \"phản biện, chọn lọc\" tối thiểu là bao nhiêu? | |\n| Q4 | Phản biện và kiểm chứng (5) | Bảo AI tự chạy test rồi đọc output có được tính là \"chạy test thật\" không, hay người học phải tự chạy trong terminal? | |\n| Q5 | Hỏi lại chỗ mơ hồ (5) | Câu hỏi gửi cho ai, qua kênh nào? Có cần số lượng tối thiểu không? Câu chưa được trả lời thì ghi giả định vào RD có được chấp nhận không? | |\n\n### B2. Kiểm soát AI & cổng duyệt (4.2 — 10đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q6 | Reviewer phiên riêng, không sửa code (5) | \"Phiên riêng\" bắt buộc là cửa sổ hoặc tiến trình CLI khác, hay subagent có context riêng cũng được tính? Reviewer có được ghi tệp báo cáo không, và có bắt buộc chỉ ghi được vào thư mục review không? | |\n| Q7 | ≥ 2 luật được công cụ ép buộc (5) | Cơ chế nào được tính: permission `deny`, hook, giới hạn tools của agent, pre-commit git hook, CI? Hai luật dùng chung một cơ chế (hai dòng `deny`) có tính là 2 không? Pre-commit hook chạy lint/test có được tính là \"công cụ AI ép buộc\" không? | |\n\n### B3. Quy trình RD → BD → DD & thư mục AI (4.3 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q8 | Đủ tài liệu, đúng thứ tự, tệp sau dựa trên tệp trước (8) | \"Dựa trên tệp trước\" đánh giá thế nào: phải dẫn chiếu mã (BR-xx, AC-xx) giữa các tệp hay chỉ cần nội dung khớp? Thư mục có bắt buộc theo ví dụ `ai/01_RD…` không, hay đặt ở chỗ khác (ví dụ `specs/`) có README trỏ tới là được? RD/BD có được tách nhiều tệp không? | |\n| Q9 | 5 vai rõ ràng (4) | 5 vai bắt buộc đúng tên BA, Architect, Dev, Reviewer, QA, hay được đổi tên hoặc gộp? Mỗi vai có bắt buộc là subagent thật của công cụ không, hay tệp mô tả là đủ? | |\n| Q10 | Luật kiểm chứng được (4) | Cần bao nhiêu luật cứng thì đạt? Mỗi luật có bắt buộc đủ ngưỡng, tên, đường dẫn không? Luật dạng \"code phải khớp BD\" có được coi là kiểm chứng được không? | |\n| Q11 | Tệp tự nạp ngắn, README đủ dùng (4) | \"Ngắn\" là tối đa bao nhiêu dòng? Được dùng `CLAUDE.md` trỏ sang `AGENTS.md` rồi mới trỏ về thư mục AI (hai tầng) không? README chấm theo tiêu chí gì: người khác clone về chạy được flow mà không cần hỏi thêm? | |\n\n### B4. Đóng gói & vòng phản hồi ngược (4.4 — 15đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q12 | Workflow thêm entity dùng cho cả 3 entity (5) | Nếu Phiếu mượn cần bước riêng (kiểm tra BR liên entity), thêm tham số hoặc nhánh vào workflow có còn tính là \"không phải giải thích lại\" không? | |\n| Q13 | Yêu cầu thay đổi đi qua flow (6) | Chỉ cần commit tài liệu đứng trước commit code, hay mỗi bước sửa RD, BD, DD phải là commit riêng? Thay đổi chỉ ảnh hưởng DD thì có được bỏ qua RD/BD không? | |\n| Q14 | Skill/command gọi lại được (4) | Workflow dạng tệp markdown mà người học bảo AI \"đọc và làm theo\" có được tính không, hay bắt buộc là skill hoặc slash command gọi trực tiếp? | |\n\n### B5. Sản phẩm & Unit Test (4.5 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q15 | Đủ chức năng, đúng 4 BR và yêu cầu thay đổi (10) | Chấm theo từng chức năng hay đạt/không đạt cả mục? Quyết định người học tự chọn khi đề mơ hồ (đã ghi trong RD) có bị coi là sai nếu khác ý người ra đề không? | |\n| Q16 | Test có tên chứa mã (4) | Mã là mã BR (BR01) hay cả mã chức năng/tiêu chí chấp nhận (`F-BOOK-01`, `AC-03`)? Test frontend có bắt buộc không, hay chỉ backend? | |\n| Q17 | Coverage backend ≥ 80% (3) | Coverage theo line, branch hay statement? Được loại trừ gì (seed, migration, cấu hình, `main`)? Chỉ tính unit test hay cả integration test (API với DB thật)? | |\n| Q18 | Giao diện dùng được, hiển thị lỗi (3) | Thông báo lỗi chỉ cần message tiếng Việt hay phải kèm mã lỗi? Có yêu cầu responsive hoặc chuẩn UI tối thiểu không? | |\n\n### B6. Chung về cách chấm\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? | |\n| Q20 | Điều kiện giới hạn 50 điểm vì \"code có trước RD/BD\": commit scaffold (khởi tạo framework, docker, cấu hình) trước khi có RD/BD có bị tính là \"code\" không? | |\n| Q21 | Người học tự gõ lại một sửa nhỏ (ví dụ lỗi chính tả) có bị coi là \"sửa tay\" không? Cấu hình (`.json`, `.env`) có nằm trong quy định \"không tự viết hay sửa tay code\" không? | |\n"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
File created successfully at: /Users/anlt/du3-ai/library-management/specs/qa_requirement.md (file state is current in your context — no need to Read it back)
```

</details>

### 🤖 Claude · 2026-12-03 08:46:31

Đã tạo [specs/qa_requirement.md](specs/qa_requirement.md), trình bày theo kiểu của [product.md](specs/product.md):

- **Phần A, câu hỏi nghiệp vụ:** gồm Sách (S1–S9), Thành viên (M1–M6), Mượn & Trả (L1–L10), Luật nghiệp vụ (BR-a đến BR-f) và phần Chung (G1–G4).
- **Phần B, câu hỏi về thang chấm điểm:** từ Q1 đến Q21, bám theo 90 điểm còn lại. Hai tiêu chí chỉ chấm được bằng bằng chứng đã bị bỏ.
- Mỗi bảng có thêm cột **Trả lời** để ghi câu trả lời của người ra đề kèm ngày.

Tôi chưa commit file này. Một việc nên làm tiếp: [product.md](specs/product.md) đã có mục §9 cho các câu hỏi còn mơ hồ. Bạn có thể cho §9 trỏ sang file mới để tránh hai nơi cùng giữ danh sách câu hỏi.

### 🧑 Người dùng · 2026-12-03 08:51:14

```
<ide_opened_file>The user opened the file /Users/anlt/du3-ai/library-management/specs/qa_requirement.md in the IDE. This may or may not be related to the current task.</ide_opened_file>
```

### 🧑 Người dùng · 2026-12-03 08:51:14

```
hãy soạn thêm câu trả lời là các options cho người ra đề
```

<details><summary>🔧 Write</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_requirement.md",
  "content": "# Thư viện Sách Mini — Câu hỏi làm rõ yêu cầu\n\n**Status**: Draft | **Created**: 2026-12-03 | **Updated**: 2026-12-03\n**Input**: \"docs/Bài_tập_sử_dụng_AI.md — mục 1 (Yêu cầu nghiệp vụ) và mục 4 (Tiêu chí đánh giá).\"\n\n> Danh sách câu hỏi gửi người ra đề. Phần A làm rõ nghiệp vụ, phần B làm rõ cách chấm điểm.\n> Phần B chỉ giữ các tiêu chí không phụ thuộc bằng chứng phát sinh trong quá trình làm (nhật ký cổng duyệt, lần AI sai, tệp so sánh, demo) vì dự án đang ở giai đoạn init.\n\n**Cách trả lời** (dành cho người ra đề): mỗi câu có sẵn các lựa chọn. Vui lòng đánh dấu `[x]` vào lựa chọn phù hợp, hoặc ghi vào dòng \"Khác\". Câu có nhiều ý (ký hiệu ①, ②…) thì chọn cho từng ý.\n\n> Sau khi có trả lời: ghi ngày trả lời vào cột **Ngày**; câu nào ảnh hưởng RD/BD/DD thì cập nhật tài liệu đó qua flow change-request.\n\n## A. Câu hỏi nghiệp vụ\n\n### A1. Quản lý Sách (mục 1.1)\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| S1 | ① Mã sách `B0001` do ai tạo? ② Xoá sách rồi có dùng lại mã không? | ① [ ] a. Hệ thống tự sinh tuần tự<br>[ ] b. Thủ thư nhập, hệ thống kiểm tra định dạng `B` + 4 số<br>② [ ] a. Không dùng lại, luôn tăng tiếp<br>[ ] b. Dùng lại mã trống nhỏ nhất<br>[ ] Khác: ___ | |\n| S2 | \"Số còn lại\" được tính hay lưu riêng? | [ ] a. Tính = số lượng − số phiếu chưa trả<br>[ ] b. Lưu cột riêng, cập nhật khi mượn/trả<br>[ ] c. Tuỳ người học, miễn hiển thị đúng<br>[ ] Khác: ___ | |\n| S3 | ① Số lượng nhỏ nhất? ② Có giới hạn trên không? | ① [ ] a. 0 (cho phép đầu sách tạm hết)<br>[ ] b. 1<br>② [ ] a. Không giới hạn<br>[ ] b. Có, tối đa: ___ | |\n| S4 | Sửa số lượng xuống thấp hơn số cuốn đang cho mượn thì sao? | [ ] a. Chặn, báo lỗi có mã<br>[ ] b. Cho phép, số còn lại = 0<br>[ ] c. Cho phép, số còn lại hiển thị số âm<br>[ ] Khác: ___ | |\n| S5 | Thể loại nhập thế nào? | [ ] a. Chọn từ danh sách cố định (seed sẵn), không cần màn hình quản lý<br>[ ] b. Danh sách cố định và có màn hình quản lý thể loại<br>[ ] c. Nhập tự do, bộ lọc lấy từ các giá trị đã có<br>[ ] Khác: ___ | |\n| S6 | Có cho phép hai sách trùng cả tên lẫn tác giả? | [ ] a. Cho phép (hai đầu sách khác mã)<br>[ ] b. Không cho phép, báo lỗi trùng<br>[ ] c. Cho phép nhưng hiện cảnh báo<br>[ ] Khác: ___ | |\n| S7 | ① Hoa thường và dấu? ② Kiểu khớp? ③ Ô tìm? | ① [ ] a. Không phân biệt hoa thường, phân biệt dấu<br>[ ] b. Không phân biệt cả hoa thường lẫn dấu (\"de men\" tìm ra \"Dế Mèn\")<br>[ ] c. Phân biệt cả hai<br>② [ ] a. Khớp một phần (chứa chuỗi)<br>[ ] b. Khớp từ đầu<br>[ ] c. Khớp toàn bộ<br>③ [ ] a. Một ô tìm chung tên + tác giả<br>[ ] b. Hai ô riêng | |\n| S8 | Trường bắt buộc và độ dài tối đa? | [ ] a. Tất cả bắt buộc; tên, tác giả ≤ 200 ký tự; thể loại ≤ 50<br>[ ] b. Tuỳ người học tự đặt và ghi trong RD<br>[ ] Khác: ___ | |\n| S9 | Sách chỉ còn phiếu **đã trả** thì xoá được không? | [ ] a. Được, xoá luôn phiếu đã trả liên quan (xoá cứng)<br>[ ] b. Được, xoá mềm sách, giữ lịch sử phiếu<br>[ ] c. Không được xoá khi đã từng có phiếu<br>[ ] d. Tuỳ người học, miễn đúng BR-04<br>[ ] Khác: ___ | |\n\n### A2. Quản lý Thành viên (mục 1.2)\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| M1 | ① Mã `M0001` do ai tạo? ② Dùng lại mã sau khi xoá? | ① [ ] a. Hệ thống tự sinh tuần tự<br>[ ] b. Thủ thư nhập<br>② [ ] a. Không dùng lại<br>[ ] b. Dùng lại mã trống nhỏ nhất | |\n| M2 | ① Email trùng có phân biệt hoa thường? ② Bỏ khoảng trắng đầu cuối? ③ Kiểm tra định dạng? | ① [ ] a. Không phân biệt (`A@x.com` = `a@x.com`)<br>[ ] b. Phân biệt<br>② [ ] a. Có<br>[ ] b. Không<br>③ [ ] a. Định dạng cơ bản `x@y.z`<br>[ ] b. Theo chuẩn RFC 5322<br>[ ] c. Không kiểm tra | |\n| M3 | ① Ngày đăng ký lấy từ đâu? ② Có được sửa? ③ Được là ngày tương lai? | ① [ ] a. Tự lấy ngày hôm nay<br>[ ] b. Thủ thư nhập, mặc định hôm nay<br>② [ ] a. Không được sửa<br>[ ] b. Được sửa<br>③ [ ] a. Không<br>[ ] b. Có | |\n| M4 | \"Số sách chưa trả\" có tính phiếu quá hạn không? | [ ] a. Có (mọi phiếu chưa trả)<br>[ ] b. Không, chỉ tính phiếu còn hạn<br>[ ] c. Có, và hiển thị thêm số phiếu quá hạn riêng | |\n| M5 | Thành viên chỉ còn phiếu đã trả thì xoá được không? | [ ] a. Được, xoá cứng cả phiếu đã trả<br>[ ] b. Được, xoá mềm thành viên, giữ lịch sử<br>[ ] c. Không được xoá khi đã từng có phiếu<br>[ ] d. Tuỳ người học, miễn đúng BR-04 | |\n| M6 | Họ tên: bắt buộc, độ dài, ký tự? | [ ] a. Bắt buộc, ≤ 100 ký tự, cho phép chữ có dấu và khoảng trắng<br>[ ] b. Bắt buộc, không giới hạn ký tự đặc biệt<br>[ ] c. Tuỳ người học tự đặt và ghi trong RD<br>[ ] Khác: ___ | |\n\n### A3. Mượn & Trả (mục 1.3)\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| L1 | Ngày mượn lấy từ đâu? | [ ] a. Luôn là hôm nay<br>[ ] b. Mặc định hôm nay, được chọn ngày quá khứ<br>[ ] c. Được chọn tự do (kể cả tương lai) | |\n| L2 | Ngày trả lấy từ đâu? | [ ] a. Luôn là hôm nay<br>[ ] b. Mặc định hôm nay, được chọn ngày từ ngày mượn đến hôm nay | |\n| L3 | Quan hệ giữa ba trạng thái lọc? | [ ] a. Tách rời: \"Đang mượn\" chỉ gồm phiếu còn hạn<br>[ ] b. \"Đang mượn\" gồm cả quá hạn; \"Quá hạn\" là tập con<br>[ ] c. Có thêm lựa chọn \"Tất cả\" | |\n| L4 | Phiếu trả trễ sau khi trả hiển thị thế nào? | [ ] a. Chỉ \"Đã trả\"<br>[ ] b. \"Đã trả\" kèm nhãn \"trả trễ\"<br>[ ] c. \"Đã trả\" kèm số ngày trễ | |\n| L5 | Mượn hai cuốn cùng đầu sách cùng lúc? | [ ] a. Cho phép (vẫn tính vào BR-01)<br>[ ] b. Không cho phép, báo lỗi có mã | |\n| L6 | Sách hết (số còn lại = 0) thì chặn mượn thế nào? | [ ] a. Chặn ở backend, mã lỗi riêng (ví dụ `BOOK_OUT_OF_STOCK`)<br>[ ] b. Ẩn sách khỏi danh sách chọn ở UI và chặn ở backend<br>[ ] c. Tuỳ người học | |\n| L7 | Trả phiếu đã trả rồi? | [ ] a. Báo lỗi có mã (ví dụ `LOAN_ALREADY_RETURNED`)<br>[ ] b. Không có thao tác trả cho phiếu đã trả, không cần mã lỗi<br>[ ] c. Cả hai | |\n| L8 | Sửa, huỷ, xoá phiếu tạo nhầm? | [ ] a. Không hỗ trợ (ngoài phạm vi)<br>[ ] b. Cho xoá phiếu chưa trả<br>[ ] c. Cho sửa phiếu chưa trả | |\n| L9 | ① \"Nổi bật\" là gì? ② Hiện số ngày quá hạn? ③ Phạm vi hiển thị? | ① [ ] a. Tô màu dòng (đỏ/cam)<br>[ ] b. Nhãn/badge \"Quá hạn\"<br>[ ] c. Tuỳ người học, miễn dễ nhận ra<br>② [ ] a. Có<br>[ ] b. Không<br>③ [ ] a. Chỉ danh sách phiếu<br>[ ] b. Cả màn hình thành viên | |\n| L10 | ① Tìm kiếm phiếu? ② Sắp xếp? | ① [ ] a. Không cần, chỉ lọc trạng thái<br>[ ] b. Tìm theo tên/mã thành viên hoặc sách<br>② [ ] a. Ngày mượn mới nhất trước<br>[ ] b. Hạn trả gần nhất trước<br>[ ] c. Quá hạn lên đầu<br>[ ] d. Tuỳ người học | |\n\n### A4. Luật nghiệp vụ (mục 1.4)\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| BR-a | **BR-01**: phiếu quá hạn có tính vào giới hạn 3 cuốn? | [ ] a. Có, tính mọi phiếu chưa trả<br>[ ] b. Không | |\n| BR-b | **BR-02**: ① Cách tính 14 ngày? ② Mượn ngày 1 thì hạn trả là ngày nào? | ① [ ] a. Ngày lịch<br>[ ] b. Ngày làm việc<br>② [ ] a. Ngày 15 (= ngày mượn + 14)<br>[ ] b. Ngày 14 (tính cả ngày mượn) | |\n| BR-c | **BR-03**: ① Khi nào là quá hạn? ② Múi giờ của \"hôm nay\"? | ① [ ] a. Hôm nay > hạn trả (ngày hạn trả vẫn còn hạn)<br>[ ] b. Hôm nay ≥ hạn trả<br>② [ ] a. Asia/Ho_Chi_Minh (UTC+7)<br>[ ] b. Theo giờ máy chủ<br>[ ] c. UTC | |\n| BR-d | Vi phạm cùng lúc BR-01, BR-03 và hết sách thì trả lỗi nào trước? | [ ] a. BR-03 → BR-01 → hết sách<br>[ ] b. Hết sách → BR-01 → BR-03<br>[ ] c. Trả tất cả lỗi cùng lúc<br>[ ] d. Tuỳ người học, miễn ghi rõ thứ tự trong DD | |\n| BR-e | **BR-04** khi chỉ còn phiếu đã trả? | [ ] a. Cho xoá (theo S9/M5)<br>[ ] b. Không cho xoá<br>[ ] c. Tuỳ người học | |\n| BR-f | \"Quá hạn\" lưu hay suy ra? | [ ] a. Suy ra từ ngày khi truy vấn<br>[ ] b. Lưu trạng thái, cập nhật bằng job định kỳ<br>[ ] c. Tuỳ người học, miễn đúng khi đổi \"hôm nay\" | |\n\n### A5. Chung\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| G1 | ① Định dạng mã lỗi? ② Lỗi validate theo từng trường? | ① [ ] a. Dạng chữ (`BOOK_NOT_FOUND`)<br>[ ] b. Dạng số (`E001`)<br>[ ] c. Theo BR (`BR01_...`)<br>[ ] d. Tuỳ người học, miễn có bảng mã lỗi trong BD<br>② [ ] a. Có, chỉ rõ trường lỗi<br>[ ] b. Không, một thông báo chung | |\n| G2 | Phân trang danh sách? | [ ] a. Không cần<br>[ ] b. Có, ___ dòng/trang<br>[ ] c. Tuỳ người học | |\n| G3 | ① Số lượng dữ liệu mẫu? ② Trường hợp cần có? | ① [ ] a. ~10 sách, ~5 thành viên, ~8 phiếu<br>[ ] b. Tuỳ người học<br>② (chọn nhiều) [ ] Thành viên đã đủ 3 cuốn<br>[ ] Sách đã hết<br>[ ] Phiếu đã trả<br>[ ] Thành viên không có phiếu (xoá được) | |\n| G4 | ① Ngôn ngữ giao diện? ② Định dạng ngày? | ① [ ] a. Toàn bộ tiếng Việt<br>[ ] b. Tiếng Việt cho thông báo, nhãn tuỳ ý<br>② [ ] a. `dd/MM/yyyy`<br>[ ] b. `yyyy-MM-dd`<br>[ ] c. Tuỳ người học | |\n\n## B. Câu hỏi về thang chấm điểm\n\nBám theo 90 điểm còn lại sau khi bỏ hai tiêu chí chỉ chấm được bằng bằng chứng: nhật ký từng cổng duyệt (4.2, 5đ) và \"mỗi lần AI sai dẫn tới sửa thư mục AI, kèm tệp so sánh\" (4.2, 5đ).\n\n### B1. Tư duy & cách hỏi AI (4.1 — 25đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|---|\n| Q1 | Chia việc thành bước nhỏ (5) | ① \"Một mục tiêu rõ ràng\" nhỏ đến mức nào? ② Một prompt nhiều việc liên quan có bị trừ? | ① [ ] a. Mỗi prompt một tệp<br>[ ] b. Mỗi prompt một mục trong tệp<br>[ ] c. Mỗi prompt một bước của flow<br>[ ] d. Không có ngưỡng cứng, chấm theo cảm nhận tổng thể<br>② [ ] a. Có<br>[ ] b. Không, nếu cùng một mục tiêu | |\n| Q2 | Trỏ đúng ngữ cảnh (5) | ① Mức trỏ tệp? ② Dán đoạn ngắn từ đề có bị coi là \"dán lại\"? | ① [ ] a. Nhắc tên tệp là đủ<br>[ ] b. Phải trỏ tới mục hoặc mã luật cụ thể<br>② [ ] a. Có<br>[ ] b. Không, nếu ngắn và có lý do | |\n| Q3 | Dùng AI dựng quy trình (5) | ① Skill/template có sẵn (`/init`) có được tính? ② Mức phản biện tối thiểu? | ① [ ] a. Được tính<br>[ ] b. Được dùng nhưng phải có phản biện, chỉnh sửa<br>[ ] c. Không được tính<br>② [ ] a. Ít nhất một lần bác bỏ/chỉnh mỗi tệp flow<br>[ ] b. Không có ngưỡng cứng | |\n| Q4 | Phản biện và kiểm chứng (5) | AI tự chạy test rồi đọc output có tính là \"chạy test thật\"? | [ ] a. Có, nếu output thật hiện trong chat log<br>[ ] b. Không, người học phải tự chạy trong terminal<br>[ ] c. Cả hai đều được | |\n| Q5 | Hỏi lại chỗ mơ hồ (5) | ① Kênh gửi câu hỏi? ② Số lượng tối thiểu? ③ Ghi giả định vào RD khi chưa có trả lời? | ① [ ] a. Gửi trực tiếp người ra đề (chat/email)<br>[ ] b. Chỉ cần ghi trong RD<br>② [ ] a. Không có<br>[ ] b. Tối thiểu: ___<br>③ [ ] a. Được chấp nhận<br>[ ] b. Phải chờ trả lời mới đi tiếp | |\n\n### B2. Kiểm soát AI & cổng duyệt (4.2 — 10đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|---|\n| Q6 | Reviewer phiên riêng, không sửa code (5) | ① \"Phiên riêng\" là gì? ② Reviewer ghi được tệp nào? | ① [ ] a. Bắt buộc cửa sổ/tiến trình CLI khác<br>[ ] b. Subagent có context riêng cũng được<br>[ ] c. Cả hai đều được<br>② [ ] a. Chỉ được ghi vào thư mục review (ép bằng công cụ)<br>[ ] b. Chỉ đọc, báo cáo do người học lưu<br>[ ] c. Tuỳ người học, miễn không sửa code | |\n| Q7 | ≥ 2 luật được công cụ ép buộc (5) | ① Cơ chế nào được tính? ② Hai luật cùng cơ chế có tính là 2? ③ Pre-commit hook có tính? | ① (chọn nhiều) [ ] Permission `deny`/`allow`<br>[ ] Hook của công cụ AI<br>[ ] Giới hạn tools của agent<br>[ ] Git pre-commit hook<br>[ ] CI<br>② [ ] a. Có<br>[ ] b. Không, phải hai cơ chế khác nhau<br>③ [ ] a. Có<br>[ ] b. Không, phải là cơ chế của công cụ AI | |\n\n### B3. Quy trình RD → BD → DD & thư mục AI (4.3 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|---|\n| Q8 | Đủ tài liệu, đúng thứ tự, tệp sau dựa trên tệp trước (8) | ① \"Dựa trên tệp trước\" đánh giá thế nào? ② Cấu trúc thư mục? ③ RD/BD tách nhiều tệp? | ① [ ] a. Phải dẫn chiếu mã (BR-xx, AC-xx) giữa các tệp<br>[ ] b. Chỉ cần nội dung khớp<br>② [ ] a. Bắt buộc theo ví dụ `ai/01_RD…`<br>[ ] b. Tự tổ chức (ví dụ `specs/`), có README trỏ tới<br>③ [ ] a. Được<br>[ ] b. Không, mỗi loại một tệp | |\n| Q9 | 5 vai rõ ràng (4) | ① Tên vai? ② Hình thức vai? | ① [ ] a. Đúng tên BA, Architect, Dev, Reviewer, QA<br>[ ] b. Được đổi tên, miễn đủ 5 trách nhiệm<br>[ ] c. Được gộp vai<br>② [ ] a. Bắt buộc là subagent thật của công cụ<br>[ ] b. Tệp mô tả là đủ | |\n| Q10 | Luật kiểm chứng được (4) | ① Số luật cứng tối thiểu? ② Mỗi luật cần đủ yếu tố nào? ③ \"Code phải khớp BD\" có tính? | ① [ ] a. Không có ngưỡng<br>[ ] b. Tối thiểu: ___<br>② [ ] a. Đủ ngưỡng, tên, đường dẫn<br>[ ] b. Ít nhất một trong ba<br>③ [ ] a. Có<br>[ ] b. Không, quá chung chung | |\n| Q11 | Tệp tự nạp ngắn, README đủ dùng (4) | ① \"Ngắn\" là bao nhiêu dòng? ② Trỏ hai tầng (`CLAUDE.md` → `AGENTS.md` → thư mục AI)? ③ Tiêu chí README? | ① [ ] a. ≤ 20 dòng<br>[ ] b. ≤ 50 dòng<br>[ ] c. Không có ngưỡng, miễn chỉ trỏ đi<br>② [ ] a. Được<br>[ ] b. Không, phải trỏ trực tiếp<br>③ [ ] a. Người khác clone về chạy được flow không cần hỏi thêm<br>[ ] b. Có đủ mục: flow, cách dùng, điểm kiểm soát | |\n\n### B4. Đóng gói & vòng phản hồi ngược (4.4 — 15đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|---|\n| Q12 | Workflow thêm entity dùng cho cả 3 entity (5) | Thêm tham số/nhánh riêng cho Phiếu mượn có còn tính là \"không phải giải thích lại\"? | [ ] a. Có, miễn workflow là một và gọi lại được<br>[ ] b. Không, phải dùng nguyên văn cho cả 3 | |\n| Q13 | Yêu cầu thay đổi đi qua flow (6) | ① Cách chia commit? ② Thay đổi chỉ ảnh hưởng DD có bỏ qua RD/BD? | ① [ ] a. Một commit tài liệu trước commit code là đủ<br>[ ] b. Mỗi tài liệu RD, BD, DD một commit riêng<br>② [ ] a. Được, nếu ghi lý do trong nhật ký<br>[ ] b. Không, phải rà cả RD/BD | |\n| Q14 | Skill/command gọi lại được (4) | Workflow dạng markdown \"bảo AI đọc và làm theo\" có tính? | [ ] a. Có<br>[ ] b. Không, phải là skill hoặc slash command gọi trực tiếp | |\n\n### B5. Sản phẩm & Unit Test (4.5 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|---|\n| Q15 | Đủ chức năng, đúng 4 BR và yêu cầu thay đổi (10) | ① Cách chấm? ② Quyết định tự chọn khi đề mơ hồ (đã ghi RD) khác ý người ra đề? | ① [ ] a. Theo từng chức năng/BR, có điểm từng phần<br>[ ] b. Đạt/không đạt cả mục<br>② [ ] a. Không trừ điểm nếu đã ghi rõ trong RD<br>[ ] b. Trừ điểm | |\n| Q16 | Test có tên chứa mã (4) | ① Mã nào? ② Test frontend bắt buộc? | ① [ ] a. Chỉ mã BR<br>[ ] b. Mã BR và mã chức năng/tiêu chí chấp nhận<br>② [ ] a. Có<br>[ ] b. Không, chỉ backend | |\n| Q17 | Coverage backend ≥ 80% (3) | ① Loại coverage? ② Được loại trừ gì? ③ Loại test được tính? | ① [ ] a. Line<br>[ ] b. Branch<br>[ ] c. Statement<br>② [ ] a. Seed, migration, cấu hình, entry point<br>[ ] b. Không được loại trừ<br>③ [ ] a. Chỉ unit test<br>[ ] b. Cả integration test | |\n| Q18 | Giao diện dùng được, hiển thị lỗi (3) | ① Nội dung thông báo lỗi? ② Yêu cầu UI? | ① [ ] a. Chỉ message tiếng Việt<br>[ ] b. Message kèm mã lỗi<br>② [ ] a. Không yêu cầu responsive<br>[ ] b. Có yêu cầu responsive | |\n\n### B6. Chung về cách chấm\n\n| # | Câu hỏi | Lựa chọn trả lời | Ngày |\n|---|---|---|---|\n| Q19 | Người học có được biết prompt/rubric chi tiết mà AI chấm sử dụng? | [ ] a. Có, sẽ công bố<br>[ ] b. Không, chỉ dựa trên mục 4 của đề | |\n| Q20 | Commit scaffold (khởi tạo framework, docker, cấu hình) trước RD/BD có bị tính là \"code có trước RD/BD\"? | [ ] a. Không, scaffold không tính là code<br>[ ] b. Có, mọi commit có mã nguồn đều tính<br>[ ] c. Không, nếu scaffold không chứa logic nghiệp vụ | |\n| Q21 | ① Tự gõ lại sửa nhỏ có bị coi là \"sửa tay\"? ② Cấu hình (`.json`, `.env`) có nằm trong quy định? | ① [ ] a. Có, mọi chỉnh sửa tay đều phải ghi nhật ký<br>[ ] b. Không, nếu chỉ là lỗi chính tả trong comment/tài liệu<br>② [ ] a. Có<br>[ ] b. Không | |\n"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
The file /Users/anlt/du3-ai/library-management/specs/qa_requirement.md has been updated successfully. (file state is current in your context — no need to Read it back)
```

</details>

### 🤖 Claude · 2026-12-03 08:52:44

Tôi đã cập nhật [specs/qa_requirement.md](specs/qa_requirement.md):

- **Cột "Trả lời" đổi thành "Lựa chọn trả lời".** Mỗi câu có 2–4 lựa chọn dạng `[ ] a. / b. / c.`, nhiều câu có thêm dòng "Khác: ___". Câu nhiều ý được tách thành ①, ②, ③ để người ra đề chọn riêng cho từng ý.
- **Thêm cột "Ngày"** để ghi ngày nhận được trả lời.
- **Thêm đoạn "Cách trả lời"** ở đầu file, hướng dẫn người ra đề đánh dấu `[x]`.
- **Một số câu cho chọn nhiều đáp án:** G3 (trường hợp cần có trong dữ liệu mẫu) và Q7 (cơ chế ép buộc nào được tính).
- **Nhiều câu có lựa chọn "Tuỳ người học, miễn ghi trong RD/DD".** Nếu người ra đề chọn đáp án này, bạn được tự quyết và chỉ cần ghi rõ quyết định vào tài liệu.

Tôi để các lựa chọn trung lập và không đánh dấu lựa chọn đề xuất nào, để không dẫn dắt người ra đề. Nếu bạn muốn, tôi có thể thêm ký hiệu cho lựa chọn mà dự án đang theo, lấy từ [product.md](specs/product.md).

### 🧑 Người dùng · 2026-12-03 08:59:07

```
loại bỏ options giúp tôi đi
```

<details><summary>🔧 Write</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_requirement.md",
  "content": "# Thư viện Sách Mini — Câu hỏi làm rõ yêu cầu\n\n**Status**: Draft | **Created**: 2026-12-03 | **Updated**: 2026-12-03\n**Input**: \"docs/Bài_tập_sử_dụng_AI.md — mục 1 (Yêu cầu nghiệp vụ) và mục 4 (Tiêu chí đánh giá).\"\n\n> Danh sách câu hỏi gửi người ra đề. Phần A làm rõ nghiệp vụ, phần B làm rõ cách chấm điểm.\n> Phần B chỉ giữ các tiêu chí không phụ thuộc bằng chứng phát sinh trong quá trình làm (nhật ký cổng duyệt, lần AI sai, tệp so sánh, demo) vì dự án đang ở giai đoạn init.\n> Khi có trả lời, ghi vào cột **Trả lời** kèm ngày; câu nào ảnh hưởng RD/BD/DD thì cập nhật tài liệu đó qua flow change-request.\n\n## A. Câu hỏi nghiệp vụ\n\n### A1. Quản lý Sách (mục 1.1)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Xoá sách rồi có dùng lại mã không? | |\n| S2 | \"Số còn lại\" được tính (số lượng − số phiếu chưa trả) hay lưu thành cột riêng? | |\n| S3 | Số lượng nhỏ nhất là 0 hay 1? Có giới hạn trên không? | |\n| S4 | Sửa số lượng xuống thấp hơn số cuốn đang cho mượn thì chặn hay cho phép? | |\n| S5 | Thể loại chọn từ danh sách cố định hay nhập tự do? Có cần màn hình quản lý thể loại không? | |\n| S6 | Có cho phép hai sách trùng cả tên lẫn tác giả không? | |\n| S7 | Tìm kiếm có phân biệt hoa thường và dấu tiếng Việt không? Khớp một phần hay toàn bộ? Một ô tìm chung cho tên và tác giả hay hai ô riêng? | |\n| S8 | Trường nào bắt buộc, mỗi trường dài tối đa bao nhiêu ký tự? | |\n| S9 | Sách chỉ còn phiếu **đã trả** thì có xoá được không? Nếu được, lịch sử phiếu xử lý thế nào (xoá cứng hay xoá mềm)? | |\n\n### A2. Quản lý Thành viên (mục 1.2)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| M1 | Mã `M0001` có tự sinh không? Có dùng lại mã sau khi xoá không? | |\n| M2 | Kiểm tra email trùng có phân biệt hoa thường không? Có bỏ khoảng trắng đầu cuối không? Kiểm tra định dạng email đến mức nào? | |\n| M3 | \"Ngày đăng ký\" tự lấy ngày hôm nay hay thủ thư nhập? Có được sửa không? Có được là ngày trong tương lai không? | |\n| M4 | \"Số sách chưa trả\" có tính cả phiếu đang quá hạn không? | |\n| M5 | Thành viên chỉ còn phiếu đã trả thì có xoá được không? Lịch sử phiếu xử lý thế nào? | |\n| M6 | Họ tên có bắt buộc không? Giới hạn độ dài và ký tự cho phép? | |\n\n### A3. Mượn & Trả (mục 1.3)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| L1 | Ngày mượn luôn là hôm nay hay thủ thư được chọn ngày trong quá khứ? | |\n| L2 | Ngày trả luôn là hôm nay hay được chọn? | |\n| L3 | Lọc \"Đang mượn\" có gồm phiếu quá hạn không, hay ba trạng thái tách rời nhau? | |\n| L4 | Phiếu trả trễ, sau khi trả, có cần đánh dấu \"trả trễ\" không hay chỉ hiện \"Đã trả\"? | |\n| L5 | Một thành viên có được mượn hai cuốn của cùng một đầu sách cùng lúc không? | |\n| L6 | Sách có số còn lại bằng 0 thì chặn mượn với mã lỗi nào? (đề không có BR cho trường hợp này) | |\n| L7 | Trả một phiếu đã trả rồi thì báo lỗi gì? | |\n| L8 | Có được sửa, huỷ hoặc xoá phiếu tạo nhầm không? | |\n| L9 | \"Hiển thị nổi bật\" cụ thể là gì (màu, nhãn)? Có cần hiện số ngày quá hạn không? Chỉ ở danh sách phiếu hay cả ở màn hình thành viên? | |\n| L10 | Danh sách phiếu có cần tìm theo thành viên hoặc sách không? Sắp xếp theo tiêu chí nào? | |\n\n### A4. Luật nghiệp vụ (mục 1.4)\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| BR-a | **BR-01**: phiếu quá hạn có được tính vào giới hạn 3 cuốn không? | |\n| BR-b | **BR-02**: 14 ngày tính theo ngày lịch hay ngày làm việc? Mượn ngày 1, hạn trả ngày 15: ngày 15 đã quá hạn chưa, hay từ ngày 16? | |\n| BR-c | **BR-03**: \"quá hạn\" là hôm nay > hạn trả hay ≥ hạn trả? \"Hôm nay\" lấy theo múi giờ nào? | |\n| BR-d | Khi một yêu cầu vi phạm cùng lúc BR-01, BR-03 và hết sách, trả mã lỗi nào trước? (thứ tự kiểm tra luật) | |\n| BR-e | **BR-04** chỉ chặn xoá khi còn phiếu chưa trả. Còn khi chỉ có phiếu đã trả thì sao? (liên quan S9, M5) | |\n| BR-f | \"Quá hạn\" là trạng thái lưu trong DB hay suy ra từ ngày mỗi lần truy vấn? | |\n\n### A5. Chung\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| G1 | Mã lỗi theo định dạng nào (ví dụ `BOOK_NOT_FOUND` hay `E001`)? Lỗi validate có cần chỉ rõ từng trường không? | |\n| G2 | Các danh sách có cần phân trang không? Mỗi trang bao nhiêu dòng? | |\n| G3 | Dữ liệu mẫu cần bao nhiêu sách, thành viên, phiếu? Ngoài một phiếu quá hạn, có cần thêm trường hợp nào (thành viên đủ 3 cuốn, sách đã hết)? | |\n| G4 | Giao diện có phải toàn bộ bằng tiếng Việt không? Ngày hiển thị theo định dạng nào (`dd/MM/yyyy`)? | |\n\n## B. Câu hỏi về thang chấm điểm\n\nBám theo 90 điểm còn lại sau khi bỏ hai tiêu chí chỉ chấm được bằng bằng chứng: nhật ký từng cổng duyệt (4.2, 5đ) và \"mỗi lần AI sai dẫn tới sửa thư mục AI, kèm tệp so sánh\" (4.2, 5đ).\n\n### B1. Tư duy & cách hỏi AI (4.1 — 25đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q1 | Chia việc thành bước nhỏ (5) | \"Một mục tiêu rõ ràng\" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu nhiều việc liên quan nhau có bị trừ điểm không? | |\n| Q2 | Trỏ đúng ngữ cảnh (5) | Nhắc tên tệp (ví dụ `@specs/product.md`) là đủ, hay phải trỏ tới từng mục hoặc mã luật cụ thể? Dán một đoạn ngắn từ đề có bị coi là \"dán lại\" không? | |\n| Q3 | Dùng AI dựng quy trình (5) | Dùng skill hoặc template có sẵn của công cụ (ví dụ `/init`) để sinh flow có được tính không, hay phải để AI đề xuất từ đầu? Mức \"phản biện, chọn lọc\" tối thiểu là bao nhiêu? | |\n| Q4 | Phản biện và kiểm chứng (5) | Bảo AI tự chạy test rồi đọc output có được tính là \"chạy test thật\" không, hay người học phải tự chạy trong terminal? | |\n| Q5 | Hỏi lại chỗ mơ hồ (5) | Câu hỏi gửi cho ai, qua kênh nào? Có cần số lượng tối thiểu không? Câu chưa được trả lời thì ghi giả định vào RD có được chấp nhận không? | |\n\n### B2. Kiểm soát AI & cổng duyệt (4.2 — 10đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q6 | Reviewer phiên riêng, không sửa code (5) | \"Phiên riêng\" bắt buộc là cửa sổ hoặc tiến trình CLI khác, hay subagent có context riêng cũng được tính? Reviewer có được ghi tệp báo cáo không, và có bắt buộc chỉ ghi được vào thư mục review không? | |\n| Q7 | ≥ 2 luật được công cụ ép buộc (5) | Cơ chế nào được tính: permission `deny`, hook, giới hạn tools của agent, pre-commit git hook, CI? Hai luật dùng chung một cơ chế (hai dòng `deny`) có tính là 2 không? Pre-commit hook chạy lint/test có được tính là \"công cụ AI ép buộc\" không? | |\n\n### B3. Quy trình RD → BD → DD & thư mục AI (4.3 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q8 | Đủ tài liệu, đúng thứ tự, tệp sau dựa trên tệp trước (8) | \"Dựa trên tệp trước\" đánh giá thế nào: phải dẫn chiếu mã (BR-xx, AC-xx) giữa các tệp hay chỉ cần nội dung khớp? Thư mục có bắt buộc theo ví dụ `ai/01_RD…` không, hay đặt ở chỗ khác (ví dụ `specs/`) có README trỏ tới là được? RD/BD có được tách nhiều tệp không? | |\n| Q9 | 5 vai rõ ràng (4) | 5 vai bắt buộc đúng tên BA, Architect, Dev, Reviewer, QA, hay được đổi tên hoặc gộp? Mỗi vai có bắt buộc là subagent thật của công cụ không, hay tệp mô tả là đủ? | |\n| Q10 | Luật kiểm chứng được (4) | Cần bao nhiêu luật cứng thì đạt? Mỗi luật có bắt buộc đủ ngưỡng, tên, đường dẫn không? Luật dạng \"code phải khớp BD\" có được coi là kiểm chứng được không? | |\n| Q11 | Tệp tự nạp ngắn, README đủ dùng (4) | \"Ngắn\" là tối đa bao nhiêu dòng? Được dùng `CLAUDE.md` trỏ sang `AGENTS.md` rồi mới trỏ về thư mục AI (hai tầng) không? README chấm theo tiêu chí gì: người khác clone về chạy được flow mà không cần hỏi thêm? | |\n\n### B4. Đóng gói & vòng phản hồi ngược (4.4 — 15đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q12 | Workflow thêm entity dùng cho cả 3 entity (5) | Nếu Phiếu mượn cần bước riêng (kiểm tra BR liên entity), thêm tham số hoặc nhánh vào workflow có còn tính là \"không phải giải thích lại\" không? | |\n| Q13 | Yêu cầu thay đổi đi qua flow (6) | Chỉ cần commit tài liệu đứng trước commit code, hay mỗi bước sửa RD, BD, DD phải là commit riêng? Thay đổi chỉ ảnh hưởng DD thì có được bỏ qua RD/BD không? | |\n| Q14 | Skill/command gọi lại được (4) | Workflow dạng tệp markdown mà người học bảo AI \"đọc và làm theo\" có được tính không, hay bắt buộc là skill hoặc slash command gọi trực tiếp? | |\n\n### B5. Sản phẩm & Unit Test (4.5 — 20đ)\n\n| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |\n|---|---|---|---|\n| Q15 | Đủ chức năng, đúng 4 BR và yêu cầu thay đổi (10) | Chấm theo từng chức năng hay đạt/không đạt cả mục? Quyết định người học tự chọn khi đề mơ hồ (đã ghi trong RD) có bị coi là sai nếu khác ý người ra đề không? | |\n| Q16 | Test có tên chứa mã (4) | Mã là mã BR (BR01) hay cả mã chức năng/tiêu chí chấp nhận (`F-BOOK-01`, `AC-03`)? Test frontend có bắt buộc không, hay chỉ backend? | |\n| Q17 | Coverage backend ≥ 80% (3) | Coverage theo line, branch hay statement? Được loại trừ gì (seed, migration, cấu hình, `main`)? Chỉ tính unit test hay cả integration test (API với DB thật)? | |\n| Q18 | Giao diện dùng được, hiển thị lỗi (3) | Thông báo lỗi chỉ cần message tiếng Việt hay phải kèm mã lỗi? Có yêu cầu responsive hoặc chuẩn UI tối thiểu không? | |\n\n### B6. Chung về cách chấm\n\n| # | Câu hỏi | Trả lời |\n|---|---|---|\n| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? | |\n| Q20 | Điều kiện giới hạn 50 điểm vì \"code có trước RD/BD\": commit scaffold (khởi tạo framework, docker, cấu hình) trước khi có RD/BD có bị tính là \"code\" không? | |\n| Q21 | Người học tự gõ lại một sửa nhỏ (ví dụ lỗi chính tả) có bị coi là \"sửa tay\" không? Cấu hình (`.json`, `.env`) có nằm trong quy định \"không tự viết hay sửa tay code\" không? | |\n"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
The file /Users/anlt/du3-ai/library-management/specs/qa_requirement.md has been updated successfully. (file state is current in your context — no need to Read it back)
```

</details>

### 🤖 Claude · 2026-12-03 08:59:51

Tôi đã bỏ hết các lựa chọn trong [specs/qa_requirement.md](specs/qa_requirement.md). File quay về bản trước đó: mỗi câu hỏi có một cột **Trả lời** để trống, và tôi cũng gỡ đoạn "Cách trả lời" cùng cột "Ngày".

### 🧑 Người dùng · 2026-12-03 09:02:02

```
loại bỏ đi cột trả lời giúp tôi
```

<details><summary>🔧 Read</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_requirement.md"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
1	# Thư viện Sách Mini — Câu hỏi làm rõ yêu cầu
2	
3	## A. Câu hỏi nghiệp vụ
4	
5	### A1. Quản lý Sách (mục 1.1)
6	
7	| # | Câu hỏi | Trả lời |
8	|---|---|---|
9	| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Xoá sách rồi có dùng lại mã không? | |
10	| S2 | "Số còn lại" được tính (số lượng − số phiếu chưa trả) hay lưu thành cột riêng? | |
11	| S3 | Số lượng nhỏ nhất là 0 hay 1? Có giới hạn trên không? | |
12	| S4 | Sửa số lượng xuống thấp hơn số cuốn đang cho mượn thì chặn hay cho phép? | |
13	| S5 | Thể loại chọn từ danh sách cố định hay nhập tự do? Có cần màn hình quản lý thể loại không? | |
14	| S6 | Có cho phép hai sách trùng cả tên lẫn tác giả không? | |
15	| S7 | Tìm kiếm có phân biệt hoa thường và dấu tiếng Việt không? Khớp một phần hay toàn bộ? Một ô tìm chung cho tên và tác giả hay hai ô riêng? | |
16	| S8 | Trường nào bắt buộc, mỗi trường dài tối đa bao nhiêu ký tự? | |
17	| S9 | Sách chỉ còn phiếu **đã trả** thì có xoá được không? Nếu được, lịch sử phiếu xử lý thế nào (xoá cứng hay xoá mềm)? | |
18	
19	### A2. Quản lý Thành viên (mục 1.2)
20	
21	| # | Câu hỏi | Trả lời |
22	|---|---|---|
23	| M1 | Mã `M0001` có tự sinh không? Có dùng lại mã sau khi xoá không? | |
24	| M2 | Kiểm tra email trùng có phân biệt hoa thường không? Có bỏ khoảng trắng đầu cuối không? Kiểm tra định dạng email đến mức nào? | |
25	| M3 | "Ngày đăng ký" tự lấy ngày hôm nay hay thủ thư nhập? Có được sửa không? Có được là ngày trong tương lai không? | |
26	| M4 | "Số sách chưa trả" có tính cả phiếu đang quá hạn không? | |
27	| M5 | Thành viên chỉ còn phiếu đã trả thì có xoá được không? Lịch sử phiếu xử lý thế nào? | |
28	| M6 | Họ tên có bắt buộc không? Giới hạn độ dài và ký tự cho phép? | |
29	
30	### A3. Mượn & Trả (mục 1.3)
31	
32	| # | Câu hỏi | Trả lời |
33	|---|---|---|
34	| L1 | Ngày mượn luôn là hôm nay hay thủ thư được chọn ngày trong quá khứ? | |
35	| L2 | Ngày trả luôn là hôm nay hay được chọn? | |
36	| L3 | Lọc "Đang mượn" có gồm phiếu quá hạn không, hay ba trạng thái tách rời nhau? | |
37	| L4 | Phiếu trả trễ, sau khi trả, có cần đánh dấu "trả trễ" không hay chỉ hiện "Đã trả"? | |
38	| L5 | Một thành viên có được mượn hai cuốn của cùng một đầu sách cùng lúc không? | |
39	| L6 | Sách có số còn lại bằng 0 thì chặn mượn với mã lỗi nào? (đề không có BR cho trường hợp này) | |
40	| L7 | Trả một phiếu đã trả rồi thì báo lỗi gì? | |
41	| L8 | Có được sửa, huỷ hoặc xoá phiếu tạo nhầm không? | |
42	| L9 | "Hiển thị nổi bật" cụ thể là gì (màu, nhãn)? Có cần hiện số ngày quá hạn không? Chỉ ở danh sách phiếu hay cả ở màn hình thành viên? | |
43	| L10 | Danh sách phiếu có cần tìm theo thành viên hoặc sách không? Sắp xếp theo tiêu chí nào? | |
44	
45	### A4. Luật nghiệp vụ (mục 1.4)
46	
47	| # | Câu hỏi | Trả lời |
48	|---|---|---|
49	| BR-a | **BR-01**: phiếu quá hạn có được tính vào giới hạn 3 cuốn không? | |
50	| BR-b | **BR-02**: 14 ngày tính theo ngày lịch hay ngày làm việc? Mượn ngày 1, hạn trả ngày 15: ngày 15 đã quá hạn chưa, hay từ ngày 16? | |
51	| BR-c | **BR-03**: "quá hạn" là hôm nay > hạn trả hay ≥ hạn trả? "Hôm nay" lấy theo múi giờ nào? | |
52	| BR-d | Khi một yêu cầu vi phạm cùng lúc BR-01, BR-03 và hết sách, trả mã lỗi nào trước? (thứ tự kiểm tra luật) | |
53	| BR-e | **BR-04** chỉ chặn xoá khi còn phiếu chưa trả. Còn khi chỉ có phiếu đã trả thì sao? (liên quan S9, M5) | |
54	| BR-f | "Quá hạn" là trạng thái lưu trong DB hay suy ra từ ngày mỗi lần truy vấn? | |
55	
56	### A5. Chung
57	
58	| # | Câu hỏi | Trả lời |
59	|---|---|---|
60	| G1 | Mã lỗi theo định dạng nào (ví dụ `BOOK_NOT_FOUND` hay `E001`)? Lỗi validate có cần chỉ rõ từng trường không? | |
61	| G2 | Các danh sách có cần phân trang không? Mỗi trang bao nhiêu dòng? | |
62	| G3 | Dữ liệu mẫu cần bao nhiêu sách, thành viên, phiếu? Ngoài một phiếu quá hạn, có cần thêm trường hợp nào (thành viên đủ 3 cuốn, sách đã hết)? | |
63	| G4 | Giao diện có phải toàn bộ bằng tiếng Việt không? Ngày hiển thị theo định dạng nào (`dd/MM/yyyy`)? | |
64	
65	## B. Câu hỏi về thang chấm điểm
66	
67	Bám theo 90 điểm còn lại sau khi bỏ hai tiêu chí chỉ chấm được bằng bằng chứng: nhật ký từng cổng duyệt (4.2, 5đ) và "mỗi lần AI sai dẫn tới sửa thư mục AI, kèm tệp so sánh" (4.2, 5đ).
68	
69	### B1. Tư duy & cách hỏi AI (4.1 — 25đ)
70	
71	| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
72	|---|---|---|---|
73	| Q1 | Chia việc thành bước nhỏ (5) | "Một mục tiêu rõ ràng" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu nhiều việc liên quan nhau có bị trừ điểm không? | |
74	| Q2 | Trỏ đúng ngữ cảnh (5) | Nhắc tên tệp (ví dụ `@specs/product.md`) là đủ, hay phải trỏ tới từng mục hoặc mã luật cụ thể? Dán một đoạn ngắn từ đề có bị coi là "dán lại" không? | |
75	| Q3 | Dùng AI dựng quy trình (5) | Dùng skill hoặc template có sẵn của công cụ (ví dụ `/init`) để sinh flow có được tính không, hay phải để AI đề xuất từ đầu? Mức "phản biện, chọn lọc" tối thiểu là bao nhiêu? | |
76	| Q4 | Phản biện và kiểm chứng (5) | Bảo AI tự chạy test rồi đọc output có được tính là "chạy test thật" không, hay người học phải tự chạy trong terminal? | |
77	| Q5 | Hỏi lại chỗ mơ hồ (5) | Câu hỏi gửi cho ai, qua kênh nào? Có cần số lượng tối thiểu không? Câu chưa được trả lời thì ghi giả định vào RD có được chấp nhận không? | |
78	
79	### B2. Kiểm soát AI & cổng duyệt (4.2 — 10đ)
80	
81	| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
82	|---|---|---|---|
83	| Q6 | Reviewer phiên riêng, không sửa code (5) | "Phiên riêng" bắt buộc là cửa sổ hoặc tiến trình CLI khác, hay subagent có context riêng cũng được tính? Reviewer có được ghi tệp báo cáo không, và có bắt buộc chỉ ghi được vào thư mục review không? | |
84	| Q7 | ≥ 2 luật được công cụ ép buộc (5) | Cơ chế nào được tính: permission `deny`, hook, giới hạn tools của agent, pre-commit git hook, CI? Hai luật dùng chung một cơ chế (hai dòng `deny`) có tính là 2 không? Pre-commit hook chạy lint/test có được tính là "công cụ AI ép buộc" không? | |
85	
86	### B3. Quy trình RD → BD → DD & thư mục AI (4.3 — 20đ)
87	
88	| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
89	|---|---|---|---|
90	| Q8 | Đủ tài liệu, đúng thứ tự, tệp sau dựa trên tệp trước (8) | "Dựa trên tệp trước" đánh giá thế nào: phải dẫn chiếu mã (BR-xx, AC-xx) giữa các tệp hay chỉ cần nội dung khớp? Thư mục có bắt buộc theo ví dụ `ai/01_RD…` không, hay đặt ở chỗ khác (ví dụ `specs/`) có README trỏ tới là được? RD/BD có được tách nhiều tệp không? | |
91	| Q9 | 5 vai rõ ràng (4) | 5 vai bắt buộc đúng tên BA, Architect, Dev, Reviewer, QA, hay được đổi tên hoặc gộp? Mỗi vai có bắt buộc là subagent thật của công cụ không, hay tệp mô tả là đủ? | |
92	| Q10 | Luật kiểm chứng được (4) | Cần bao nhiêu luật cứng thì đạt? Mỗi luật có bắt buộc đủ ngưỡng, tên, đường dẫn không? Luật dạng "code phải khớp BD" có được coi là kiểm chứng được không? | |
93	| Q11 | Tệp tự nạp ngắn, README đủ dùng (4) | "Ngắn" là tối đa bao nhiêu dòng? Được dùng `CLAUDE.md` trỏ sang `AGENTS.md` rồi mới trỏ về thư mục AI (hai tầng) không? README chấm theo tiêu chí gì: người khác clone về chạy được flow mà không cần hỏi thêm? | |
94	
95	### B4. Đóng gói & vòng phản hồi ngược (4.4 — 15đ)
96	
97	| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
98	|---|---|---|---|
99	| Q12 | Workflow thêm entity dùng cho cả 3 entity (5) | Nếu Phiếu mượn cần bước riêng (kiểm tra BR liên entity), thêm tham số hoặc nhánh vào workflow có còn tính là "không phải giải thích lại" không? | |
100	| Q13 | Yêu cầu thay đổi đi qua flow (6) | Chỉ cần commit tài liệu đứng trước commit code, hay mỗi bước sửa RD, BD, DD phải là commit riêng? Thay đổi chỉ ảnh hưởng DD thì có được bỏ qua RD/BD không? | |
101	| Q14 | Skill/command gọi lại được (4) | Workflow dạng tệp markdown mà người học bảo AI "đọc và làm theo" có được tính không, hay bắt buộc là skill hoặc slash command gọi trực tiếp? | |
102	
103	### B5. Sản phẩm & Unit Test (4.5 — 20đ)
104	
105	| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
106	|---|---|---|---|
107	| Q15 | Đủ chức năng, đúng 4 BR và yêu cầu thay đổi (10) | Chấm theo từng chức năng hay đạt/không đạt cả mục? Quyết định người học tự chọn khi đề mơ hồ (đã ghi trong RD) có bị coi là sai nếu khác ý người ra đề không? | |
108	| Q16 | Test có tên chứa mã (4) | Mã là mã BR (BR01) hay cả mã chức năng/tiêu chí chấp nhận (`F-BOOK-01`, `AC-03`)? Test frontend có bắt buộc không, hay chỉ backend? | |
109	| Q17 | Coverage backend ≥ 80% (3) | Coverage theo line, branch hay statement? Được loại trừ gì (seed, migration, cấu hình, `main`)? Chỉ tính unit test hay cả integration test (API với DB thật)? | |
110	| Q18 | Giao diện dùng được, hiển thị lỗi (3) | Thông báo lỗi chỉ cần message tiếng Việt hay phải kèm mã lỗi? Có yêu cầu responsive hoặc chuẩn UI tối thiểu không? | |
111	
112	### B6. Chung về cách chấm
113	
114	| # | Câu hỏi | Trả lời |
115	|---|---|---|
116	| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? | |
117	| Q20 | Điều kiện giới hạn 50 điểm vì "code có trước RD/BD": commit scaffold (khởi tạo framework, docker, cấu hình) trước khi có RD/BD có bị tính là "code" không? | |
118	| Q21 | Người học tự gõ lại một sửa nhỏ (ví dụ lỗi chính tả) có bị coi là "sửa tay" không? Cấu hình (`.json`, `.env`) có nằm trong quy định "không tự viết hay sửa tay code" không? | |
119	
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "sed -i '' -E 's/ \\| Trả lời \\|$/ |/; s/^\\|---\\|---\\|---\\|---\\|$/|---|---|---|/; t; s/^\\|---\\|---\\|---\\|$/|---|---|/; s/ \\| \\|$/ |/' specs/qa_requirement.md && grep -c \"Trả lời\" specs/qa_requirement.md; sed -n '7,9p;71,73p;114,116p' specs/qa_requirement.md",
  "description": "Remove answer column from all tables"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
sed: 1: "s/ \| Trả lời \|$/  ...": undefined label '; s/^\|---\|---\|---\|$/|---|---|/; s/ \| \|$/ |/'
| # | Câu hỏi | Trả lời |
|---|---|---|
| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Xoá sách rồi có dùng lại mã không? | |
| # | Tiêu chí (điểm) | Câu hỏi | Trả lời |
|---|---|---|---|
| Q1 | Chia việc thành bước nhỏ (5) | "Một mục tiêu rõ ràng" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu nhiều việc liên quan nhau có bị trừ điểm không? | |
| # | Câu hỏi | Trả lời |
|---|---|---|
| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? | |
```

</details>

<details><summary>🔧 Bash</summary>

```json
{
  "command": "perl -i -pe 's/ \\| Trả lời \\|$/ |/; s/^\\|---(\\|---)+\\|$/substr($&,0,length($&)-4)/e; s/ \\| \\|$/ |/' specs/qa_requirement.md && grep -c \"Trả lời\" specs/qa_requirement.md; sed -n '7,9p;71,73p;114,116p' specs/qa_requirement.md",
  "description": "Remove answer column from all tables with perl"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
0
| # | Câu hỏi |
|---|---|
| S1 | Mã sách `B0001` do hệ thống tự sinh hay thủ thư nhập? Xoá sách rồi có dùng lại mã không? |
| # | Tiêu chí (điểm) | Câu hỏi |
|---|---|---|
| Q1 | Chia việc thành bước nhỏ (5) | "Một mục tiêu rõ ràng" nhỏ đến mức nào: mỗi prompt một tệp, một mục trong tệp, hay một bước của flow? Một prompt yêu cầu nhiều việc liên quan nhau có bị trừ điểm không? |
| # | Câu hỏi |
|---|---|
| Q19 | Rubric do AI chấm: người học có được biết prompt hoặc rubric chi tiết mà AI chấm sử dụng không? |
```

</details>

### 🤖 Claude · 2026-12-03 09:02:20

Tôi đã bỏ cột **Trả lời** ở tất cả các bảng trong [specs/qa_requirement.md](specs/qa_requirement.md). File không còn chữ "Trả lời" nào. Các bảng ở phần A giờ chỉ còn 2 cột (# và Câu hỏi). Các bảng ở phần B còn 3 cột (#, Tiêu chí, Câu hỏi), riêng bảng B6 còn 2 cột.

Tôi giữ nguyên các chỉnh sửa bạn đã tự làm trước đó, như việc bỏ phần header và các ghi chú ở đầu file.

### 🧑 Người dùng · 2026-12-03 09:07:21

```
cùng như vậy hãy soạn giúp tôi một file QA Answers để gợi ý những mục cho người ra đề, luôn trả lời bằng nhiều options nhưng không quá xa so với đề bài @docs/Bài_tập_sử_dụng_AI.md
```

<details><summary>🔧 Write</summary>

```json
{
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_answers.md",
  "content": "# Thư viện Sách Mini — Gợi ý trả lời\n\nCác lựa chọn trả lời gợi ý cho từng câu trong [qa_requirement.md](qa_requirement.md). Mọi lựa chọn đều nằm trong phạm vi `docs/Bài_tập_sử_dụng_AI.md`; không lựa chọn nào đưa vào tính năng ngoài phạm vi (đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách). Dòng **Căn cứ** chỉ ra mục của đề mà câu hỏi bám vào.\n\n## A. Câu hỏi nghiệp vụ\n\n### A1. Quản lý Sách (mục 1.1)\n\n**S1. Mã sách do ai tạo, có dùng lại mã không?**\n- a. Hệ thống tự sinh tuần tự `B0001`, `B0002`…; không dùng lại mã đã xoá.\n- b. Hệ thống tự sinh tuần tự; dùng lại mã trống nhỏ nhất.\n- c. Thủ thư nhập, hệ thống kiểm tra định dạng `B` + 4 chữ số và tính duy nhất.\n- Căn cứ: 1.1 \"Mã sách là duy nhất và không sửa được\".\n\n**S2. \"Số còn lại\" tính hay lưu?**\n- a. Tính khi truy vấn: số lượng − số phiếu chưa trả của sách.\n- b. Lưu cột riêng, giảm khi mượn, tăng khi trả.\n- c. Tuỳ người học, miễn luôn hiển thị đúng.\n- Căn cứ: 1.1 cột \"số còn lại\".\n\n**S3. Giới hạn số lượng?**\n- a. Số nguyên ≥ 1, không giới hạn trên.\n- b. Số nguyên ≥ 0 (cho phép đầu sách tạm thời không có cuốn nào), không giới hạn trên.\n- c. Số nguyên từ 1 đến 999.\n- Căn cứ: 1.1 cột \"số lượng\".\n\n**S4. Sửa số lượng thấp hơn số cuốn đang cho mượn?**\n- a. Chặn, trả mã lỗi kèm thông báo tiếng Việt.\n- b. Cho phép bằng đúng số đang mượn (số còn lại = 0), thấp hơn thì chặn.\n- Căn cứ: 1.1 \"sửa sách\"; 1.4 \"mọi lỗi phải có mã lỗi\".\n\n**S5. Thể loại nhập thế nào?**\n- a. Chọn từ danh sách cố định có sẵn trong seed, không cần màn hình quản lý thể loại.\n- b. Nhập tự do; bộ lọc lấy từ các thể loại đang có.\n- Căn cứ: 1.1 \"lọc theo thể loại\".\n\n**S6. Cho phép trùng tên và tác giả?**\n- a. Cho phép, vì mỗi sách có mã riêng.\n- b. Không cho phép, trả mã lỗi trùng.\n- Căn cứ: 1.1 chỉ quy định mã là duy nhất.\n\n**S7. Cách tìm kiếm?**\n- a. Một ô tìm chung cho tên và tác giả; khớp một phần; không phân biệt hoa thường; phân biệt dấu.\n- b. Như (a) nhưng không phân biệt cả dấu (\"de men\" tìm ra \"Dế Mèn\").\n- c. Hai ô tìm riêng cho tên và tác giả, khớp một phần, không phân biệt hoa thường.\n- Căn cứ: 1.1 \"tìm theo tên/tác giả\".\n\n**S8. Trường bắt buộc và độ dài?**\n- a. Tên, tác giả, thể loại, số lượng đều bắt buộc; tên và tác giả tối đa 200 ký tự.\n- b. Tuỳ người học tự đặt, miễn ghi trong RD và có mã lỗi validate.\n- Căn cứ: 1.1 danh sách trường.\n\n**S9. Xoá sách chỉ còn phiếu đã trả?**\n- a. Được xoá; phiếu đã trả vẫn giữ và hiển thị mã sách cùng tên đã lưu.\n- b. Được xoá mềm (ẩn khỏi danh sách), lịch sử phiếu giữ nguyên.\n- c. Tuỳ người học, miễn đúng BR-04 và danh sách phiếu không bị lỗi.\n- Căn cứ: 1.4 BR-04 chỉ chặn khi còn phiếu chưa trả.\n\n### A2. Quản lý Thành viên (mục 1.2)\n\n**M1. Mã thành viên do ai tạo, có dùng lại mã không?**\n- a. Hệ thống tự sinh tuần tự `M0001`…; không dùng lại.\n- b. Hệ thống tự sinh; dùng lại mã trống nhỏ nhất.\n- Căn cứ: 1.2 cột \"mã (`M0001`)\".\n\n**M2. Kiểm tra email?**\n- a. Bỏ khoảng trắng đầu cuối; so trùng không phân biệt hoa thường; kiểm tra định dạng cơ bản `x@y.z`.\n- b. Như (a) nhưng so trùng phân biệt hoa thường.\n- Căn cứ: 1.2 \"Email là duy nhất\".\n\n**M3. Ngày đăng ký?**\n- a. Tự lấy ngày hôm nay khi thêm; không cho sửa.\n- b. Mặc định hôm nay, thủ thư được sửa nhưng không được là ngày tương lai.\n- Căn cứ: 1.2 cột \"ngày đăng ký\".\n\n**M4. \"Số sách chưa trả\" có tính phiếu quá hạn?**\n- a. Có, tính mọi phiếu chưa trả (gồm cả quá hạn).\n- b. Có, và hiển thị thêm số phiếu quá hạn bên cạnh.\n- Căn cứ: 1.2 cột \"số sách chưa trả\".\n\n**M5. Xoá thành viên chỉ còn phiếu đã trả?**\n- a. Được xoá; phiếu đã trả vẫn giữ mã và tên thành viên đã lưu.\n- b. Được xoá mềm, lịch sử phiếu giữ nguyên.\n- c. Tuỳ người học, miễn đúng BR-04.\n- Căn cứ: 1.4 BR-04.\n\n**M6. Họ tên?**\n- a. Bắt buộc, tối đa 100 ký tự, cho phép chữ có dấu và khoảng trắng.\n- b. Tuỳ người học tự đặt, miễn ghi trong RD.\n- Căn cứ: 1.2 cột \"họ tên\".\n\n### A3. Mượn & Trả (mục 1.3)\n\n**L1. Ngày mượn?**\n- a. Luôn là ngày hôm nay của hệ thống (thay được trong test).\n- b. Mặc định hôm nay, thủ thư được chọn ngày trong quá khứ nhưng không phải tương lai.\n- Căn cứ: 1.3 \"tạo phiếu mượn\"; 2 \"'Hôm nay' phải thay được trong test\".\n\n**L2. Ngày trả?**\n- a. Luôn là ngày hôm nay của hệ thống.\n- b. Mặc định hôm nay, được chọn ngày từ ngày mượn đến hôm nay.\n- Căn cứ: 1.3 \"trả sách\".\n\n**L3. Quan hệ giữa ba trạng thái lọc?**\n- a. Ba trạng thái tách rời: \"Đang mượn\" chỉ gồm phiếu còn hạn, \"Quá hạn\" là phiếu chưa trả đã qua hạn, \"Đã trả\" là phiếu đã trả.\n- b. Như (a), thêm lựa chọn \"Tất cả\" làm mặc định.\n- Căn cứ: 1.3 \"lọc theo trạng thái Đang mượn / Quá hạn / Đã trả\".\n\n**L4. Phiếu trả trễ hiển thị thế nào sau khi trả?**\n- a. Chỉ hiện \"Đã trả\".\n- b. Hiện \"Đã trả\" và nhãn phụ \"trả trễ\" (không tính tiền phạt).\n- Căn cứ: 1.3; \"tiền phạt\" ngoài phạm vi.\n\n**L5. Mượn hai cuốn cùng đầu sách cùng lúc?**\n- a. Cho phép, vẫn tính vào giới hạn 3 cuốn của BR-01.\n- b. Không cho phép, trả mã lỗi.\n- Căn cứ: 1.3 \"mỗi phiếu một cuốn\"; 1.4 BR-01.\n\n**L6. Sách hết (số còn lại = 0)?**\n- a. Backend chặn với mã lỗi riêng (ví dụ `BOOK_OUT_OF_STOCK`); UI vẫn hiển thị lỗi.\n- b. Như (a), và UI làm mờ hoặc ẩn sách hết khỏi danh sách chọn.\n- Căn cứ: 1.1 \"số còn lại\"; 1.4 \"mọi lỗi phải có mã lỗi\".\n\n**L7. Trả phiếu đã trả?**\n- a. Backend trả mã lỗi (ví dụ `LOAN_ALREADY_RETURNED`); UI không hiện nút trả cho phiếu đã trả.\n- b. Chỉ cần UI không hiện nút trả; backend vẫn chặn với mã lỗi.\n- Căn cứ: 1.3 \"trả sách\"; 1.4 \"mọi lỗi phải có mã lỗi\".\n\n**L8. Sửa, huỷ, xoá phiếu tạo nhầm?**\n- a. Không hỗ trợ; đề chỉ yêu cầu tạo phiếu và trả sách.\n- b. Không hỗ trợ sửa; thủ thư xử lý bằng thao tác trả sách.\n- Căn cứ: 1.3 chỉ liệt kê \"tạo phiếu mượn\" và \"trả sách\".\n\n**L9. \"Hiển thị nổi bật\"?**\n- a. Tô màu dòng phiếu quá hạn (đỏ hoặc cam) trong danh sách phiếu.\n- b. Như (a), kèm nhãn \"Quá hạn\" và số ngày quá hạn.\n- c. Tuỳ người học, miễn nhận ra ngay; chỉ áp dụng ở danh sách phiếu.\n- Căn cứ: 1.3 \"phiếu quá hạn hiển thị nổi bật\".\n\n**L10. Tìm kiếm và sắp xếp danh sách phiếu?**\n- a. Chỉ lọc theo trạng thái; sắp xếp ngày mượn mới nhất trước.\n- b. Chỉ lọc theo trạng thái; sắp xếp hạn trả gần nhất trước.\n- c. Tuỳ người học.\n- Căn cứ: 1.3 chỉ yêu cầu lọc theo trạng thái.\n\n### A4. Luật nghiệp vụ (mục 1.4)\n\n**BR-a. BR-01 có tính phiếu quá hạn?**\n- a. Có, tính mọi phiếu chưa trả.\n- Căn cứ: BR-01 \"3 cuốn chưa trả cùng lúc\".\n\n**BR-b. Cách tính 14 ngày?**\n- a. Ngày lịch; hạn trả = ngày mượn + 14 (mượn 01/12 thì hạn 15/12).\n- b. Ngày lịch; tính cả ngày mượn (mượn 01/12 thì hạn 14/12).\n- Căn cứ: BR-02 \"ngày mượn + 14 ngày\".\n\n**BR-c. Khi nào quá hạn, \"hôm nay\" theo múi giờ nào?**\n- a. Quá hạn khi hôm nay > hạn trả (ngày hạn trả vẫn còn hạn); múi giờ Asia/Ho_Chi_Minh.\n- b. Quá hạn khi hôm nay ≥ hạn trả; múi giờ Asia/Ho_Chi_Minh.\n- c. Như (a) nhưng theo giờ máy chủ.\n- Căn cứ: BR-03; 2 \"'Hôm nay' phải thay được trong test\".\n\n**BR-d. Thứ tự kiểm tra khi vi phạm nhiều luật?**\n- a. Tồn tại thành viên/sách → BR-03 (quá hạn) → BR-01 (đủ 3 cuốn) → hết sách; trả lỗi đầu tiên gặp.\n- b. Tồn tại → hết sách → BR-01 → BR-03; trả lỗi đầu tiên gặp.\n- c. Tuỳ người học, miễn ghi rõ thứ tự trong DD và có test.\n- Căn cứ: đầu ra DD \"thứ tự kiểm tra luật\".\n\n**BR-e. BR-04 khi chỉ còn phiếu đã trả?**\n- a. Cho xoá (thống nhất với S9, M5).\n- b. Tuỳ người học, miễn không vi phạm BR-04.\n- Căn cứ: BR-04 chỉ nói \"phiếu chưa trả\".\n\n**BR-f. \"Quá hạn\" lưu hay suy ra?**\n- a. Suy ra từ hạn trả và \"hôm nay\" mỗi lần truy vấn.\n- b. Tuỳ người học, miễn đổi \"hôm nay\" trong test thì trạng thái đổi theo.\n- Căn cứ: 2 \"'Hôm nay' phải thay được trong test\".\n\n### A5. Chung\n\n**G1. Mã lỗi và lỗi validate?**\n- a. Mã dạng chữ (`BOOK_NOT_FOUND`, `MEMBER_EMAIL_DUPLICATE`), luật BR dùng mã gắn BR (`BR01_LOAN_LIMIT`); lỗi validate chỉ rõ trường.\n- b. Mã dạng số (`E001`…); lỗi validate chỉ rõ trường.\n- c. Tuỳ người học, miễn có bảng mã lỗi trong BD và thông báo tiếng Việt.\n- Căn cứ: 1.4 \"mã lỗi và thông báo tiếng Việt\"; BD \"bảng mã lỗi\".\n\n**G2. Phân trang?**\n- a. Không bắt buộc.\n- b. Có, 10–20 dòng mỗi trang.\n- Căn cứ: đề không nhắc phân trang.\n\n**G3. Dữ liệu mẫu?**\n- a. Khoảng 10 sách, 5 thành viên, 8 phiếu; có ít nhất 1 phiếu quá hạn, 1 phiếu đã trả, 1 phiếu đang mượn.\n- b. Như (a), thêm 1 thành viên đã đủ 3 cuốn và 1 sách đã hết để demo BR-01 và hết sách.\n- Căn cứ: 1.4 \"có dữ liệu mẫu, ít nhất 1 phiếu quá hạn\".\n\n**G4. Ngôn ngữ và định dạng ngày?**\n- a. Toàn bộ giao diện tiếng Việt; ngày `dd/MM/yyyy`.\n- b. Thông báo lỗi tiếng Việt, nhãn giao diện tuỳ ý; ngày `dd/MM/yyyy`.\n- Căn cứ: 1.4 \"thông báo tiếng Việt\".\n\n## B. Câu hỏi về thang chấm điểm\n\n### B1. Tư duy & cách hỏi AI (4.1 — 25đ)\n\n**Q1. Mức \"bước nhỏ\"?**\n- a. Mỗi prompt một mục tiêu gắn với một bước của flow (ví dụ \"viết RD\", \"viết DD cho Sách\").\n- b. Mỗi prompt một tệp hoặc một mục trong tệp.\n- c. Không có ngưỡng cứng; prompt nhiều việc liên quan vẫn được nếu cùng một mục tiêu.\n- Căn cứ: 4.1 \"mỗi lần hỏi AI một mục tiêu rõ ràng\".\n\n**Q2. Mức trỏ ngữ cảnh?**\n- a. Trỏ tên tệp là đủ; trỏ thêm mã luật (BR-xx) được đánh giá cao hơn.\n- b. Phải trỏ tới mục hoặc mã luật cụ thể.\n- c. Dán đoạn ngắn từ đề được chấp nhận nếu tệp đó chưa có trong dự án.\n- Căn cứ: 4.1 \"trỏ tới tệp/luật cần đọc thay vì dán lại\".\n\n**Q3. Dùng skill/template có sẵn?**\n- a. Được, miễn chat log cho thấy người học phản biện và chỉnh lại đầu ra.\n- b. Được dùng làm điểm khởi đầu, nhưng bộ luật và vai phải do người học định hướng.\n- Căn cứ: 4.1 \"để AI đề xuất rồi phản biện, chọn lọc\"; \"Không có template cho sẵn\".\n\n**Q4. AI tự chạy test có tính là \"chạy test thật\"?**\n- a. Có, nếu output thật của test runner hiện trong chat log.\n- b. Có, nhưng người học phải tự xem kết quả, không chỉ tin lời tóm tắt của AI.\n- Căn cứ: 3.5 \"Don't Trust, Verify\".\n\n**Q5. Cách hỏi lại chỗ mơ hồ?**\n- a. Gửi câu hỏi cho người ra đề; câu chưa có trả lời thì ghi giả định vào RD và đi tiếp.\n- b. Ghi danh sách câu hỏi và giả định trong RD là đủ; không yêu cầu số lượng tối thiểu.\n- Căn cứ: 1 \"Phát hiện và hỏi lại người ra đề\"; RD \"danh sách câu hỏi còn mơ hồ\".\n\n### B2. Kiểm soát AI & cổng duyệt (4.2 — 10đ)\n\n**Q6. \"Phiên riêng\" của Reviewer?**\n- a. Một phiên chat hoặc tiến trình CLI riêng, không dùng chung context với Dev.\n- b. Subagent có context riêng cũng được tính, miễn bị giới hạn quyền chỉ đọc code.\n- c. Reviewer được ghi báo cáo, nhưng chỉ vào thư mục review.\n- Căn cứ: 2 \"Reviewer… không được sửa code, chạy ở phiên chat riêng với Dev\".\n\n**Q7. Cơ chế ép buộc nào được tính?**\n- a. Permission (`deny`/`allow`), hook của công cụ AI, giới hạn tools của agent; mỗi luật khác nhau tính là một luật.\n- b. Như (a), và git pre-commit hook cũng được tính.\n- c. Phải là hai cơ chế khác nhau (ví dụ một permission và một hook).\n- Căn cứ: 2 \"permission hoặc hook chặn sửa file ngoài phạm vi\".\n\n### B3. Quy trình RD → BD → DD & thư mục AI (4.3 — 20đ)\n\n**Q8. \"Tệp sau dựa trên tệp trước\" và cấu trúc thư mục?**\n- a. Tệp sau dẫn chiếu mã của tệp trước (BR-xx, AC-xx, mã API, mã lỗi); thư mục tự tổ chức, miễn README chỉ rõ.\n- b. Chỉ cần nội dung khớp; thư mục tự tổ chức.\n- c. RD, BD là tệp riêng; DD mỗi entity một tệp; không gộp.\n- Căn cứ: 2 \"Thư mục AI tự tổ chức\"; 3.2 \"One File - One Purpose\".\n\n**Q9. Tên và hình thức 5 vai?**\n- a. Đủ 5 trách nhiệm BA, Architect, Dev, Reviewer, QA, mỗi vai một tệp; tên có thể khác.\n- b. Mỗi vai một tệp mô tả là đủ; dùng subagent thật được đánh giá cao hơn.\n- Căn cứ: 2 \"mỗi vai một tệp, nêu rõ được làm / không được làm / đầu ra\".\n\n**Q10. Luật kiểm chứng được?**\n- a. Mỗi luật cứng có ít nhất một yếu tố đo được: ngưỡng (≥ 80%), tên (quy ước tên test), hoặc đường dẫn (thư mục được phép sửa).\n- b. Không có số lượng tối thiểu; luật chung chung như \"code phải khớp BD\" không được tính.\n- Căn cứ: 4.3 \"có ngưỡng, tên, đường dẫn cụ thể\".\n\n**Q11. Tệp tự nạp và README?**\n- a. Tệp tự nạp chỉ trỏ về thư mục AI, không chép lại luật; trỏ hai tầng (`CLAUDE.md` → `AGENTS.md`) được chấp nhận.\n- b. Không có ngưỡng số dòng cố định; README đủ khi người khác đọc xong dùng được flow mà không cần hỏi thêm.\n- Căn cứ: 2 \"Tệp đó chỉ ngắn và trỏ về thư mục AI\"; ví dụ `ai/README.md`.\n\n### B4. Đóng gói & vòng phản hồi ngược (4.4 — 15đ)\n\n**Q12. Workflow thêm entity có nhánh riêng cho Phiếu mượn?**\n- a. Được, miễn vẫn là một workflow gọi bằng tham số entity.\n- b. Được, miễn không phải giải thích lại quy trình trong chat.\n- Căn cứ: 4.4 \"dùng cho cả 3 entity, không phải giải thích lại\".\n\n**Q13. Cách chia commit cho yêu cầu thay đổi?**\n- a. Commit sửa tài liệu (RD/BD/DD liên quan) đi trước commit sửa code là đủ.\n- b. Mỗi tài liệu một commit riêng, sau đó commit code.\n- c. Thay đổi chỉ ảnh hưởng DD thì chỉ cần sửa DD, nhưng ghi lý do bỏ qua RD/BD trong nhật ký.\n- Căn cứ: 2 \"Sửa RD/BD/DD trước, duyệt, commit, rồi mới sửa code\".\n\n**Q14. Workflow markdown có tính là skill/command?**\n- a. Có, nếu gọi lại được bằng một câu ngắn trỏ tới tệp workflow.\n- b. Nên là skill hoặc slash command của công cụ; workflow markdown chỉ tính cho 4.4 dòng đầu.\n- Căn cứ: 2 \"phải thành workflow, command hoặc skill gọi lại được\".\n\n### B5. Sản phẩm & Unit Test (4.5 — 20đ)\n\n**Q15. Cách chấm chức năng?**\n- a. Chấm từng chức năng và từng BR, có điểm từng phần.\n- b. Quyết định tự chọn khi đề mơ hồ không bị trừ điểm nếu đã ghi trong RD.\n- Căn cứ: 4.5 \"Đủ chức năng, đúng 4 luật nghiệp vụ\".\n\n**Q16. Mã trong tên test?**\n- a. Mã BR cho test luật (`BR01_...`) và mã chức năng hoặc tiêu chí chấp nhận cho test chức năng.\n- b. Chỉ bắt buộc test backend; test frontend không bắt buộc.\n- Căn cứ: 2 \"mỗi luật BR và mỗi chức năng có test, tên test chứa mã\".\n\n**Q17. Coverage?**\n- a. Line coverage của backend; được loại trừ seed, migration, cấu hình, entry point.\n- b. Line coverage, tính cả unit test và integration test của backend.\n- Căn cứ: 2 \"Coverage backend ≥ 80%\"; UT \"báo cáo coverage xuất từ test runner\".\n\n**Q18. Thông báo lỗi trên giao diện?**\n- a. Hiện thông báo tiếng Việt; mã lỗi hiện kèm hoặc không đều được.\n- b. Hiện cả mã lỗi và thông báo tiếng Việt; không yêu cầu responsive.\n- Căn cứ: 1.4 \"mã lỗi và thông báo tiếng Việt\"; 4.5 \"hiển thị thông báo lỗi\".\n\n### B6. Chung về cách chấm\n\n**Q19. Có công bố rubric chi tiết của AI chấm?**\n- a. Không; mục 4 của đề là rubric chính thức.\n- b. Có, công bố ở mức tiêu chí, không công bố prompt.\n- Căn cứ: 4 \"chấm bởi AI theo rubric\".\n\n**Q20. Commit scaffold trước RD/BD có bị tính là \"code\"?**\n- a. Không, nếu chỉ là khung dự án và cấu hình, không chứa logic nghiệp vụ.\n- b. Có; mọi mã nguồn ứng dụng phải có sau RD/BD, chỉ thư mục AI và tệp tự nạp được có trước.\n- Căn cứ: 4 cảnh báo \"code có trước RD/BD\"; 2 \"Không được bảo AI code ngay từ đầu\".\n\n**Q21. \"Sửa tay\" gồm những gì?**\n- a. Mọi thay đổi code hoặc cấu hình do người học tự gõ đều là sửa tay và phải ghi nhật ký.\n- b. Chỉ tính code và cấu hình chạy ứng dụng; sửa lỗi chính tả trong tài liệu không tính.\n- Căn cứ: 1 \"Không tự viết hay sửa tay code\"; 4 cảnh báo \"sửa tay code mà không ghi nhật ký\".\n"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
File created successfully at: /Users/anlt/du3-ai/library-management/specs/qa_answers.md (file state is current in your context — no need to Read it back)
```

</details>

<details><summary>🔧 Edit</summary>

```json
{
  "replace_all": false,
  "file_path": "/Users/anlt/du3-ai/library-management/specs/qa_answers.md",
  "old_string": "- a. Có, tính mọi phiếu chưa trả.\n- Căn cứ: BR-01",
  "new_string": "- a. Có, tính mọi phiếu chưa trả.\n- b. Có, nhưng khi thành viên đã có phiếu quá hạn thì báo lỗi BR-03 trước, không báo BR-01.\n- Căn cứ: BR-01"
}
```

</details>

<details><summary>Kết quả tool</summary>

```
The file /Users/anlt/du3-ai/library-management/specs/qa_answers.md has been updated successfully. (file state is current in your context — no need to Read it back)
```

</details>

### 🤖 Claude · 2026-12-03 09:08:56

Đã tạo [specs/qa_answers.md](specs/qa_answers.md), dùng để gợi ý đáp án cho người ra đề chọn.

- **Bám theo file câu hỏi:** dùng cùng mã câu và thứ tự với [qa_requirement.md](specs/qa_requirement.md), gồm S1–S9, M1–M6, L1–L10, BR-a–BR-f, G1–G4 và Q1–Q21.
- **Mỗi câu có 2–3 lựa chọn** (a, b, c), kèm một dòng **Căn cứ** ghi mục của đề mà câu đó bám vào. Người ra đề nhìn vào là biết lựa chọn nào cũng nằm trong phạm vi đề.
- **Không vượt phạm vi đề:**
  - Không lựa chọn nào đưa vào các tính năng ngoài phạm vi, như tiền phạt, gia hạn hay đặt trước sách.
  - Câu L4 (phiếu trả trễ) ghi rõ "không tính tiền phạt".
  - Câu L8 (sửa hoặc huỷ phiếu tạo nhầm) chỉ có các lựa chọn "không hỗ trợ", vì đề chỉ yêu cầu tạo phiếu và trả sách.
- **Lựa chọn "Tuỳ người học":** tôi giữ ở những chỗ đề thật sự để mở, như thứ tự kiểm tra luật, định dạng mã lỗi và cách hiển thị nổi bật. Kèm theo luôn là điều kiện phải ghi rõ trong RD, DD hoặc BD.

Tôi chưa commit file này.

### 🧑 Người dùng · 2026-12-03 09:14:03

```
hiện tại trong @specs/qa_answers.md  hãy đánh giá file @specs/product.md dự án đang đáp ứng đủ theo câu trả lời hay không
```

### 🤖 Claude · 2026-12-03 09:14:48

# Đánh giá [specs/product.md](specs/product.md) theo các lựa chọn trong [specs/qa_answers.md](specs/qa_answers.md)

**Kết luận:** [product.md](specs/product.md) trả lời được phần lớn câu hỏi nghiệp vụ nhưng chưa đủ hết. Trong 35 câu của phần A:

| Mức | Số câu | Ý nghĩa |
|---|---|---|
| ✅ Đáp ứng rõ | 16 | RD chốt đúng một lựa chọn trong qa_answers |
| 🟢 Đáp ứng ngầm | 5 | Suy ra được từ RD, nhưng chưa ghi thẳng |
| 🟡 Một phần | 11 | Thiếu một vài ý, hoặc chọn một phương án lai không có trong danh sách lựa chọn |
| 🔴 Chưa có | 3 | RD không nhắc tới |

## ✅ Đáp ứng rõ (16)
| Câu | RD đang chọn | Căn cứ |
|---|---|---|
| S2 | a. số còn lại được tính, không lưu | FR-001 |
| S3 | a. số lượng ≥ 1, không giới hạn trên | FR-005 |
| S4 | a. chặn khi sửa số lượng thấp hơn số đang mượn | FR-007, US1-AC8 |
| S5 | b. thể loại nhập tự do | §8 |
| S9, M5, BR-e | b. xoá mềm, giữ lịch sử phiếu | FR-009, FR-016, §9 |
| M3 | a. ngày đăng ký là hôm nay, không sửa được | FR-012, FR-014 |
| L1, L2 | b. thủ thư chọn được ngày, không được sau hôm nay | FR-017, FR-018, FR-024 |
| L3 | b. ba trạng thái loại trừ nhau, có thêm "Tất cả" | FR-027, FR-028, §8 |
| L5 | a. được mượn nhiều cuốn cùng một sách | FR-023 |
| L8 | a. không sửa, không xoá phiếu | §7, §8 |
| BR-a | a. tính mọi phiếu chưa trả | FR-020 |
| BR-b | a. ngày lịch: mượn 01/12 thì hạn 15/12 | US3-AC1 |
| BR-f | a. trạng thái suy ra khi truy vấn, "hôm nay" thay được | FR-027, FR-032 |

## 🟢 Đáp ứng ngầm (5)
| Câu | Tình trạng |
|---|---|
| M4 | Số sách chưa trả được "suy ra từ các phiếu" (§5), nên có tính cả phiếu quá hạn, nhưng RD chưa ghi thẳng. |
| L4 | Trả trễ vẫn chuyển sang "Đã trả" (Edge cases), tương ứng lựa chọn a. |
| L6 | FR-022 có chặn mượn khi sách hết. RD chưa nói UI có ẩn hay làm mờ sách hết không; lựa chọn a vẫn đạt. |
| L7 | FR-025 có chặn ở backend. RD chưa nói UI ẩn nút trả với phiếu đã trả. |
| BR-d | Edge cases ghi "thứ tự chốt trong DD", tương ứng lựa chọn c. Cần kiểm tra DD Phiếu mượn có ghi thứ tự này và có test không. |

## 🟡 Một phần (11)
| Câu | Còn thiếu | Rủi ro |
|---|---|---|
| **S1, M1** | RD chọn "điền sẵn mã kế tiếp, thủ thư sửa được", tức là lai giữa lựa chọn a và c. | **Cao.** Nếu người ra đề chọn a (hệ thống tự sinh) thì phải sửa FR-004, FR-012, US1-AC4, US2-AC3 và phần validate mã. |
| S7 | Chưa nói tìm kiếm có phân biệt dấu không. Chưa nói dùng một ô tìm chung hay hai ô riêng. | Trung bình |
| S8 | Thiếu độ dài tối đa của tên và tác giả. | Thấp |
| M2 | Thiếu quy tắc bỏ khoảng trắng đầu cuối, và có phân biệt hoa thường khi so email trùng hay không. | Trung bình: `A@x.com` và `a@x.com` có thể cùng tồn tại. |
| M6 | Thiếu độ dài tối đa của họ tên. | Thấp |
| L9 | FR-029 chỉ ghi "nổi bật", chưa nói dùng màu hay nhãn, và có hiện số ngày quá hạn không. | Thấp: vẫn khớp lựa chọn c. |
| **BR-c** | Đã chốt quá hạn khi hôm nay > hạn trả (US4-AC2, AC3). **Chưa chốt múi giờ của "hôm nay".** | Trung bình: phiếu có thể bị lệch ngày khi chạy trong docker dùng giờ UTC. |
| G1 | Chưa nói lỗi validate có chỉ rõ từng trường không. Định dạng mã lỗi để BD quyết. | Thấp |
| G3 | FR-031 có đủ ba trạng thái phiếu. Chưa có thành viên đủ 3 cuốn và sách đã hết để demo (lựa chọn b). | Trung bình: không có dữ liệu sẵn để demo BR-01 và trường hợp hết sách. |
| G4 | Mới nói thông báo lỗi bằng tiếng Việt. Chưa nói ngôn ngữ của nhãn giao diện và định dạng ngày. | Thấp |

## 🔴 Chưa có (3)
| Câu | Gợi ý bổ sung |
|---|---|
| S6 | Ghi giả định "cho phép trùng tên và tác giả" (lựa chọn a) vào §8. |
| L10 | Chốt cách sắp xếp danh sách phiếu, ví dụ ngày mượn mới nhất trước. |
| G2 | Ghi "không phân trang" vào §7 hoặc §8. |

## Phần B: các câu liên quan tới RD
- **Q5 ✅** RD có §9 gồm các câu đã làm rõ và bảng câu hỏi còn mở (OQ-01 đến OQ-05). Tuy nhiên bảng này **chưa trỏ tới** [qa_requirement.md](specs/qa_requirement.md).
- **Q8 🟡** Các FR có dẫn chiếu mã US và BR. Tiêu chí chấp nhận chỉ được đánh số trong từng US, chưa có mã riêng (ví dụ `AC-US1-04`), nên DD và test khó dẫn chiếu tới (liên quan Q16).
- **Q15b ✅** Các quyết định tự chọn đều được ghi trong §8 và §9.

## Nên làm tiếp
1. **Ưu tiên cao:** hỏi người ra đề về S1/M1 và BR-c trước, vì đây là hai chỗ ảnh hưởng nhiều nhất tới code.
2. **Bổ sung vào bảng câu hỏi còn mở ở §9:** các ý đang 🟡 và 🔴, mỗi ý kèm giả định tạm thời, và trỏ tới [qa_requirement.md](specs/qa_requirement.md).
3. **Đưa thay đổi qua flow:** dùng skill `change-request` để BA Agent sửa RD trước, rồi mới tới BD, DD và code.

Bạn có muốn tôi chạy `change-request` để cập nhật [product.md](specs/product.md) theo các điểm trên không?
