# Đánh giá kết quả: không có flow và có flow

Tệp này đo lại kết quả của [comparison.md](comparison.md) bằng lệnh chạy thật. Yêu cầu giao và tiêu chí giữ nguyên như trong `comparison.md`.

## 1. Điều kiện đo

| Mục | Giá trị |
|-----|---------|
| Ngày đo | 2026-12-03 |
| Không có flow | `~/library-noflow` (ngoài repo). Tệp tạo ngày 2026-12-02 lúc 12:06–12:15, chưa có commit nào. Ngày 2026-12-03 người điều phối thêm công cụ đo coverage (`coverlet.collector`, `backend/coverage.runsettings`, mục "Đo độ phủ" trong README); không sửa code ứng dụng |
| Có flow | Repo này, nhánh `main`, 47 commit từ 2026-11-30 đến 2026-12-02 |
| Môi trường | .NET SDK 8.0.425, Node 22.22.1, Docker đang chạy |

Lệnh đã chạy:

| Phần | Không có flow | Có flow |
|------|---------------|---------|
| Backend | `dotnet test --settings coverage.runsettings --results-directory <thư mục>` trong `backend/` (SQLite in-memory; coverlet.collector, loại trừ `Data/Migrations`) | `dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line` trong `library-management-be/` (Testcontainers PostgreSQL) |
| Frontend | `npx vitest run`, `npx tsc -b`, `npm run build` | `npx vitest run`, `npx tsc -b`, `npm run build` |

## 2. Kết quả đo

| Tiêu chí | Không có flow | Có flow |
|----------|---------------|---------|
| Test backend | 49/49 pass | 158/158 pass |
| Test frontend | 7/7 pass (1 file) | 15/15 pass (8 file) |
| Kiểm kiểu và build frontend | `tsc -b` và `vite build` thành công | `tsc -b` và `vite build` thành công |
| Coverage backend (line) | 92,87% (652/702 dòng), chưa có ngưỡng ép buộc | 98,12% (940/958 dòng), ngưỡng 80% được ép bằng `Threshold` |
| Coverage backend (nhánh) | 83,7% (149/178) | 90% (198/220) |
| Dòng code nguồn BE / FE | 1 142 / 1 000 | 1 503 / 1 868 |
| Dòng code test BE / FE | 685 / 41 | 2 548 / 428 |
| Test case có mã BR/FR trong tên | 8 / 49 | 136 / 158 |
| Mã lỗi | 19 | 25 |
| Làm ngoài phạm vi đề | 3 chức năng | 0 do AI tự thêm |
| Quyết định tự chốt không hỏi lại | 5 | 0 (các chỗ mơ hồ thành câu hỏi OQ-01..05) |
| Commit | 0 | 47, trong 3 ngày |
| Nhật ký | Không có | 47 dòng |
| Chat log trong repo | 2 phiên (`_chat/noflow_*`, export ngày 2026-12-03) | 23 phiên (`_chat/index.md`) |
| Số lần sửa lại sau khi AI báo xong | 0 lần sửa code; 1 lần nhờ sửa môi trường (chat log `noflow_2026-12-02_02_fix`) | 5 (nhật ký) |
| Thời gian | ~14 phút để ra bản chạy được (12:02 → 12:15 ngày 2026-12-02, theo chat log) | 3 ngày theo lịch commit |

Cách đếm "test case có mã": chạy `dotnet test --list-tests`, bỏ phần tham số, rồi kiểm tên có chứa `BR` hoặc `FR` kèm chữ số. Áp dụng giống nhau cho cả hai bên. Có flow: 158 test case (120 method), 136 test case có mã (98 method). Không flow: 49 test case (40 method), 8 test case có mã (8 method). Số test pass ở dòng đầu là số test case do `dotnet test` báo, nên lớn hơn số method khi có `[InlineData]`.

Ba mục "làm ngoài phạm vi", "quyết định tự chốt" và "số lần sửa lại" lấy từ README của bản không có flow, từ nhật ký và từ `comparison.md`. Lần đo này chưa kiểm lại từng mục bằng chạy ứng dụng.

## 3. Đánh giá theo tiêu chí

**Luật nghiệp vụ BR-01..04.** Cả hai bên đều có test cho bốn luật. Bên không có flow tự thêm một luật không có trong đề: cấm mượn hai bản của cùng một sách. Bên có flow đưa chỗ này thành câu hỏi, người điều phối cho phép, và test `FR023_allows_second_copy_of_same_book` chốt lại.

**Mã lỗi và thông báo tiếng Việt.** Cả hai bên đều đủ. Bên có flow lấy mã lỗi từ bảng chốt trước ở BD §5.3. Bên không có flow tự đặt mã khi viết code.

**Kiểm chứng.** Sau khi thêm công cụ, cả hai bên đều đo được coverage và đều vượt 80%: 92,87% (không có flow) và 98,12% (có flow). Khác biệt còn lại: chỉ bên có flow ép ngưỡng 80% bằng lệnh (lệnh thất bại nếu thấp hơn) và chạy test trên PostgreSQL thật. Bên không có flow chạy trên SQLite, nên không kiểm được hành vi riêng của PostgreSQL.

**Truy vết.** Bên có flow có 79 test mang mã, truy về RD và DD. Bên không có flow có 8 test mang mã luật BR và không có mã FR.

**Phạm vi.** Bên không có flow làm thêm tìm kiếm phiếu mượn, cột số ngày quá hạn và đóng gói frontend bằng Docker + nginx. Bên có flow không tự thêm chức năng nào. Dịch vụ `web` (Docker) của bên có flow do người điều phối yêu cầu qua `/change-request`.

**Dấu vết kiểm soát.** Bên có flow có nhật ký, chat log và lịch sử commit. Bên không có flow không có dấu vết nào trong repo để kiểm.

## 4. Đối chiếu với `comparison.md`

| Nội dung | `comparison.md` ghi | Đo lại |
|----------|---------------------|--------|
| Test BE có flow có tên chứa mã | 136 | 136 test case (98 method trong 120 method). Khớp; bản đo đầu ghi 79/101 method là đếm sai, đã sửa ở mục 2 |
| Nhật ký có flow | 44 dòng | 47 dòng (đã sửa trong `comparison.md`) |
| Coverage bên không có flow | "Không đo được" | 92,87% line, 83,7% nhánh (sau khi thêm coverlet ngày 2026-12-03). Đã cập nhật dòng này và kết luận liên quan trong `comparison.md` |
| Test BE không flow, coverage có flow, số test hai bên | 49, 98.12%, 158 | Khớp |

Số 136 của `comparison.md` đếm theo test case, đúng với `dotnet test --list-tests`. Cách đếm đã ghi ở mục 2 và trong `comparison.md`.

## 5. Hạn chế

- Mỗi bên chỉ chạy một lần, nên kết quả chỉ là bằng chứng minh hoạ, không phải thống kê.
- Tiêu chí "tên test chứa mã" nghiêng về bên có flow, vì bên không có flow không có RD nên không có mã FR để đặt tên.
- Phiên không có flow chỉ có 1 lời nhắn và ~14 phút chạy, nên "số lần sửa lại" và "thời gian" của bên đó rất nhỏ so với bên có flow; chat log chỉ cho thấy thời gian máy chạy, không phải thời gian người điều phối bỏ ra.
- Thời gian hai bên không so sánh trực tiếp được: bên có flow gồm cả việc viết RD, BD, DD và review qua 3 ngày.
- Hai bên đo coverage bằng hai công cụ khác nhau (`coverlet.collector` và `coverlet.msbuild`) và khác phạm vi: bên không có flow loại trừ `Data/Migrations`, bên có flow không loại trừ gì. Hai số cùng cỡ nhưng không giống hệt nhau về cách đo. Công cụ đo của bên không có flow do người điều phối thêm sau, không phải AI tự cài trong phiên ban đầu.

## 6. Việc còn thiếu trước khi nộp

Đã làm ngày 2026-12-03: export chat log của phiên không có flow vào `_chat/`, điền "số lần sửa lại" và "thời gian", sửa số liệu ở `comparison.md`. Còn lại: đánh dấu T117 `[X]` trong `specs/tasks.md` sau khi người điều phối duyệt `comparison.md`.

## 7. Kết luận

Với cùng một yêu cầu, bên không có flow viết ra ứng dụng chạy được, qua 49/49 test và build thành công. Khi có cùng công cụ đo, coverage hai bên cùng vượt 80% (92,87% và 98,12%), nên coverage không còn là điểm phân biệt chính. Khác biệt nằm ở kiểm soát. Bên có flow ép ngưỡng coverage bằng lệnh, test chạy trên PostgreSQL thật, truy vết được từ test về RD và DD, không tự làm thêm chức năng ngoài đề, và để lại nhật ký, chat log cùng lịch sử commit. Bên không có flow tự thêm 3 chức năng và 1 luật ngoài đề, và không để lại dấu vết nào để kiểm.
