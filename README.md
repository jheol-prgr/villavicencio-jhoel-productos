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

Las pruebas fueron realizadas desde Swagger y verificadas en SQL Server. Las capturas muestran que las operaciones se ejecutan contra la base de datos `ExamProDb`.

| Orden | Prueba | Endpoint | Resultado |
| --- | --- | --- | --- |
| 1 | Crear producto | POST `/api/productos` | Producto registrado correctamente |
| 2 | Listar productos | GET `/api/productos` | Productos consultados desde SQL Server |
| 3 | Actualizar producto | PUT `/api/productos/{id}` | Producto actualizado correctamente |
| 4 | Verificar actualizacion | Consulta SQL Server | Registro actualizado en la base de datos |
| 5 | Eliminar producto | DELETE `/api/productos/{id}` | Producto eliminado correctamente |
| 6 | Verificar eliminacion | Consulta SQL Server | Registro eliminado en la base de datos |

### 1. POST - Crear Producto

![Prueba POST exitosa](post%20exitoso.jpeg)

### 2. GET - Listar Productos

![Prueba GET exitosa](get%20exitoso.jpeg)

### 3. PUT - Actualizar Producto

![Prueba PUT exitosa](put%20exitoso.jpeg)

### 4. PUT - Verificacion en Base de Datos

![Prueba PUT en base de datos](put%20exitoso%20db.jpeg)

### 5. DELETE - Eliminar Producto

![Prueba DELETE exitosa](delet%20exitso.jpeg)

### 6. DELETE - Verificacion en Base de Datos

![Prueba DELETE en base de datos](delet%20exitoso%20db.jpeg)

## Repositorio GitHub

Proyecto subido a GitHub:

```text
https://github.com/jheol-prgr/villavicencio-jhoel-productos.git
```
