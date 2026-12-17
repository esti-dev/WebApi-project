#!/bin/bash
# PreToolUse hook: before Claude edits, overwrites or deletes an EXISTING test file in WebApi.Tests,
# force a permission prompt so the user approves the change first.
# Creating a NEW test file is not blocked.

input=$(cat)
tool=$(echo "$input" | jq -r '.tool_name // empty')

ask() {
  jq -n --arg reason "$1" '{
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: "ask",
      permissionDecisionReason: $reason
    }
  }'
  exit 0
}

case "$tool" in
  Edit|Write|MultiEdit|NotebookEdit)
    file=$(echo "$input" | jq -r '.tool_input.file_path // .tool_input.notebook_path // empty')
    normalized=$(echo "$file" | tr '\\' '/' | tr '[:upper:]' '[:lower:]')

    # Only .cs source files inside WebApi.Tests (not build output)
    [[ "$normalized" == *webapi.tests/* && "$normalized" == *.cs ]] || exit 0
    [[ "$normalized" == */bin/* || "$normalized" == */obj/* ]] && exit 0

    # A new test file is allowed without asking
    path="$file"
    [[ "$normalized" == /* || "$normalized" =~ ^[a-z]: ]] || path="$CLAUDE_PROJECT_DIR/$file"
    [ -e "$path" ] || exit 0

    action="edit"
    [ "$tool" = "Write" ] && action="overwrite"
    ask "Claude wants to $action an existing test file: $(basename "$file"). Read Claude's explanation of the change before you approve."
    ;;

  Bash|PowerShell)
    command=$(echo "$input" | jq -r '.tool_input.command // empty')
    if echo "$command" | grep -qi 'webapi\.tests' &&
       echo "$command" | grep -Eqi '(^|[^[:alnum:]-])(rm|del|erase|mv|move|ren|rename|cp|copy|truncate|Remove-Item|Move-Item|Rename-Item|Copy-Item|Set-Content|Add-Content|Clear-Content|Out-File)([^[:alnum:]-]|$)|sed[[:space:]]+-i|>'; then
      ask "Claude wants to run a command that may change, move or delete files in WebApi.Tests. Read Claude's explanation of the change before you approve."
    fi
    ;;
esac

exit 0
