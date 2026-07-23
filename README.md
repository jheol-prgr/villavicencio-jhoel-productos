# API Productos - Segundo Examen Parcial

Repositorio: https://github.com/jheol-prgr/villavicencio-jhoel-productos.git

## Tecnologias

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger

## Descripcion

Este proyecto implementa un modulo de productos conectado a SQL Server mediante Entity Framework Core. Todas las operaciones usan la base de datos `ExamProDb`; no se usan listas locales ni datos simulados.

## Base de Datos

Nombre de la base de datos: `ExamProDb`

Archivo SQL incluido: `database.sql`

El script crea:

- Base de datos `ExamProDb`
- Tabla `Productos`
- Tabla `__EFMigrationsHistory` para registrar la migracion inicial de Entity Framework Core

Tabla `Productos`:

| Campo | Tipo | Reglas |
| --- | --- | --- |
| Id | INT IDENTITY | Llave primaria |
| Nombre | NVARCHAR(100) | Obligatorio |
| Descripcion | NVARCHAR(500) | Opcional |
| Precio | DECIMAL(18,2) | Mayor que 0 |
| Stock | INT | Mayor o igual a 0 |

## Cadena de Conexion

La conexion esta configurada en `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ExamProDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

## Ejecutar el Proyecto

Restaurar paquetes:

```bash
dotnet restore
```

Compilar:

```bash
dotnet build
```

Aplicar migraciones:

```bash
dotnet ef database update
```

Ejecutar API:

```bash
dotnet run
```

Abrir Swagger:

```text
https://localhost:7112/swagger
```

Tambien puede abrirse en HTTP:

```text
http://localhost:5252/swagger
```

## Endpoints

| Metodo | Ruta | Descripcion |
| --- | --- | --- |
| GET | `/api/productos` | Lista todos los productos |
| GET | `/api/productos/{id}` | Busca un producto por id |
| POST | `/api/productos` | Registra un producto |
| PUT | `/api/productos/{id}` | Actualiza un producto existente |
| DELETE | `/api/productos/{id}` | Elimina un producto existente |
| GET | `/api/productos/buscar?nombre=texto` | Busca productos por coincidencia parcial del nombre |

## Ejemplos de Prueba en Swagger

### POST /api/productos

Body:

```json
{
  "nombre": "Laptop Lenovo",
  "descripcion": "Laptop para oficina",
  "precio": 2500.00,
  "stock": 10
}
```

Resultado esperado: `201 Created`

### GET /api/productos

Resultado esperado: `200 OK` con la lista de productos registrados en SQL Server.

### GET /api/productos/{id}

Ejemplo:

```text
/api/productos/1
```

Resultado esperado si existe: `200 OK`

Resultado esperado si no existe: `404 Not Found`

### PUT /api/productos/{id}

Ejemplo:

```text
/api/productos/1
```

Body:

```json
{
  "id": 1,
  "nombre": "Laptop Lenovo Actualizada",
  "descripcion": "Laptop actualizada para oficina",
  "precio": 2700.00,
  "stock": 8
}
```

Resultado esperado: `204 No Content`

### DELETE /api/productos/{id}

Ejemplo:

```text
/api/productos/1
```

Resultado esperado: `204 No Content`

### GET /api/productos/buscar?nombre=nombre_producto

Ejemplo:

```text
/api/productos/buscar?nombre=Laptop
```

Resultado esperado: `200 OK` con coincidencias parciales. Si no hay resultados, devuelve una lista vacia.

## Evidencias de Prueba

Las pruebas se realizan desde Swagger, verificando que los datos se guarden, consulten, actualicen y eliminen desde SQL Server.

| Prueba | Endpoint | Resultado esperado | Evidencia |
| --- | --- | --- | --- |
| Crear producto | POST `/api/productos` | 201 Created | Captura Swagger POST |
| Listar productos | GET `/api/productos` | 200 OK | Captura Swagger GET |
| Buscar por ID | GET `/api/productos/{id}` | 200 OK o 404 Not Found | Captura Swagger GET ID |
| Actualizar producto | PUT `/api/productos/{id}` | 204 No Content | Captura Swagger PUT |
| Eliminar producto | DELETE `/api/productos/{id}` | 204 No Content | Captura Swagger DELETE |
| Buscar por nombre | GET `/api/productos/buscar?nombre=texto` | 200 OK | Captura Swagger Buscar |

## Comandos Git Sugeridos

Cuando se vaya a subir al repositorio nuevo:

```bash
git init
git add .
git commit -m "Crear API de productos"
git remote add origin https://github.com/jheol-prgr/villavicencio-jhoel-productos.git
git branch -M main
git push -u origin main
```

Segundo commit sugerido despues de agregar evidencias:

```bash
git add README.md
git commit -m "Agregar evidencias de pruebas"
git push
```
