# Gestión de tiendas

Aplicación para administrar tiendas, artículos y clientes, con login y carrito de compras.

Hecha con .NET 8, Angular 21 y SQL Server.

![Catálogo](docs/capturas/catalogo.png)

## Cómo ejecutarla

Hay dos formas. La aplicación es la misma.

### Opción 1: Docker

```bash
cp .env.example .env
docker compose up --build -d
```

Abre http://localhost:8080. La base de datos se crea sola.

### Opción 2: SQL Server local

Necesitas .NET SDK 8 o superior, Node 24 y SQL Server.

1. Ejecuta en SSMS los scripts de `database/sql-server`, del 01 al 05.
2. Levanta la API:

   ```powershell
   dotnet user-secrets set "Jwt:Clave" "una-clave-local-de-al-menos-32-caracteres" --project src/Backend/Front
   dotnet run --project src/Backend/Front
   ```

3. En otra terminal, levanta Angular:

   ```powershell
   cd src/Frontend/AngularApp
   npm ci
   npm start
   ```

Abre http://localhost:4200.

Si tu SQL Server no está en `localhost`, cambia la cadena de conexión en `src/Backend/Front/appsettings.Development.json`.

## Usuarios de prueba

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | admin@example.com | Admin123* |
| Cliente | cliente@example.com | Cliente123* |

## API

Swagger está en http://localhost:5080/swagger. Para usarlo, haz login y pega el token en **Authorize**.

## Estructura

- `src/Backend`: API en 4 capas (Entities, Data, Business y Front)
- `src/Frontend/AngularApp`: aplicación Angular
- `database/sql-server`: scripts de la base de datos
- `tests`: pruebas, se ejecutan con `dotnet test` (las de integración usan LocalDB)

## Notas

- El stock se maneja por sucursal. El total del artículo es la suma de todas.
- Al confirmar una compra se vuelve a validar el stock y se descuenta en una transacción.
- El historial guarda el precio que se pagó, aunque después cambie.
- Eliminar solo desactiva el registro, para no perder el historial.
- Agregué el rol de administrador para que un cliente no pueda cambiar precios ni inventario.
