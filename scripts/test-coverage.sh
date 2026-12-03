#!/usr/bin/env bash
# Chạy test backend (kèm coverage, ngưỡng line 80%) và frontend, in tổng coverage ra terminal.
# Toàn bộ output cũng được ghi vào test-output.txt ở thư mục gốc repo.
# Cần Docker đang chạy (Testcontainers), .NET 8 SDK và Node 20+.
set -euo pipefail
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$DOTNET_ROOT/tools:$HOME/.dotnet/tools:$PATH"

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OUT="$ROOT/test-output.txt"
exec > >(tee "$OUT") 2>&1

echo "== Backend: dotnet test + coverage (ngưỡng line 80%) =="
cd "$ROOT/library-management-be"
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:Threshold=80 /p:ThresholdType=line
dotnet tool restore >/dev/null
dotnet reportgenerator -reports:tests/Library.Tests/coverage.cobertura.xml \
  -targetdir:../specs/ut/coverage "-reporttypes:Html;TextSummary" >/dev/null
echo
echo "== Tổng coverage backend (ReportGenerator) =="
grep -E "Line coverage|Branch coverage|Method coverage" ../specs/ut/coverage/Summary.txt

echo
echo "== Frontend: npm test =="
cd "$ROOT/library-management-fe"
[ -d node_modules ] || npm install
npm test
