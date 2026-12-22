#!/usr/bin/env bash
# Быстрый запуск Property CRM API на Linux/macOS:  ./run.sh
set -e
cd "$(dirname "$0")"

echo "============================================"
echo "  Property CRM API"
echo "============================================"

if ! command -v dotnet >/dev/null 2>&1; then
    echo "[ОШИБКА] Не найден .NET SDK."
    echo "Установите .NET SDK 10: https://dotnet.microsoft.com/download"
    exit 1
fi

echo "Используется .NET SDK версии: $(dotnet --version)"
echo "Восстановление зависимостей..."
dotnet restore

echo
echo "База данных: SQLite (файл property_crm.db создастся автоматически)."
echo "Сервер запускается на http://localhost:5000"
echo "Postman: импортируйте postman/property-crm.postman_collection.json"
echo "         и postman/property-crm.postman_environment.json"
echo "OpenAPI-схема: http://localhost:5000/openapi/v1.json"
echo "Остановка сервера: Ctrl+C"
echo "============================================"
echo

exec dotnet run --no-launch-profile --urls http://localhost:5000
