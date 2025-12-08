# EvaluacionTecnica

Solución .NET 8 con arquitectura de 3 capas: Presentación (ASP.NET Core MVC), Lógica de Negocio y Acceso a Datos.

## Requisitos
- .NET SDK 8.0+
- SQL Server (2019/2022 o Azure SQL Edge)
- Docker Desktop (opcional, recomendado para levantar SQL Server rápido)

## Estructura
- `EvaluacionTecnica.sln`: solución raíz
- `EvaluacionTecnica.Presentation`: capa MVC (controllers, views, login/API)
- `EvaluacionTecnica.Business`: servicios de negocio
- `EvaluacionTecnica.Data`: entidades, DbContext y repositorios EF Core
- `SQL/`: scripts `tables.sql`, `inserts.sql`, `queries.sql` y consolidado `EvaluacionTecnicaDB.sql`
- `setup_db.sh` / `setup_db.ps1`: scripts para provisionar SQL Server en Docker y ejecutar los SQL

## Base de datos
### Opción A: Docker (recomendada)
```bash
export SA_PASSWORD="<TuPasswordSeguro>"   # o DB_PASSWORD
./setup_db.sh
```
Levanta Azure SQL Edge en Docker, espera y ejecuta `tables.sql`, `inserts.sql`, `queries.sql` contra `EvaluacionTecnicaDB` en `localhost:1433` usando la contraseña que definas en `SA_PASSWORD`/`DB_PASSWORD`.

### Opción B: Manual
1) Asegura un SQL Server accesible (local o remoto).
2) Ejecuta el script único (usa tu usuario/contraseña):
```bash
sqlcmd -S localhost,1433 -U sa -P "<TuPasswordSeguro>" -i SQL/EvaluacionTecnicaDB.sql
```
3) Configura la cadena de conexión en el proyecto web (ver siguiente sección).

## Cómo correr la app
Configura la conexión (elige una):
- **Opción A (env var):**
  ```bash
  export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=EvaluacionTecnicaDB;User Id=sa;Password=<TuPasswordSeguro>;TrustServerCertificate=True;MultipleActiveResultSets=true"
  ```
- **Opción B (archivo local no versionado):** crea `EvaluacionTecnica.Presentation/appsettings.Local.json` (está en `.gitignore`) con:
  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Server=localhost,1433;Database=EvaluacionTecnicaDB;User Id=sa;Password=<TuPasswordSeguro>;TrustServerCertificate=True;MultipleActiveResultSets=true"
    }
  }
  ```

Luego ejecuta:
```bash
dotnet build EvaluacionTecnica.sln
dotnet run --project EvaluacionTecnica.Presentation
```
Por defecto escucha en `http://localhost:5258` (según `launchSettings.json`).

## Pruebas rápidas
- Login API:
```bash
curl -i -X POST "http://localhost:5258/api/LoginApi" \
  -H "Content-Type: application/json" \
  -d '{"Usuario_Nombre":"ADMIN","Contrasena":"<TuPasswordSeguro>"}'
```
- UI CRUD: navega a `http://localhost:5258`, haz login y usa los menús Roles/Usuarios para crear/editar/eliminar.

## Notas
- Scripts SQL incluyen tablas ROLE/USUARIO, inserts de ADMIN/APLICANTE y consultas (inner/left/right/full join y subconsulta).
- Las contraseñas se almacenan hasheadas (PasswordHasher de ASP.NET Core). Los inserts actuales usan el hash de `SimetricaAuth2025!`; si cambias el password, genera el hash y actualiza el SQL.
