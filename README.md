# Northwind Integral — Aplicación web MVC

Aplicación ASP.NET Core MVC (.NET 10) construida con **Database First** sobre la versión de
Northwind para PostgreSQL utilizada en clase. Cubre las **12 tablas** presentes en la base,
con controlador, cinco vistas CRUD, navegación Bootstrap, indicadores `ViewBag` y paginación
de cinco registros por página en todos los listados.

**Repositorio público:** https://github.com/KelvinQuezada/NorthwindIntegral

---

## 1. Requisitos

| Herramienta | Versión recomendada |
| --- | --- |
| .NET SDK | 10.0.x |
| PostgreSQL / pgAdmin | 16 o superior |
| EF Core Tools | `dotnet-ef` 10.0.x |
| ASP.NET Code Generator | `dotnet-aspnet-codegenerator` 10.0.x |
| Editor | VS Code (opcional) |

Paquetes NuGet del proyecto:

```bash
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.0
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design --version 10.0.0
```

Herramientas globales:

```bash
dotnet tool install --global dotnet-ef --version 10.0.9
dotnet tool install --global dotnet-aspnet-codegenerator --version 10.0.3
```

## 2. Estructura del repositorio

| Ruta | Contenido |
| --- | --- |
| `Controllers/` | 13 controladores (panel + 12 módulos). Cada módulo implementa Index, Details, Create, Edit y Delete. |
| `Models/` | Entidades generadas por ingeniería inversa, con anotaciones de validación en español. |
| `Data/` | `NorthwindContext` generado y `NorthwindContext.Custom.cs` con la configuración IDENTITY. |
| `Views/` | Vistas Razor y el parcial `_Paginador.cshtml`. |
| `wwwroot/css/site.css` | Tema visual propio basado en Bootstrap. |
| `database/Northwind_Postgres.backup` | Respaldo `pg_restore` de la base utilizada. |
| `database/Tablas_Northwind.md` | Lista de control: tablas, PK, FK y número de registros. |
| `evidencias/capturas/` | Capturas de ejecución del laboratorio. |

## 3. Restaurar la base de datos

El respaldo incluye las 12 tablas, sus datos, claves primarias, claves foráneas y relaciones.
No se agregaron claves artificiales a las tablas intermedias.

```bash
createdb -U postgres northwind_integral
pg_restore -U postgres -d northwind_integral --no-owner --clean --if-exists database/Northwind_Postgres.backup
```

En pgAdmin también puede restaurarse desde **Create → Restore**, seleccionando el archivo
`database/Northwind_Postgres.backup` y el formato **Custom or tar**.

Totales esperados después de la restauración: 3.362 registros distribuidos en 12 tablas
(categorías 8, clientes 91, empleados 9, empleado–territorio 49, detalles de pedido 2.155,
pedidos 830, productos 77, regiones 4, transportistas 6, proveedores 29, territorios 53 y
estados de EE. UU. 51).

## 4. Configuración local (sin secretos)

La cadena real **no está publicada**. Cree `appsettings.Development.json` en la raíz (ya está
ignorado por Git) con su propio valor:

```json
{
  "ConnectionStrings": {
    "Northwind": "Host=localhost;Database=northwind_integral;Username=postgres;Password=<SU_PASSWORD_LOCAL>;Port=5432"
  }
}
```

También puede definirse la variable de entorno:

```powershell
$env:ConnectionStrings__Northwind = "Host=localhost;Database=northwind_integral;Username=postgres;Password=<SU_PASSWORD_LOCAL>;Port=5432"
```

`Program.cs` lee `GetConnectionString("Northwind")` y muestra un mensaje claro si la cadena
falta. Nunca reemplace el marcador por una contraseña real en un archivo versionado.

## 5. Ejecución

```bash
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Abrir `http://localhost:5122`. El perfil `http` evita el redireccionamiento HTTPS cuando no hay
certificado de desarrollo configurado.

## 6. Cómo se generó (Database First)

```bash
dotnet new mvc -n NorthwindIntegral
cd NorthwindIntegral

# Comando de referencia; la cadena debe ser la local real
dotnet ef dbcontext scaffold "<CONEXION_LOCAL>" Npgsql.EntityFrameworkCore.PostgreSQL \
  --output-dir Models --context-dir Data --context NorthwindContext --no-onconfiguring
```

Ajustes posteriores:

- `employee_territories` se reconstruyó como entidad explícita `EmployeeTerritory` con clave
  compuesta `(EmployeeId, TerritoryId)`; no se introdujo una clave artificial.
- `NorthwindContext.Custom.cs` configura `ValueGeneratedOnAdd()` en las columnas IDENTITY para
  que los formularios no soliciten identificadores autogenerados.
- Las anotaciones de validación se colocaron directamente en las entidades para que ASP.NET
  Core las aplique tanto en servidor como en Razor.

Los controladores y las cinco vistas de cada tabla se generaron con `dotnet aspnet-codegenerator`
y luego se personalizaron con diseño, mensajes en español, listas legibles de claves foráneas y
paginación:

```bash
dotnet aspnet-codegenerator controller -name ProductsController -m Product -dc NorthwindContext \
  --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries
```

Patrón LINQ aplicado en cada `Index`:

```csharp
var totalRegistros = await _context.Products.CountAsync();
var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / 5.0));
var pagina = Math.Clamp(numeroPagina, 1, totalPaginas);
var datos = await _context.Products
    .Include(p => p.Category)
    .Include(p => p.Supplier)
    .OrderBy(p => p.ProductId)
    .Skip((pagina - 1) * 5)
    .Take(5)
    .ToListAsync();
```

## 7. Recorrido por los módulos

1. **Panel principal** (`/`): 12 tarjetas con totales calculados mediante `CountAsync()`.
2. **Catálogo**: Categorías, Productos y Proveedores. Los productos muestran categoría y
   proveedor como nombres legibles.
3. **Ventas**: Clientes, Pedidos, Detalles de pedido y Transportistas.
4. **Recursos humanos**: Empleados y Empleado–Territorio (clave compuesta).
5. **Geografía**: Regiones, Territorios y Estados de EE. UU.

En cada módulo:

- `Index` muestra cinco filas, información de página y controles Primera / Anterior / Siguiente / Última.
- `Details` presenta todas las columnas y las relaciones disponibles.
- `Create` y `Edit` validan requeridos, longitudes, rangos y formatos con mensajes en español.
- `Delete` pide confirmación y, si existe una FK, conserva la integridad y muestra un aviso.

## 8. Evidencias

Las capturas de ejecución están en `evidencias/capturas/`. Incluyen panel, navegación,
listados paginados, detalle, formularios, validación, restricción de clave foránea, módulo
intermedio y detalle de pedido. La matriz completa de tablas está en
`database/Tablas_Northwind.md`.

## 9. Historial de commits

El repositorio contiene commits reales por etapas: estructura inicial, Database First, módulos
CRUD, diseño y validaciones, panel e indicadores, paginación y documentación/evidencias.

## 10. Seguridad

- La contraseña de PostgreSQL se mantiene solo en la configuración local.
- `appsettings.Development.json`, `bin/`, `obj/` y archivos de credenciales están excluidos en
  `.gitignore`.
- No se publican tokens ni secretos en el repositorio.
