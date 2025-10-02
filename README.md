# AutomovilesApi (.NET 8)

Proyecto Web API para gestionar automóviles usando Entity Framework Core y SQL Server LocalDB.

## Requisitos
- .NET 8 SDK
- Visual Studio 2022/2023 (con workload ASP.NET y herramientas de desarrollo) *o* VS Code + C# extension
- SQL Server LocalDB (se instala con Visual Studio)
- (Opcional) dotnet-ef tool para crear migraciones: `dotnet tool install --global dotnet-ef`

## Abrir y ejecutar
1. Descomprimir y abrir la carpeta `AutomovilesApi` en Visual Studio.
2. Restaurar paquetes: `dotnet restore`
3. Construir: `dotnet build`

## Crear y aplicar migración (desde terminal o Package Manager Console)
### Usando dotnet-ef (recomendado)
```bash
dotnet tool install --global dotnet-ef   # si no lo tenés
dotnet ef migrations add InitialCreate
dotnet ef database update
```
### O usando Package Manager Console (Visual Studio)
```powershell
Add-Migration InitialCreate
Update-Database
```
Eso creará la base de datos `AutomovilesDB` en LocalDB.

## Endpoints
- POST   /api/v1/automovil
- GET    /api/v1/automovil
- GET    /api/v1/automovil/{id}
- GET    /api/v1/automovil/chasis/{numeroChasis}
- PUT    /api/v1/automovil/{id}
- DELETE /api/v1/automovil/{id}

## Notas
- La configuración por defecto usa LocalDB. Si querés usar otra instancia, editá `appsettings.json`.
- Dejé la carpeta `Migrations/` ignorada. Si querés que incluya la migración inicial, puedo generarla y agregarla (necesito confirmación).
