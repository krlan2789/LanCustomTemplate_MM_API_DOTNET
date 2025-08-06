#!/bin/bash

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR" && pwd)"
STARTUP_PROJECT="$ROOT_DIR/WebAPI"

MODULES=(
  "User"
  "Credential"
  "Notification"
)


for MODULE in "${MODULES[@]}"; do
  CONTEXT="${MODULE}DatabaseContext"
  PROJECT_PATH="$ROOT_DIR/Sources/Modules/${MODULE}Module"

  echo "🔄 Updating $CONTEXT for $MODULE..."
  dotnet ef database update \
    --context "$CONTEXT" \
    --project "$PROJECT_PATH" \
    --startup-project "$STARTUP_PROJECT"
done

echo "✅ All module databases updated!"