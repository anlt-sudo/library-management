#!/usr/bin/env bash
# PreToolUse hook (Edit|Write): chặn ghi code/test của một entity khi
# specs/dd/<entity>.md chưa có dòng "**Status**: Approved".
# Luật: principles.md #1, #3. Thoát mã 2 = chặn, thông báo gửi về cho AI.
set -euo pipefail

input="$(cat)"
file="$(printf '%s' "$input" | jq -r '.tool_input.file_path // empty')"
[ -n "$file" ] || exit 0

root="${CLAUDE_PROJECT_DIR:-$(pwd)}"
rel="${file#"$root"/}"

# Chỉ xét code/test riêng của entity: Controllers, Services, Repositories, Dtos (BE),
# tests/Library.Tests/{Books,Members,Loans} và src/features/{books,members,loans} (FE).
case "$rel" in
  library-management-be/src/Library.Api/Controllers/*|\
  library-management-be/src/Library.Api/Services/*|\
  library-management-be/src/Library.Api/Repositories/*|\
  library-management-be/src/Library.Api/Dtos/*|\
  library-management-be/tests/Library.Tests/Books/*|\
  library-management-be/tests/Library.Tests/Members/*|\
  library-management-be/tests/Library.Tests/Loans/*|\
  library-management-fe/src/features/*) ;;
  *) exit 0 ;;
esac

# Phần dùng chung (nền, Common, sinh mã) không thuộc entity nào.
case "$rel" in
  */Dtos/Common/*|*/Interfaces/IBase*|*/BaseRepository.cs|*/CodeGenerator*|*/HealthController.cs) exit 0 ;;
esac

lower="$(printf '%s' "$rel" | tr '[:upper:]' '[:lower:]')"
entity=""
case "$lower" in
  *book*)   entity="book" ;;
  *member*) entity="member" ;;
  *loan*)   entity="loan" ;;
esac
[ -n "$entity" ] || exit 0

dd="$root/specs/dd/$entity.md"
if [ -f "$dd" ] && grep -qE '^\*\*Status\*\*: *Approved' "$dd"; then
  exit 0
fi

echo "CHẶN: không được ghi '$rel' — specs/dd/$entity.md chưa có '**Status**: Approved'." >&2
echo "Viết DD (specs/dd/$entity.md), để người điều phối duyệt và đổi Status thành Approved trước khi code (principles.md #1)." >&2
exit 2
