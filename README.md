# Thư viện Sách Mini

Ứng dụng web quản lý thư viện nhỏ: sách, thành viên, phiếu mượn/trả và theo dõi phiếu quá hạn. Backend .NET 8 + PostgreSQL, frontend React + TypeScript.

Tài liệu thiết kế nằm trong [`specs/`](specs/): yêu cầu ([product.md](specs/product.md)), thiết kế ([architecture.md](specs/architecture.md)), DD từng entity ([dd/](specs/dd/)). Cách làm việc với AI: [specs/README.md](specs/README.md).

## Lệnh nhanh

Chạy từ thư mục gốc repo. Chi tiết và lưu ý từng lệnh ở các mục bên dưới.

| Việc | Lệnh |
|------|------|
| **Cài** | `cp .env.example .env` (tuỳ chọn) rồi `docker compose up -d --build`. Muốn chạy test hoặc sửa code: `cd library-management-fe && npm install` và `cd library-management-be && dotnet tool restore` |
| **Xoá dữ liệu và nạp seed** | `docker compose down -v && docker compose up -d --build` (xoá volume; backend tự nạp seed khi bảng trống) |
| **Chạy app** | `docker compose up -d --build`, mở http://localhost:8080 (API http://localhost:5080) |
| **Chạy test kèm coverage** | `./scripts/test-coverage.sh` (backend + frontend; in tổng coverage ra terminal, ghi `test-output.txt`) |

## Yêu cầu

| Công cụ | Phiên bản | Dùng để |
|---------|-----------|---------|
| Docker (có Docker Compose) | bản mới | Chạy cả app (PostgreSQL, backend, frontend); test backend (Testcontainers) |
| Node.js | 20 LTS trở lên | Chỉ khi chạy frontend bằng `npm run dev` hoặc chạy test frontend |
| .NET SDK | 8.0 | Chỉ khi chạy backend bằng `dotnet run` hoặc chạy test backend |

## Cài và chạy

```bash
git clone <repo> library-management && cd library-management
cp .env.example .env            # tuỳ chọn: đổi mật khẩu, cổng, múi giờ
```

Chạy cả app bằng Docker Compose (chỉ cần Docker):

```bash
docker compose up -d --build    # db ở localhost:5432, api ở http://localhost:5080, web ở http://localhost:8080
docker compose ps               # library-db: healthy, library-api và library-web: running
curl http://localhost:8080/api/health
# {"success":true,"data":{"status":"ok"},"error":null}
```

Mở http://localhost:8080. Có 3 màn hình: **Sách**, **Thành viên**, **Phiếu mượn**.

Lần khởi động đầu, backend tự tạo bảng và dữ liệu mẫu: khoảng 10 sách, 6 thành viên, phiếu ở cả 3 trạng thái (có phiếu quá hạn).

### Khi sửa code frontend

Chạy Vite dev server (terminal khác). Cổng 5173 không trùng container `web` (8080), nên chạy song song được:

```bash
cd library-management-fe
npm install
npm run dev                     # http://localhost:5173 (proxy /api → :5080)
```

Sau khi sửa, muốn chạy lại bằng compose thì dùng `docker compose up -d --build web`.

### Khi sửa code backend

Chạy backend bằng `dotnet` thay cho container `api`. Cả hai dùng cổng 5080, nên chỉ chạy một trong hai:

```bash
docker compose up -d db         # chỉ PostgreSQL
docker compose stop api         # nếu api đang chạy
cd library-management-be
dotnet run --project src/Library.Api
```

Sau khi sửa, muốn chạy lại bằng compose thì dùng `docker compose up -d --build api`.

## Chạy test

**Backend** (cần Docker đang chạy; Testcontainers tự bật một PostgreSQL riêng, không đụng DB dev):

```bash
cd library-management-be
dotnet test                     # chạy nhanh
dotnet format --verify-no-changes
```

**Coverage backend** (lệnh thất bại nếu line coverage < 80%). Cuối lệnh `dotnet test` coverlet in bảng `Total` ra terminal; lệnh `grep` cuối in thêm tổng từ ReportGenerator:

```bash
cd library-management-be
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line
dotnet tool restore
dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"
grep -E "Line coverage|Branch coverage|Method coverage" ../specs/ut/coverage/Summary.txt
```

Kết quả mẫu (2026-12-03): `Passed: 158, Failed: 0`; coverlet `Total | 98.12% | 90% | 100%` (line, branch, method). ReportGenerator đếm cả tệp sinh tự động nên ra số hơi thấp hơn (line 97%, branch 88.2%); số chính thức để ép ngưỡng 80% là của coverlet.

Chạy cả backend và frontend một lần, in tổng ra terminal và ghi `test-output.txt` ở thư mục gốc:

```bash
./scripts/test-coverage.sh
```

Báo cáo HTML: [`specs/ut/coverage/index.html`](specs/ut/coverage/index.html). Ma trận kịch bản ↔ test của từng entity: [`specs/ut/`](specs/ut/).

**Frontend**:

```bash
cd library-management-fe
npm test                        # Vitest
npm run lint                    # oxlint
npm run build                   # kiểm kiểu + build
```

## Xoá dữ liệu

```bash
docker compose down -v          # dừng container và xoá volume dữ liệu
docker compose up -d --build    # chạy lại: DB trống nên dữ liệu mẫu được tạo lại
```

Dữ liệu mẫu tính ngày lùi từ hôm nay, nên sau khi tạo lại vẫn luôn có phiếu quá hạn.

**Sau khi cập nhật code có đổi cấu trúc bảng** (ví dụ cột năm xuất bản của sách, thêm ngày 2026-12-09) cũng phải chạy hai lệnh trên. App tạo bảng bằng `EnsureCreated`, không tự thêm cột vào DB cũ; không tạo lại thì API lỗi khi đọc sách.

## Cấu hình

Các biến trong `.env` (mẫu ở [`.env.example`](.env.example)):

| Biến | Mặc định | Ý nghĩa |
|------|----------|---------|
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | `library`, `library`, `library_dev` | Database của container `db` |
| `POSTGRES_PORT` | `5432` | Cổng PostgreSQL mở ra máy |
| `API_PORT` | `5080` | Cổng backend mở ra máy |
| `WEB_PORT` | `8080` | Cổng frontend (container `web`) mở ra máy |
| `TZ` | `Asia/Ho_Chi_Minh` | Múi giờ backend dùng để tính "hôm nay" |

Frontend đọc địa chỉ API từ `VITE_API_BASE_URL` (mặc định `/api`).
