# DB First (Database First) — Generar clases C# a partir de una base existente

En **Code First** vos escribís las clases y EF crea la base.
En **DB First** es al revés: la base **ya existe** (la diseñó un DBA, o es un sistema
legado) y vos generás las clases C# automáticamente a partir de ella. Ese proceso
se llama **scaffolding** (andamiaje).

## Paso 1 — Tener la base
Ejecutá `00_crear_base_dbfirst.sql` para crear la base `VentasDb` con las
tablas `Clientes` y `Pedidos`.

## Paso 2 — Instalar los paquetes (ya incluidos en este proyecto)
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Design`
- `Microsoft.EntityFrameworkCore.Tools`

## Paso 3 — Ejecutar el comando de scaffolding

En Visual Studio: menú **Herramientas → Administrador de paquetes NuGet →
Consola del Administrador de paquetes** (Package Manager Console) y pegá:

```powershell
Scaffold-DbContext "Server=NOMBRE-O-IP-DEL-SERVIDOR;Database=VentasDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models/Ventas -ContextDir Data -Context VentasDbContext -DataAnnotations -Force
```

Equivalente con la **CLI de dotnet** (terminal):

```bash
dotnet ef dbcontext scaffold "Server=NOMBRE-O-IP-DEL-SERVIDOR;Database=VentasDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models/Ventas --context-dir Data --context VentasDbContext --data-annotations --force
```

### Qué significa cada parte
| Parte | Para qué sirve |
|-------|----------------|
| La cadena entre comillas | Cómo conectarse a la base |
| `Microsoft.EntityFrameworkCore.SqlServer` | Proveedor (motor) usado |
| `-OutputDir` | Carpeta donde se generan las **entidades** (Cliente, Pedido) |
| `-ContextDir` | Carpeta donde se genera el **DbContext** |
| `-Context` | Nombre de la clase del contexto |
| `-DataAnnotations` | Usa `[Required]`, `[Key]`… en vez de sólo Fluent API |
| `-Force` | Sobrescribe si ya existían los archivos |

## Paso 4 — Resultado
EF genera automáticamente:
- `Models/Ventas/Cliente.cs`, `Models/Ventas/Pedido.cs` (una clase por tabla)
- `Data/VentasDbContext.cs` (el contexto, con un DbSet por tabla)

> En la carpeta `EjemploScaffold/` dejamos una **copia de muestra** de cómo se ven
> esos archivos generados, para que los veas sin tener que ejecutar el comando.

## ⚠️ Regla de oro del DB First
Los archivos generados **NO se editan a mano**: si cambia la base, volvés a correr
`Scaffold-DbContext ... -Force` y se regeneran. Si necesitás agregar lógica, usá
**clases parciales** (`partial class`) en archivos separados.
