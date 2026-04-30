# CarApi

API REST + Frontend React para la gestión CRUD de Autos.

## Backend — .NET 8 API REST

### Script SQL server

Ejecutar `backend/CarsApi/create_database.sql` en SQL Server Management Studio

### Configurar conexión

Editar `backend/CarsApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=AQUI AGREGAR SU SERVIDOR LOCAL;Database=CarsDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Ejecutar la API

Aqui ejecutar en Visual Studio

La API queda disponible en:
- **HTTP:** `https://localhost:59124`
- **Swagger UI:** `https://localhost:59124/swagger`

