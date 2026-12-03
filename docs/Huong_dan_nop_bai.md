# Hướng dẫn nộp bài

Tài liệu này liệt kê từng việc cần làm trước khi nộp, lệnh cụ thể và nơi kiểm tra. Đề gốc: [Bài_tập_sử_dụng_AI.md](Bài_tập_sử_dụng_AI.md). Mục tiêu: người chấm chạy lại được mọi thứ từ repo và thấy đủ bằng chứng.

> Đường dẫn trong tài liệu tính từ thư mục gốc repo `library-management/`, trừ khi có ghi khác.

## 1. Checklist nhanh

| # | Yêu cầu | Nằm ở đâu | Kiểm tra bằng |
|---|---------|-----------|---------------|
| 1 | `README.md` có đủ lệnh: cài, xoá dữ liệu và nạp seed, chạy app, chạy test kèm coverage | [README.md](../README.md) | Đọc mục "Lệnh nhanh", "Chạy test", "Xoá dữ liệu" |
| 2 | Chat log của mọi phiên, kể cả subagent | [_chat/](../_chat/) | Mục 5 bên dưới |
| 3 | Tệp so sánh "không có flow" và "có flow" | [specs/logs/comparison.md](../specs/logs/comparison.md) | Mở tệp, không còn ô trống |
| 4 | Nhật ký: mọi cổng duyệt, mọi lần AI sai, mọi thay đổi yêu cầu | [specs/logs/journal.md](../specs/logs/journal.md) | Mục 6 bên dưới |
| 5 | Nén zip, giữ nguyên `.git` | Thư mục gốc repo | Mục 2 bên dưới |
| 6 | Commit ít nhất một lần mỗi ngày, không squash | `git log` | Mục 7 bên dưới |
| 7 | `test-output.txt` kèm theo bài nộp | `test-output.txt` ở thư mục gốc | Mục 4 bên dưới |
| 8 | Video nghiệm thu trong 24 giờ sau khi nhận hướng dẫn | Mục 9 | Làm đúng thứ tự |

## 2. Đóng gói zip

Trước khi đóng gói, bảo đảm không còn thay đổi chưa commit:

```bash
cd /Users/anlt/du3-ai/library-management
git status                      # phải hiện "nothing to commit, working tree clean"
```

Nén từ thư mục gốc repo, bỏ thư mục sinh ra khi build. Không loại `.git`:

```bash
zip -r "$HOME/library-management-nop-bai.zip" . \
  -x "*/node_modules/*" "*/bin/*" "*/obj/*" "*/target/*"
unzip -l "$HOME/library-management-nop-bai.zip" | grep "\.git/HEAD"   # phải có dòng này
```

Nếu dòng `grep` không in ra gì, zip thiếu `.git`: nộp lại là bị giới hạn điểm.

## 3. Cài, nạp seed, chạy app, xoá dữ liệu

Chỉ cần Docker (chi tiết cấu hình trong [README.md](../README.md)):

```bash
cp .env.example .env                    # tuỳ chọn
docker compose up -d --build            # db, api (5080), web (8080)
curl http://localhost:8080/api/health   # {"success":true,"data":{"status":"ok"},"error":null}
```

Mở http://localhost:8080 để dùng app.

**Nạp seed.** Backend tự tạo dữ liệu mẫu khi bảng còn trống (sách, thành viên, phiếu ở cả 3 trạng thái, có phiếu quá hạn). Không có lệnh seed riêng. Để nạp lại từ đầu:

```bash
docker compose down -v && docker compose up -d --build
```

**Xoá dữ liệu:** `docker compose down -v`.

**Chạy khi sửa code** (tuỳ chọn, xem README):

```bash
docker compose up -d db                              # chỉ PostgreSQL
cd library-management-be && dotnet run --project src/Library.Api   # API ở 5080
cd library-management-fe && npm install && npm run dev             # UI ở 5173
```

## 4. Chạy test kèm coverage

**Một lệnh** (backend + frontend; in tổng coverage ra terminal và ghi `test-output.txt` ở thư mục gốc; máy này cần `nvm use 22` trước):

```bash
./scripts/test-coverage.sh
```

**Backend riêng** (cần Docker đang chạy; Testcontainers tự bật PostgreSQL). Coverlet in bảng `Total` ra terminal ngay cuối lệnh `dotnet test`:

```bash
cd library-management-be
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line 2>&1 | tee ../test-output.txt
dotnet tool restore
dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"
grep -E "Line coverage|Branch coverage|Method coverage" ../specs/ut/coverage/Summary.txt | tee -a ../test-output.txt
```

Đạt khi: `Passed!` trong output, không có `FAILED`, và line coverage của `Library.Api` ≥ 80%. Kết quả chạy ngày 2026-12-03: 158/158 pass, coverlet `Total | 98.12% | 90% | 100%`; ReportGenerator line 97%, branch 88.2% (đếm cả tệp sinh tự động nên thấp hơn; số ép ngưỡng là của coverlet).

**Frontend** (tuỳ chọn cho bài nộp, nhưng nên chạy):

```bash
cd library-management-fe
npm test                        # Vitest
npm run lint                    # oxlint
npm run build                   # tsc -b && vite build
```

## 5. Chat log (mọi phiên, kể cả subagent)

Quy tắc trong [_chat/README.md](../_chat/README.md):

- Mỗi phiên là một thư mục con `_chat/<phiên>/` (vd. `2026-12-02_01_reviewer/`). Phiên "không flow" có tiền tố `noflow_`.
- `<phiên>/raw/` là bản chép nguyên byte từ `~/.claude/projects/` (`<id>.jsonl`, thư mục `tool-results/` và `subagents/`). Không sửa tay.
- `<phiên>/<phiên>.md` là bản đọc được, sinh bằng script. Không sửa tay.
- `index.md` là danh mục phiên ↔ tệp, để đối chiếu với nhật ký.

Các bước khi nộp:

```bash
# 1. Nếu có phiên mới: thêm vào dict SESSIONS trong _chat/export_chat.py
#    (xem danh sách phiên: ls ~/.claude/projects/-Users-anlt-du3-ai-library-management/*.jsonl)

# 2. Export lại: chép raw/ của từng phiên (kèm tool-results, subagents) và sinh tệp .md đọc được
python3 _chat/export_chat.py
```

Script đọc cả `~/.claude/projects/-Users-anlt-library-noflow/` (phiên "không flow", vào thư mục `_chat/noflow_*/`). Nếu script in ra `Phiên chưa phân loại (thêm vào SESSIONS): ...` thì phải thêm phiên đó vào `SESSIONS` rồi export lại. Không được bỏ qua. Phiên đang chạy chỉ được export đến lúc chạy script, nên chạy lại sau phiên cuối.

**Subagent.** Script tự export `<phiên>/subagents/*.jsonl` thành tệp `<tên phiên>_sub-<id>.md`. Ngày 2026-12-03 chạy `find ~/.claude/projects -type d -name subagents` không thấy thư mục nào (cả `-Users-anlt-du3-ai-library-management` và `-Users-anlt-library-noflow`), nên `_chat/index.md` ghi 0 transcript subagent. Phiên Reviewer là phiên riêng (`2026-12-02_01_reviewer`). Trước khi nộp, chạy lại lệnh `find` và `export_chat.py` để chắc chắn không có subagent mới.

## 6. Nhật ký

File: [specs/logs/journal.md](../specs/logs/journal.md). Mỗi dòng:

```
YYYY-MM-DD | Bước / Cổng | PASS / FAIL / CHANGE | Lý do | Commit
```

Ghi đủ ba loại:

- **Mọi cổng duyệt:** RD, BD, DD từng entity, Code + UT, Review, QA, nghiệm thu. Ghi cả kết quả và lý do.
- **Mọi lần AI sai:** dòng `FAIL` hoặc `CHANGE` kèm nguyên nhân, và sửa flow (luật, vai, workflow) để lỗi không lặp lại.
- **Mọi thay đổi yêu cầu:** dòng `CHANGE`, kèm tệp RD/BD/DD bị ảnh hưởng.

Nhật ký phải khớp với chat log. Mỗi sự kiện trong nhật ký phải tìm được phiên tương ứng trong `index.md`. Nếu nhật ký ghi một việc mà chat log không có, bài bị giới hạn điểm.

Sửa tay code mà không ghi nhật ký cũng bị giới hạn điểm. Mọi thay đổi code phải đi qua flow hoặc có dòng nhật ký.

## 7. Commit hằng ngày, không squash

Kiểm tra số ngày có commit:

```bash
git log --date=short --format='%ad' | sort -u     # mỗi ngày có commit một dòng; thiếu ngày nào là sai
```

Quy tắc:

- Mỗi ngày commit ít nhất một lần.
- Không squash, không `rebase -i`, không `commit --amend` trên commit đã tồn tại. Khi nộp lại, thêm commit mới, không viết lại lịch sử. Người chấm kiểm tra tính nối tiếp của lịch sử.
- RD, BD, DD được commit **trước** code. Kiểm tra:

```bash
git log --reverse --oneline -- specs/product.md specs/architecture.md specs/dd/
git log --reverse --oneline -- library-management-be library-management-fe | head -3
```

Commit RD/BD phải nằm trước commit code đầu tiên.

## 8. Các lỗi làm tổng điểm bị giới hạn 50

Kiểm từng mục trước khi zip:

- [ ] Code có trước khi RD và BD được duyệt và commit → sai.
- [ ] Thiếu `.git` trong zip → sai (mục 2).
- [ ] Thiếu chat log → sai (mục 5).
- [ ] Nhật ký không khớp chat log → sai (mục 6).
- [ ] Sửa tay code mà không ghi nhật ký → sai.
- [ ] Viết lại lịch sử commit khi nộp lại → sai (mục 7).

## 9. Video nghiệm thu

Quay một video liền mạch, trên đúng bản đã nộp, theo thứ tự:

1. Chạy `git log -1` và `git status` để chứng minh đúng bản đã nộp.
2. Chạy test kèm coverage (mục 4), để lộ tổng coverage trên terminal.
3. Nạp seed (mục 3).
4. Làm các kịch bản người ra đề gửi. *(Nội dung kịch bản chưa có trong repo; bổ sung khi nhận đề.)*
5. Mở test BR-03 và chỉ chỗ dùng clock giả:
   - Test: [library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs](../library-management-be/tests/Library.Tests/Loans/LoanServiceTests.cs), `BR03_FR021_rejects_when_member_has_overdue` (dòng 200).
   - Ngày cố định: `Today = new(2026, 12, 1)` (dòng 16).
   - Clock giả được gắn vào service và seed: `FakeClock.At(Today)` (dòng 535 và 561).
   - Định nghĩa clock giả: [library-management-be/tests/Library.Tests/TestSupport/FakeClock.cs](../library-management-be/tests/Library.Tests/TestSupport/FakeClock.cs), dùng `FakeTimeProvider`, đặt 12:00 UTC.
   - Production dùng đồng hồ thật: [library-management-be/src/Library.Api/Program.cs](../library-management-be/src/Library.Api/Program.cs) dòng 23, `TimeProvider.System`.
6. Trả lời 5 câu hỏi chung và 3 câu hỏi riêng. *(Nội dung câu hỏi chưa có trong repo; bổ sung khi nhận đề.)*

Nộp kèm `test-output.txt`.

## 10. Việc còn mở trước khi nộp

Kiểm ngày 2026-12-03:

- **T117**: `comparison.md` đã điền hết ô (số lần sửa lại, thời gian, số test, coverage bên không flow); người điều phối duyệt rồi tick `[X]` trong [tasks.md](../specs/tasks.md).
- **T118** (`/lite-check include code`) và **T119** (chạy lại checkpoint kèm dịch vụ `web`) chưa xong. Coverage đã chạy lại ngày 2026-12-03 (158/158, 98,12%).
- **T120**: đã export 25 tệp vào `_chat/`; phải chạy lại `python3 _chat/export_chat.py` sau phiên cuối.
- **Commit**: ngày 2026-12-03 chưa có commit nào (xem mục 7). Các thay đổi hôm nay (chuyển `specs/logs/chat/` → `_chat/`, README, `scripts/`, `comparison.md`, `journal.md`) đang chưa commit.
- **Nhật ký**: đã bổ sung dòng cho ngày 2026-12-03; cần xem lại khi có thay đổi tiếp theo.
