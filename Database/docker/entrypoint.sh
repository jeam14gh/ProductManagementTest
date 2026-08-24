#!/bin/bash
set -e

SQLCMD="/opt/mssql-tools18/bin/sqlcmd"
SQL_SCRIPT="/docker-entrypoint-initdb.d/01_CreateDatabase.sql"
INIT_MARKER="/var/opt/mssql/.database-initialized"

# Start SQL Server in the background. The official image includes sqlcmd 18
# in /opt/mssql-tools18/bin on current SQL Server 2022 images.
/opt/mssql/bin/sqlservr &
SQLSERVER_PID=$!

cleanup() {
    kill "$SQLSERVER_PID" 2>/dev/null || true
}
trap cleanup SIGTERM SIGINT

echo "Waiting for SQL Server to accept connections..."
until "$SQLCMD" -C -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -Q "SELECT 1" >/dev/null 2>&1; do
    sleep 2
done

echo "SQL Server is ready. Initializing database..."
"$SQLCMD" -C -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -i "$SQL_SCRIPT"

touch "$INIT_MARKER"
echo "Database initialization completed successfully."

wait "$SQLSERVER_PID"
