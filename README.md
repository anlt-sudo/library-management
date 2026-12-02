# Thư viện Sách Mini

Ứng dụng web quản lý thư viện nhỏ: sách, thành viên, phiếu mượn/trả và theo dõi phiếu quá hạn. Backend .NET 8 + PostgreSQL, frontend React + TypeScript.

Tài liệu thiết kế nằm trong [`specs/`](specs/): yêu cầu ([product.md](specs/product.md)), thiết kế ([architecture.md](specs/architecture.md)), DD từng entity ([dd/](specs/dd/)). Cách làm việc với AI: [specs/README.md](specs/README.md).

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

**Coverage backend** (lệnh thất bại nếu line coverage < 80%):

```bash
cd library-management-be
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line
dotnet tool restore
dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary"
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
