#!/usr/bin/env bash
# Creates the legacy database and runs every script in database/legacy in order.
# Used by the db-init service in docker-compose.yml. Every script is safe to re-run.
set -euo pipefail

SQLCMD=/opt/mssql-tools18/bin/sqlcmd
SERVER="${DB_SERVER:-sqlserver}"

for script in /scripts/legacy/*.sql; do
  echo "Running $(basename "$script")"
  if [[ "$(basename "$script")" == 00_* ]]; then
    database=master
  else
    database=RiversideGym
  fi
  "$SQLCMD" -S "$SERVER" -U sa -P "$MSSQL_SA_PASSWORD" -C -b -d "$database" -i "$script"
done

echo "Legacy database ready."
