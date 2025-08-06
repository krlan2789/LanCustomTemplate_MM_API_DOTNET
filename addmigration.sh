#!/bin/bash

set -e

if [ $# -lt 2 ]; then
  echo "Usage: ./addmigration.sh <ModuleName> <MigrationName>"
  exit 1
fi

MODULE_NAME=$1
MIGRATION_NAME=$2

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR" && pwd)"
PROJECT_PATH="$ROOT_DIR/Sources/Modules/${MODULE_NAME}Module"
OUTPUT_DIR="$PROJECT_PATH/Infrastructure/Persistence/Migrations"
STARTUP_PROJECT="$ROOT_DIR/WebAPI"
CONTEXT_NAME="${MODULE_NAME}DatabaseContext"

echo "📦 Generating migration '$MIGRATION_NAME' for context '$CONTEXT_NAME'..."

dotnet ef migrations add "$MIGRATION_NAME" \
  --context "$CONTEXT_NAME" \
  --project "$PROJECT_PATH" \
  --startup-project "$STARTUP_PROJECT" \
  --output-dir "$OUTPUT_DIR"

echo "✅ Migration added in $OUTPUT_DIR"