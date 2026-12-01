#!/usr/bin/env bash
# speckit-lite installer — copies templates + commands into a project and
# registers the commands for one or more coding agents.
#
#   ./install.sh [TARGET_DIR] [--agent claude,codex,cursor,gemini,copilot,generic|all] [--force]
#
# Defaults: TARGET_DIR=. , --agent claude
set -euo pipefail

KIT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TARGET="."
AGENTS="claude"
FORCE=false
COMMANDS=(init spec plan tasks build check)

usage() {
  sed -n '2,8p' "$0" | sed 's/^# \{0,1\}//'
  exit "${1:-0}"
}

while [ $# -gt 0 ]; do
  case "$1" in
    --agent|-a) [ $# -ge 2 ] || usage 1; AGENTS="$2"; shift ;;
    --agent=*)  AGENTS="${1#*=}" ;;
    --force|-f) FORCE=true ;;
    --help|-h)  usage 0 ;;
    -*)         echo "Unknown option: $1" >&2; usage 1 ;;
    *)          TARGET="$1" ;;
  esac
  shift
done

[ "$AGENTS" = "all" ] && AGENTS="claude,codex,cursor,gemini,copilot"
mkdir -p "$TARGET"
TARGET="$(cd "$TARGET" && pwd)"

# --- helpers ---------------------------------------------------------------

# write_file <dest> ; content on stdin. Skips existing files unless --force.
write_file() {
  local dest="$1"
  if [ -e "$dest" ] && [ "$FORCE" != true ]; then
    echo "  skip  ${dest#"$TARGET"/} (exists, use --force)"
    cat >/dev/null
    return
  fi
  mkdir -p "$(dirname "$dest")"
  cat >"$dest"
  echo "  write ${dest#"$TARGET"/}"
}

# description from frontmatter
desc_of() { sed -n 's/^description:[[:space:]]*//p' "$1" | head -1; }

# body without frontmatter
body_of() { awk 'BEGIN{n=0} /^---[[:space:]]*$/ && n<2 {n++; next} n>=2 {print}' "$1"; }

# --- core files (every install) -------------------------------------------

echo "Installing speckit-lite into $TARGET"
for t in "$KIT_DIR"/templates/*.md; do
  write_file "$TARGET/.lite/templates/$(basename "$t")" <"$t"
done
for c in "${COMMANDS[@]}"; do
  write_file "$TARGET/.lite/commands/lite-$c.md" <"$KIT_DIR/commands/$c.md"
done
mkdir -p "$TARGET/specs"

# --- per-agent registration -----------------------------------------------

install_skills() {   # <skills_dir>
  local dir="$1" c src
  for c in "${COMMANDS[@]}"; do
    src="$KIT_DIR/commands/$c.md"
    {
      printf -- '---\nname: lite-%s\ndescription: %s\n---\n' "$c" "$(desc_of "$src")"
      body_of "$src"
    } | write_file "$TARGET/$dir/lite-$c/SKILL.md"
  done
}

install_gemini() {
  local c src d
  for c in "${COMMANDS[@]}"; do
    src="$KIT_DIR/commands/$c.md"
    d="$(desc_of "$src" | sed 's/\\/\\\\/g; s/"/\\"/g')"
    {
      printf 'description = "%s"\n' "$d"
      printf "prompt = '''\n"
      body_of "$src" | sed 's/\$ARGUMENTS/{{args}}/g'
      printf "'''\n"
    } | write_file "$TARGET/.gemini/commands/lite-$c.toml"
  done
}

install_generic() {
  local marker="<!-- speckit-lite:commands -->"
  local f="$TARGET/AGENTS.md"
  if [ -f "$f" ] && grep -qF "$marker" "$f"; then
    echo "  skip  AGENTS.md (command index already present)"
    return
  fi
  {
    [ -s "$f" ] && echo
    echo "$marker"
    echo "## speckit-lite commands"
    echo
    echo "When the user types \`/lite-<name> <text>\` (or asks to run lite <name>), read"
    echo "\`.lite/commands/lite-<name>.md\` and follow it, treating <text> as \$ARGUMENTS."
    echo "Available: ${COMMANDS[*]/#/lite-}"
  } >>"$f"
  echo "  write AGENTS.md (command index)"
}

IFS=',' read -r -a AGENT_LIST <<<"$AGENTS"
for a in "${AGENT_LIST[@]}"; do
  echo "[$a]"
  case "$a" in
    claude)  install_skills ".claude/skills" ;;
    codex)   install_skills ".agents/skills" ;;
    cursor)  install_skills ".cursor/skills" ;;
    gemini)  install_gemini ;;
    copilot) install_skills ".github/skills" ;;
    generic) install_generic ;;
    *) echo "  unknown agent '$a' (use claude,codex,cursor,gemini,copilot,generic)" >&2; exit 1 ;;
  esac
done

cat <<EOF

Done. In your agent, run in order:
  /lite-init   <app name + principles, or leave empty for defaults>
  /lite-spec   <describe the app idea>
  /lite-plan   <tech preferences, or "you choose">
  /lite-tasks
  /lite-build  (one phase per run; "all" to run everything)
  /lite-check  (optional, read-only, any time)
EOF
