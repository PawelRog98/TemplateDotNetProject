#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
migrator_project="$repo_root/src/TemplateDotNetProject.Migrator"

cd "$repo_root"

if [[ ! -f .env && -z "${SQL_CONN:-}" ]]; then
    echo "No .env found and SQL_CONN is not set." >&2
    echo "Copy .env.example to .env and configure SQL_CONN first." >&2
    exit 1
fi

clear

echo "Choose option to run:"
echo "1) Migration"
echo "2) Rollback number of migrations"
echo "3) Rollback all migrations"

read -rp "Choose option (1-3): " choice

status=0

case "$choice" in
    1)
        dotnet run --project "$migrator_project" -- migrate || status=$?
        ;;
    2)
        read -rp "Set quantity of migrations to rollback: " rollback_quantity
        if [[ ! "$rollback_quantity" =~ ^[1-9][0-9]*$ ]]; then
            echo "Error: enter a positive number." >&2
            exit 1
        fi
        dotnet run --project "$migrator_project" -- rollback "$rollback_quantity" || status=$?
        ;;
    3)
        dotnet run --project "$migrator_project" -- rollbackall || status=$?
        ;;
    *)
        echo "Error: invalid option." >&2
        exit 1
        ;;
esac

read -rp "Press Enter to exit..."
exit "$status"
