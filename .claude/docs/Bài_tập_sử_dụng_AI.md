# 📘 BÀI TẬP THỰC HÀNH: XÂY DỰNG ỨNG DỤNG THƯ VIỆN SÁCH MINI THEO CHUẨN AI AGENTIC WORKFLOW

> **Mục tiêu cốt lõi:** Đánh giá **tư duy** và **cách vận dụng AI** của học viên qua từng bước hỏi AI: phân tách bài toán, cung cấp ngữ cảnh, kiểm chứng và kiểm soát đầu ra của AI, đóng gói quy trình để tái sử dụng, và thích nghi với công cụ AI của dự án. **Phần mềm chạy được chỉ chiếm 20% điểm, 80% còn lại nằm ở cách bạn làm việc và kiểm soát AI.**

---

## ⏰ THÔNG TIN CHUNG
* **Thời gian thực hiện:** 03 ngày
* **Hình thức:** Cá nhân
* **Công cụ:** Một công cụ AI coding: Claude Code, Codex, Cursor hoặc GitHub Copilot
* **Nguyên tắc:**
  * **Không tự viết hay sửa tay code.** Mọi dòng code do AI viết.
  * **Quy trình cũng do AI tạo.** Bộ luật, vai, workflow, skill và tài liệu RD/BD/DD đều được tạo bằng cách hỏi AI. Bạn định hướng, phản biện, duyệt và chỉnh. Chat log là bằng chứng chính cho tư duy của bạn.
  * **Không có template cho sẵn.** Bạn tự quyết định nội dung và cấu trúc từng tệp, miễn là đủ tệp và đủ quy trình.
* **Đầu ra bắt buộc:**
  1. **Source Code App (FE + BE):** chạy được, có `README.md` hướng dẫn cài, chạy app, chạy test.
  2. **Thư mục AI (`.agent/`, `ai/` hoặc tương đương):** bộ luật, 5 tệp vai, workflow, skill (nếu có), và tệp tự nạp của công cụ (`CLAUDE.md`, `AGENTS.md`...).
  3. **Bộ Tài Liệu Quy Trình Bắt Buộc:**
     - 📄 **RD** (Requirement Definition): chức năng, luật nghiệp vụ, tiêu chí chấp nhận, danh sách câu hỏi còn mơ hồ
     - 📐 **BD** (Basic Design): kiến trúc, danh sách màn hình, danh sách API, thiết kế DB, bảng mã lỗi
     - 🧩 **DD** (Detail Design): mỗi entity một tệp, gồm luồng xử lý, validate, thứ tự kiểm tra luật, file và test sẽ tạo
     - 🔍 **Code Review Report:** mỗi entity ít nhất một báo cáo của Reviewer Agent
     - 🧪 **UT** (Unit Test): test case cho từng tiêu chí chấp nhận, kèm **báo cáo coverage** xuất từ test runner
     - 🗒️ **Nhật ký:** mỗi cổng duyệt, mỗi lần AI làm sai, mỗi thay đổi yêu cầu
     - ⚖️ **So sánh:** kết quả khi giao việc cho AI **không có** flow và **có** flow
  4. **Export toàn bộ thread chat** với AI của mọi phiên, không cắt xóa.
* **Cách nộp:** file zip toàn bộ thư mục dự án, **giữ nguyên thư mục `.git`**, bỏ `node_modules`, `bin/`, `obj/`, `target/`. Commit ít nhất cuối mỗi ngày, không squash.

---

## 🎯 1. YÊU CẦU NGHIỆP VỤ

Xây dựng ứng dụng Web **quản lý mượn trả sách** cho một thư viện nhỏ (dữ liệu hư cấu). Người dùng duy nhất là thủ thư, không cần đăng nhập.

### 1.1. Quản lý Sách
* Danh sách sách: mã (`B0001`), tên, tác giả, thể loại, số lượng, **số còn lại**. Tìm theo tên/tác giả, lọc theo thể loại.
* Thêm, sửa, xóa sách. Mã sách là duy nhất và không sửa được.

### 1.2. Quản lý Thành viên
* Danh sách thành viên: mã (`M0001`), họ tên, email, ngày đăng ký, số sách chưa trả. Tìm theo tên/email.
* Thêm, sửa, xóa thành viên. Email là duy nhất.

### 1.3. Mượn & Trả sách
* Tạo phiếu mượn: chọn thành viên và sách, mỗi phiếu một cuốn.
* Trả sách.
* Danh sách phiếu mượn, lọc theo trạng thái **Đang mượn / Quá hạn / Đã trả**. Phiếu quá hạn hiển thị nổi bật.

### 1.4. Luật nghiệp vụ
| Mã | Luật |
| --- | --- |
| BR-01 | Mỗi thành viên mượn tối đa **3 cuốn** chưa trả cùng lúc |
| BR-02 | Hạn trả = ngày mượn + **14 ngày** |
| BR-03 | Thành viên đang có sách **quá hạn** thì không được mượn thêm |
| BR-04 | Không xóa được sách hoặc thành viên còn phiếu **chưa trả** |

Mọi lỗi phải có **mã lỗi** và **thông báo tiếng Việt** rõ ràng. Có dữ liệu mẫu (seed), trong đó có ít nhất 1 phiếu quá hạn.

**Ngoài phạm vi:** đăng nhập, phân quyền, tiền phạt, gia hạn, đặt trước sách. Không làm, kể cả khi AI đề xuất.

> Đề cố ý để lại một số chỗ chưa rõ. Phát hiện và hỏi lại người ra đề là một phần của bài.
> Trong quá trình làm, người ra đề sẽ công bố **01 yêu cầu thay đổi**. Bạn phải xử lý nó qua flow của mình.

---

## 🤖 2. YÊU CẦU VỀ AGENTIC WORKFLOW & THƯ MỤC AI

> [!IMPORTANT]
> **YÊU CẦU BẮT BUỘC:** Không được bảo AI code ngay từ đầu. Bạn là **người điều phối**, điều khiển AI đi qua đủ các bước, mỗi bước chỉ đi tiếp khi qua cổng duyệt:

| Bước | Vai | Đầu ra | Cổng |
| --- | --- | --- | --- |
| 0. Dựng flow | Bạn + AI | Bộ luật, 5 vai, workflow, tệp tự nạp | Bạn duyệt |
| 1. RD | BA Agent | RD | Bạn duyệt |
| 2. BD | Architect Agent | BD | Bạn duyệt |
| 3. DD | Dev Agent | DD của entity | Bạn duyệt |
| 4. Code + UT | Dev Agent | Code, unit test | Test chạy xanh |
| 5. Code Review | Reviewer Agent | Code Review Report | APPROVE |
| 6. UT | QA Agent | UT + coverage | Đủ test, coverage đạt |
| 7. Nghiệm thu | Bạn | Commit | Bạn đồng ý |

Bước 3–7 lặp lại cho từng entity: **Sách → Thành viên → Phiếu mượn**.

Thư mục AI tự tổ chức, miễn là thể hiện được **đầu ra của bước trước là đầu vào của bước sau**. Ví dụ:

```text
ai/
├── README.md          # Cho NGƯỜI đọc: flow, cách dùng, điểm kiểm soát AI
├── 00_context/        # [QUAN TRỌNG NHẤT] Nguồn sự thật duy nhất: stack, luật cứng, điều cấm
├── 01_RD/
├── 02_BD/
├── 03_DD/             # mỗi entity một tệp
├── 04_review/         # mỗi entity một báo cáo
├── 05_UT/
├── roles/             # ba, architect, dev, reviewer, qa
├── workflows/         # thêm entity, xử lý thay đổi
├── skills/            # (tùy chọn)
└── logs/              # nhật ký, so sánh
```

### Tiêu chuẩn bắt buộc
* **Nối với công cụ:** tìm hiểu công cụ của bạn tự nạp tệp nào (`CLAUDE.md`, `AGENTS.md`, `.cursor/rules/`...). Tệp đó chỉ ngắn và **trỏ về** thư mục AI.
* **Phân vai & Review Gate:** mỗi vai một tệp, nêu rõ được làm / không được làm / đầu ra. **Reviewer bắt buộc trước QA**, không được sửa code, chạy ở phiên chat riêng với Dev.
* **Kiểm soát bằng công cụ:** ít nhất **2 luật được công cụ ép buộc**, không chỉ ghi bằng chữ. Ví dụ: Reviewer chỉ được cấp quyền đọc; permission hoặc hook chặn sửa file ngoài phạm vi.
* **Đóng gói Workflows / Skills:** việc lặp lại (thêm entity, review, xử lý thay đổi) phải thành workflow, command hoặc skill gọi lại được.
* **Vòng phản hồi ngược:** lỗi logic hoặc yêu cầu mới thì **không sửa ngầm trong code**. Sửa RD/BD/DD trước, duyệt, commit, rồi mới sửa code.
* **AI sai thì sửa flow:** sửa luật/vai/workflow để lỗi không lặp lại, ghi vào nhật ký. Chỉ nhắc AI trong chat thì không tính.
* **Unit Test:** mỗi luật BR và mỗi chức năng có test, tên test chứa mã (ví dụ `BR01_rejects_fourth_loan`). Coverage backend **≥ 80%**. "Hôm nay" phải thay được trong test.

---

## 📑 3. AGENT SPECIFICATION (NGUYÊN TẮC NỀN TẢNG)

1. **Rule Isolation (Cách ly quy tắc):** luật cứng nằm trong `00_context`. Mọi vai đọc luật trước khi làm.
2. **One File - One Purpose (Đơn nhiệm):** RD, BD, DD là các tệp riêng; không gộp.
3. **Evidence-Based (Dựa trên bằng chứng):** AI không tự đoán API hay cấu trúc dữ liệu. Code phải khớp BD và DD.
4. **Surgical Changes (Sửa đúng chỗ):** chỉ sửa file liên quan task; sửa ngoài phạm vi là lỗi review.
5. **Don't Trust, Verify (Không tin lời tự khai):** AI nói "test đã pass" chưa đủ. Phải chạy thật và xem kết quả.

---

## 📊 4. TIÊU CHÍ ĐÁNH GIÁ (100 ĐIỂM)

Bài được kiểm tự động, chấm bởi AI theo rubric dựa trên chat log, tài liệu và lịch sử commit. Người chấm chốt điểm sau buổi demo 15 phút.

### 4.1. Tư duy & cách hỏi AI (25 điểm), chấm qua chat log
| Nội dung | Điểm |
| --- | --- |
| Chia việc thành bước nhỏ, mỗi lần hỏi AI một mục tiêu rõ ràng | 5 |
| Cung cấp đúng ngữ cảnh: trỏ tới tệp/luật cần đọc thay vì dán lại hay để AI tự đoán | 5 |
| Dùng AI để dựng chính quy trình: hỏi về cơ chế công cụ, để AI đề xuất rồi phản biện, chọn lọc | 5 |
| Phản biện và kiểm chứng: phát hiện AI sai, yêu cầu bằng chứng, chạy test thật | 5 |
| Phát hiện chỗ mơ hồ trong đề và hỏi lại, không để AI tự bịa | 5 |

### 4.2. Kiểm soát AI & cổng duyệt (20 điểm)
| Nội dung | Điểm |
| --- | --- |
| Mỗi cổng duyệt có dấu vết trong nhật ký (ngày, kết quả, lý do) | 5 |
| Reviewer chạy phiên riêng, không sửa code, có yêu cầu sửa thật | 5 |
| Ít nhất 2 luật được công cụ ép buộc, có bằng chứng đã chặn | 5 |
| Mỗi lần AI sai dẫn tới sửa thư mục AI; tệp so sánh chỉ ra flow đã giúp gì | 5 |

### 4.3. Quy trình RD → BD → DD & thư mục AI (20 điểm)
| Nội dung | Điểm |
| --- | --- |
| Đủ RD, BD, DD, Code Review, UT; đúng thứ tự; tệp sau dựa trên tệp trước | 8 |
| 5 vai rõ ràng, giới hạn được phạm vi của AI | 4 |
| Luật kiểm chứng được (có ngưỡng, tên, đường dẫn cụ thể) | 4 |
| Tệp tự nạp ngắn, trỏ về thư mục AI; README đủ để người khác dùng flow | 4 |

### 4.4. Đóng gói & vòng phản hồi ngược (15 điểm)
| Nội dung | Điểm |
| --- | --- |
| Workflow thêm entity dùng cho cả 3 entity, không phải giải thích lại | 5 |
| Yêu cầu thay đổi xử lý qua flow: commit sửa RD/BD/DD đi trước commit sửa code | 6 |
| Có skill/command được gọi lại ít nhất 2 lần | 4 |

### 4.5. Sản phẩm & Unit Test (20 điểm)
| Nội dung | Điểm |
| --- | --- |
| Đủ chức năng, đúng 4 luật nghiệp vụ và yêu cầu thay đổi (kiểm khi demo) | 10 |
| Mỗi BR và chức năng có unit test, tên test chứa mã | 4 |
| Coverage backend ≥ 80% (người chấm chạy lại) | 3 |
| Giao diện dùng được đủ chức năng, hiển thị thông báo lỗi | 3 |

> [!WARNING]
> **Tổng điểm tối đa 50** nếu: lịch sử commit cho thấy code có trước RD/BD; nộp thiếu `.git` hoặc thiếu chat log; nhật ký không khớp chat log; hoặc sửa tay code mà không ghi nhật ký.
