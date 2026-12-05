#!/bin/sh
set -eu

cd "$(dirname "$0")"

if [ -f .env ]; then
    echo ".env already exists; nothing changed" >&2
    exit 1
fi

cp .env.example .env
chmod 600 .env

for key in POSTGRES_PASSWORD KEYCLOAK_ADMIN_PASSWORD KEYCLOAK_API_CLIENT_SECRET VISANION_ADMIN_PASSWORD STORAGE_ACCESS_KEY STORAGE_SECRET_KEY; do
    value=$(openssl rand -hex 24)
    sed -i "s/^${key}=\$/${key}=${value}/" .env
done

echo "deploy/.env created with generated secrets; now fill in the hosts, SMTP and AI keys"
