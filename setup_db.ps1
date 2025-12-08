$password = if ($env:SA_PASSWORD) { $env:SA_PASSWORD } elseif ($env:DB_PASSWORD) { $env:DB_PASSWORD } else { $null }
if ([string]::IsNullOrWhiteSpace($password)) {
    Write-Error "Set SA_PASSWORD or DB_PASSWORD environment variable before running this script."
    exit 1
}

# 1. Start SQL Server Container
Write-Host "Starting SQL Server Docker container..."
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=$password" `
   -p 1433:1433 --name sql_server_eval --hostname sql_server_eval `
   -d mcr.microsoft.com/mssql/server:2022-latest

Write-Host "Waiting for SQL Server to start (30 seconds)..."
Start-Sleep -s 30

# 2. Copy SQL scripts to container
Write-Host "Copying SQL scripts..."
docker cp SQL/tables.sql sql_server_eval:/tmp/tables.sql
docker cp SQL/inserts.sql sql_server_eval:/tmp/inserts.sql

# 3. Execute SQL scripts
Write-Host "Executing tables.sql..."
docker exec -i sql_server_eval /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "$password" -i /tmp/tables.sql

Write-Host "Executing inserts.sql..."
docker exec -i sql_server_eval /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "$password" -i /tmp/inserts.sql

Write-Host "Database setup complete!"
