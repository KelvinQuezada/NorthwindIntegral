# Northwind Integral — Aplicación web MVC

Aplicación ASP.NET Core MVC (.NET 10) construida con **Database First** sobre la base de datos
Northwind de PostgreSQL. Cubre las 12 tablas de la versión utilizada en clase, con módulos CRUD,
validaciones, navegación Bootstrap, indicadores globales y paginación de cinco registros.

> Estado: proyecto en construcción. La documentación completa de instalación, base de datos y
> recorrido de módulos se incorpora al final del laboratorio.

## Estructura

- `Controllers/` — controladores MVC.
- `Models/` — entidades generadas por ingeniería inversa (`dotnet ef dbcontext scaffold`).
- `Data/` — `NorthwindContext` generado.
- `Views/` — vistas Razor (Index, Details, Create, Edit, Delete).
- `wwwroot/` — estilos propios.
- `database/` — respaldo y notas para reconstruir Northwind.

La cadena de conexión real se mantiene en `appsettings.Development.json` (ignorado por Git) o
mediante la variable de entorno `ConnectionStrings__Northwind`.
