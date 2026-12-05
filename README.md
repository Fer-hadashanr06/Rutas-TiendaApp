# TiendaApp - Actividad 4: Middleware y rutas avanzadas

## Cambios de esta actividad
- `Program.cs`: middleware de monitoreo (X-Server-Performance + log `[MONITOR]`) y middleware `/sitemap.xml`.
- `ProductosController.cs`: acción `OfertasEspeciales` con `[Route("promociones-del-mes/barrio-norte")]`.
- `Views/Productos/OfertasEspeciales.cshtml`: vista de la ruta SEO.

## Ejecutar
1. Ajusta la cadena de conexión en `appsettings.json`.
2. `dotnet tool install --global dotnet-ef` (una sola vez)
3. `dotnet ef migrations add InitialCreate && dotnet ef database update`
4. `dotnet run`

## Evidencias a capturar
1. Consola con líneas `[MONITOR] GET /... - Xms` al navegar.
2. `https://localhost:XXXX/sitemap.xml` mostrando el XML.
3. `https://localhost:XXXX/promociones-del-mes/barrio-norte` cargando la vista.

## Git
```
git add .
git commit -m "feat: implementacion de middleware de monitoreo y rutas seo"
git push
```
