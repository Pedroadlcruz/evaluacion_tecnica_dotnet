# EvaluacionTecnica

Solución .NET 8 con arquitectura de 3 capas para la prueba técnica: Presentación (ASP.NET Core MVC), Lógica de Negocio y Acceso a Datos.

## Requisitos
- .NET SDK 8.0+
- SQL Server (2019/2022/Azure SQL Edge) accesible desde la máquina local
- Opcional: Docker Desktop si deseas levantar SQL Server en contenedor

## Estructura
- `EvaluacionTecnica.sln`: solución raíz
- `EvaluacionTecnica.Presentation`: capa MVC
- `EvaluacionTecnica.Business`: capa de servicios de negocio
- `EvaluacionTecnica.Data`: capa de acceso a datos
- `SQL/EvaluacionTecnicaDB.sql`: script único de base de datos (tablas, inserts, consultas)

## Cómo correr (desarrollo)
1) Restaurar y compilar
```bash
dotnet build EvaluacionTecnica.sln
```
2) Ejecutar la capa de presentación (ASP.NET Core MVC)
```bash
cd EvaluacionTecnica.Presentation
dotnet run
```
La aplicación se inicia en la URL indicada por el `dotnet run` (perfiles http/https generados por la plantilla MVC).

## Base de datos
1) Arranca una instancia de SQL Server local (o contenedor). Ejemplo Docker rápido:
```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<TuPassword>" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```
2) Ejecuta el script único cuando esté completo:
```bash
sqlcmd -S localhost,1433 -U sa -P "<TuPassword>" -i SQL/EvaluacionTecnicaDB.sql
```
3) Configura la cadena de conexión en `EvaluacionTecnica.Presentation/appsettings.json` (se agregará al implementar la lógica de datos) apuntando a la base `EvaluacionTecnicaDB`.

## Estado actual
- Repositorio inicializado con solución, proyectos de las tres capas y referencias configuradas.
- Pendiente: agregar entidades, servicios, controladores/vistas y completar el script `EvaluacionTecnicaDB.sql` con tablas, inserts y consultas requeridas.
