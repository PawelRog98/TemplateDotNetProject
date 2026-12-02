#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

PASS=$(grep '^SEED_ADMIN_PASSWORD=' .env | cut -d= -f2-)

TOKEN=$(curl -fsS -X POST http://localhost:8080/api/users/login \
-H 'Content-Type: application/json' \
-d "{\"email\":\"admin@example.com\",\"password\":\"$PASS\"}" \
| python3 -c 'import sys,json; print(json.load(sys.stdin)["data"]["accessToken"])')

echo "http://localhost:8080/hangfire?access_token=$TOKEN"
