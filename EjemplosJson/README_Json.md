# Serialización y Deserialización JSON

- **Serializar** = objeto C# → texto JSON.
- **Deserializar** = texto JSON → objeto C#.

El código está en `Controllers/Api/ProductosApiController.cs`, usando
`System.Text.Json` (incluido en .NET, no hace falta instalar nada).

## Endpoints para probar (con la app corriendo)

| Acción | Método | URL | Qué hace |
|--------|--------|-----|----------|
| Listar como JSON | GET | `/api/productosapi` | Serialización automática |
| Exportar JSON “lindo” | GET | `/api/productosapi/exportar` | Serialización manual e indentada |
| Crear 1 producto | POST | `/api/productosapi` | Deserialización automática |
| Importar varios | POST | `/api/productosapi/importar-texto` | Deserialización manual |

## Probar el GET
Abrí en el navegador: `https://localhost:PUERTO/api/productosapi/exportar`

## Probar el POST con PowerShell
```powershell
$body = '{ "nombre": "Jugo 1L", "precio": 990, "stock": 30, "categoriaId": 1 }'
Invoke-RestMethod -Uri "https://localhost:7000/api/productosapi" `
  -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

## Probar el import con el archivo `productos.json`
```powershell
$json = Get-Content -Raw .\EjemplosJson\productos.json
Invoke-RestMethod -Uri "https://localhost:7000/api/productosapi/importar-texto" `
  -Method Post -Body $json -ContentType "application/json" -SkipCertificateCheck
```

> Reemplazá `7000` por el puerto real que muestra Visual Studio al ejecutar.

## ¿Newtonsoft.Json o System.Text.Json?
- `System.Text.Json`: nativo, rápido, recomendado para proyectos nuevos.
- `Newtonsoft.Json` (Json.NET): más viejo, más flexible en casos raros. Se
  instala con NuGet y se activa con `.AddNewtonsoftJson()`. Para este curso
  usamos el nativo.
