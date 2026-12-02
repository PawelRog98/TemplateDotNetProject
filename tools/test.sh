#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

echo "==> Backend build"
dotnet build TemplateDotNetProject.slnx -v minimal

echo "==> Backend tests"
dotnet test TemplateDotNetProject.slnx --no-build -v minimal

echo "==> Frontend install"
(cd src/TemplateDotNetProject.Web && npm ci)

echo "==> Frontend build"
(cd src/TemplateDotNetProject.Web && npm run build)

echo "==> Frontend lint"
(cd src/TemplateDotNetProject.Web && npm run lint)

echo "All checks passed."
