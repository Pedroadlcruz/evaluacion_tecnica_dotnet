#!/bin/bash

PASSWORD="${SA_PASSWORD:-$DB_PASSWORD}"
if [ -z "$PASSWORD" ]; then
  echo "ERROR: set SA_PASSWORD or DB_PASSWORD environment variable before running this script."
  exit 1
fi

# 1. Start SQL Server Container (Azure SQL Edge for Mac M1/M2/M3 compatibility)
echo "Starting SQL Server (Azure SQL Edge) Docker container..."
docker rm -f sql_server_eval 2>/dev/null
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=${PASSWORD}" \
   -p 1433:1433 --name sql_server_eval --hostname sql_server_eval \
   -d mcr.microsoft.com/azure-sql-edge:latest

echo "Waiting for SQL Server to start (30 seconds)..."
sleep 30

# 2. Execute SQL scripts using a separate tools container
# We use host.docker.internal to connect to the mapped port on the host
echo "Executing tables.sql..."
docker run --rm -v "$(pwd)/SQL":/tmp/sql mcr.microsoft.com/mssql-tools /opt/mssql-tools/bin/sqlcmd \
   -S host.docker.internal -U sa -P "${PASSWORD}" -i /tmp/sql/tables.sql

echo "Executing inserts.sql..."
docker run --rm -v "$(pwd)/SQL":/tmp/sql mcr.microsoft.com/mssql-tools /opt/mssql-tools/bin/sqlcmd \
   -S host.docker.internal -U sa -P "${PASSWORD}" -i /tmp/sql/inserts.sql

echo "Database setup complete!"
