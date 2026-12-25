
# Armory API

API REST para gestionar las armas y clases de personajes de un juego de rol. Cada arma tiene una rareza que determina su rango de precio y la cantidad máxima de clases que pueden utilizarla

## Tecnologías

- .NET 10 / ASP.NET Core Web API
- PostgreSQL 17
- Entity Framework Core
- Reqnroll y xUnit
- Swagger / OpenAPI

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 17](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/downloads)

Instalar la herramienta de migraciones de Entity Framework:

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
```

Si ya está instalada, no es necesario instalarla nuevamente

## Clonar el repositorio

```bash
git clone https://github.com/Angelpzina/rpg-prueba.git
cd rpg-prueba
dotnet restore Armory.slnx
```

Todos los comandos siguientes se ejecutan desde la raíz del repositorio

## Configurar la base de datos

### Iniciar PostgreSQL

En macOS (Homebrew):

```bash
brew services start postgresql@17
```

En Linux:

```bash
sudo systemctl start postgresql
```

En Windows, iniciar el servicio de PostgreSQL 17 desde `services.msc`

### Crear las bases de datos

Acceder a PostgreSQL con un usuario administrador:

```bash
psql -U postgres -d postgres
```

En macOS, utilizando Homebrew:

```bash
psql -d postgres
```

En Linux, si se utiliza autenticación local:

```bash
sudo -u postgres psql
```

Crear el usuario y las bases de datos:

```sql
CREATE ROLE armory_user WITH LOGIN PASSWORD 'dev_admin';

CREATE DATABASE armory_dev OWNER armory_user;

CREATE DATABASE armory_test OWNER armory_user;
```

Salir de PostgreSQL con `\q`

Se utilizan dos bases de datos independientes:

- `armory_dev`: base de datos de desarrollo
- `armory_test`: base de datos para las pruebas

### Configurar las conexiones

Las conexiones se configuran mediante .NET User Secrets. Se utiliza `dev_admin` como contraseña para desarrollo local

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=armory_dev;Username=armory_user;Password=dev_admin" --project src/Armory.Api

dotnet user-secrets set "ConnectionStrings:TestConnection" "Host=localhost;Port=5432;Database=armory_test;Username=armory_user;Password=dev_admin" --project tests/Armory.Tests
```

### Aplicar las migraciones

En macOS o Linux:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project src/Armory.Api
```

En Windows (PowerShell):

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project src/Armory.Api
```

La migracion inicial crea las tablas, sus relaciones y los datos del catálogo de rarezas

| ID | Rareza | Precio mínimo | Precio máximo | Máximo de clases |
|---|---|---:|---:|---:|
| 1 | Común | 1.00 | 100.00 | Sin límite |
| 2 | Rara | 100.01 | 500.00 | Sin límite |
| 3 | Épica | 500.01 | 2000.00 | Sin límite |
| 4 | Legendaria | 2000.01 | 10000.00 | 1 |

No es necesario insertar estos datos manualmente

## Ejecutar la API

```bash
dotnet run --project src/Armory.Api --launch-profile http
```

La API estara disponible en:

- API: http://localhost:5017
- Swagger: http://localhost:5017/swagger
- OpenAPI: http://localhost:5017/openapi/v1.json

Para comprobar que funciona:

```bash
curl http://localhost:5017/api/v1/rarities
```

## Endpoints

### Rarezas

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/v1/rarities` | Consultar el catalogo de rarezas |

### Clases

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/v1/classes` | Listar clases |
| GET | `/api/v1/classes/{id}` | Consultar una clase |
| POST | `/api/v1/classes` | Crear una clase |
| PUT | `/api/v1/classes/{id}` | Editar una clase |
| DELETE | `/api/v1/classes/{id}` | Eliminar una clase |

### Armas

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/v1/weapons` | Listar armas |
| GET | `/api/v1/weapons/{id}` | Consultar un arma |
| POST | `/api/v1/weapons` | Crear un arma |
| PUT | `/api/v1/weapons/{id}` | Editar un arma |
| DELETE | `/api/v1/weapons/{id}` | Eliminar un arma |

El listado de armas permite combinar los siguientes parámetros:

- `name`: busqueda por nombre.
- `rarityId`: filtro por rareza.
- `classId`: filtro por clase.
- `page`: numero de página (por defecto 1).
- `pageSize`: tamaño de pagina (por defecto 10).

Ejemplo:

```http
GET /api/v1/weapons?name=Espada&rarityId=1&page=1&pageSize=10
```

## Ejecutar las pruebas

Con PostgreSQL iniciado y la conexion de pruebas configurada:

```bash
dotnet test Armory.slnx
```

No es necesario iniciar la API manualmente para ejecutar las pruebas

Las pruebas utilizan Reqnroll, xUnit y PostgreSQL. Las migraciones se aplican automaticamente en la base de datos de pruebas y los datos de armas y clases se reinician antes de cada escenario

La base de datos de desarrollo no se modifica durante las pruebas

| Feature | Escenarios |
|---|---:|
| Rarezas | 1 |
| Clases | 11 |
| Armas | 17 |
| Total | 29 |

Resultado: 29 pruebas aprobadas, 0 errores y 0 omitidas.

## Estructura del proyecto

```text
rpg-prueba/
├── src/
│   └── Armory.Api/
│       ├── Controllers/
│       ├── Data/
│       │   └── Migrations/
│       ├── DTOs/
│       ├── Exceptions/
│       ├── Middleware/
│       ├── Models/
│       ├── Resources/
│       ├── Services/
│       └── Validators/
├── tests/
│   └── Armory.Tests/
│       ├── Features/
│       ├── Hooks/
│       ├── Step/
│       └── Support/
├── Armory.slnx
└── README.md
```

Los controladores reciben las peticiones HTTP, los servicios gestionan las reglas de negocio y Entity Framework Core se encarga del acceso a la base de datos.

## Extras que implementé

- Eliminación logica de armas mediante `IsActive`, las armas inactivas no aparecen en las consultas ni se consideran para las validaciones de negocio. El escenario de eliminacion comprueba que el arma queda inactiva en la base de datos
- Mensajes de error centralizados en un archivo de recursos `.resx`
- Documentacion de los endpoints mediante Swagger y OpenAPI
