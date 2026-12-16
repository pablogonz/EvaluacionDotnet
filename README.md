# UserApi – Evaluación Programador .NET

API RESTful en **.NET 8** que registra usuarios, los autentica con **JWT** y, solo con un token válido, lee e inserta posts en la API pública **jsonplaceholder.typicode.com**.

---

## 1. Tecnologías

| Tecnología | Versión | Uso |
|---|---|---|
| .NET / ASP.NET Core Web API (Controllers) | 8.0 (`net8.0`) | Framework de la API |
| Entity Framework Core **InMemory** | 8.0.28 | Base de datos en memoria (los datos se pierden al detener la app) |
| **BCrypt.Net-Next** | 4.0.3 | Hash de contraseñas |
| **Microsoft.AspNetCore.Authentication.JwtBearer** | 8.0.28 | Autenticación y autorización con JWT |
| **FluentValidation** (+ DependencyInjectionExtensions) | 12.1.1 | Validación de datos de entrada |
| **Swashbuckle.AspNetCore** (Swagger) | 6.9.0 | Documentación y prueba de endpoints con botón *Authorize* |
| **xUnit** | 2.9.2 | Pruebas unitarias |

## 2. Arquitectura

Arquitectura en capas dentro de un proyecto, con inyección de dependencias en todas ellas:

```
Petición HTTP → Controller → Service → Validator (FluentValidation)
                                     → Repository → AppDbContext (EF Core InMemory)
                                     → JsonPlaceholderClient (HttpClient tipado) → jsonplaceholder
Errores → GlobalExceptionHandler → ProblemDetails (400 / 401 / 502 / 500)
```

```
EvaluacionDotnet/
├── EvaluacionDotnet.sln
├── global.json                → Fija el SDK 8.0.x aunque haya versiones más nuevas instaladas
├── src/UserApi/
│   ├── Controllers/           → Endpoints HTTP (Users, Auth, Posts). Solo reciben y responden.
│   ├── Services/              → Lógica de negocio: registro, login, JWT, BCrypt, posts y cliente HTTP.
│   ├── Repositories/          → Acceso a datos de usuarios (patrón Repository).
│   ├── Data/                  → AppDbContext (EF Core InMemory) y configuración de relaciones.
│   ├── Models/                → Entidades: User (1) ──< (N) Phone.
│   ├── DTOs/                  → Objetos de entrada y salida de la API.
│   ├── Validators/            → Reglas de FluentValidation.
│   ├── Settings/              → Clases tipadas de appsettings.json (Options pattern).
│   ├── Middleware/            → Manejo global de excepciones (IExceptionHandler).
│   ├── Exceptions/            → Excepciones de negocio.
│   ├── Extensions/            → Registro de dependencias agrupado y utilidades.
│   ├── Properties/launchSettings.json → Puerto fijo http://localhost:5080
│   ├── appsettings.json       → Clave JWT, expresiones regulares y URL externa.
│   └── UserApi.http           → Peticiones de éxito y error listas para ejecutar.
└── tests/UserApi.Tests/       → Pruebas unitarias con xUnit.
```

**Patrones aplicados:** Dependency Injection, Repository, Service Layer, Options pattern, Typed HttpClient, DTO, manejador global de excepciones.

**Modelo de datos:**

| User | | Phone | |
|---|---|---|---|
| `Id` (Guid, PK) | | `Id` (Guid, PK) | |
| `Name` | | `Number` | |
| `Email` (único, en minúsculas) | | `CityCode` | |
| `PasswordHash` (BCrypt) | | `CountryCode` | |
| `Token` (último JWT emitido) | | `UserId` (FK → User.Id) | |
| `CreatedAt`, `LastLoginAt`, `IsActive` | | | |

## 3. Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Verificar con `dotnet --list-sdks` (debe aparecer una versión `8.0.x`).
- Git.
- Opcional: Visual Studio 2022 (17.12 o superior) o VS Code con *C# Dev Kit* y *REST Client*.

## 4. Instalación y ejecución

```bash
git clone https://github.com/pablogonz/EvaluacionDotnet.git
cd EvaluacionDotnet
dotnet restore
dotnet build
dotnet run --project src/UserApi
```

- API: **http://localhost:5080**
- Swagger: **http://localhost:5080/swagger**

Para detener la API: `Ctrl + C` en la terminal.

## 5. Configuración (`src/UserApi/appsettings.json`)

```json
"Jwt": {
  "Key": "<mínimo 32 caracteres>",
  "Issuer": "UserApi",
  "Audience": "UserApiClients",
  "ExpirationMinutes": 60
},
"ValidationRules": {
  "EmailRegex": "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$",
  "PasswordRegex": "^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9\\s]).{9,}$"
},
"ExternalApis": {
  "BaseUrl": "https://jsonplaceholder.typicode.com/",
  "TimeoutSeconds": 30
}
```

| Sección | Clave | Descripción |
|---|---|---|
| `Jwt` | `Key` | Clave de firma HMAC-SHA256 del token (mínimo 32 caracteres; se valida al iniciar). |
| `Jwt` | `Issuer` / `Audience` | Emisor y audiencia que se validan en cada petición. |
| `Jwt` | `ExpirationMinutes` | Minutos de vigencia del token. |
| `ValidationRules` | `EmailRegex` | Formato de correo. |
| `ValidationRules` | `PasswordRegex` | Al menos una minúscula, una mayúscula, un símbolo y **más de 8** caracteres (mínimo 9). |
| `ExternalApis` | `BaseUrl` / `TimeoutSeconds` | URL base y timeout del cliente de jsonplaceholder. |

Las tres secciones se validan con `ValidateOnStart()`: si falta o es inválida alguna, la API no arranca y explica el motivo. Cualquier valor puede sobrescribirse con variables de entorno, por ejemplo `Jwt__Key`.

> En producción la clave JWT iría en variables de entorno o en un gestor de secretos (Azure Key Vault, AWS Secrets Manager). Aquí está en `appsettings.json` porque así lo pide el enunciado.

## 6. Endpoints

| Método | Ruta | Auth | Descripción | Respuestas |
|---|---|---|---|---|
| POST | `/api/users` | No | Registra un usuario; devuelve id, nombre, correo y token | **201**, 400 |
| POST | `/api/auth/login` | No | Valida correo y contraseña; devuelve un token JWT nuevo | **200**, 400, 401 |
| GET | `/api/posts` | **JWT** | Lee los posts de jsonplaceholder | **200**, 401, 502 |
| POST | `/api/posts` | **JWT** | Inserta un post en jsonplaceholder y devuelve su respuesta | **201**, 400, 401, 502 |

### Motivos de 400 en `POST /api/users`

| Campo | Regla | Mensaje |
|---|---|---|
| `name` | No vacío | El nombre es obligatorio. |
| `email` | Regex de `appsettings.json` | El correo no tiene un formato válido. |
| `email` | No registrado (sin importar mayúsculas) | El correo ya está registrado. |
| `password` | Regex de `appsettings.json` | La contraseña debe tener más de 8 caracteres e incluir mayúsculas, minúsculas y símbolos. |
| `phones[i]` | Número, citycode y contrycode con solo dígitos | Mensaje específico por campo. |

### Ejemplo: crear usuario

```http
POST /api/users
Content-Type: application/json

{
  "name": "Juan Rodriguez",
  "email": "juan@rodriguez.org",
  "password": "Hunter2024!",
  "phones": [
    { "number": "1234567", "citycode": "1", "contrycode": "57" }
  ]
}
```

Respuesta `201 Created`:

```json
{
  "id": "3f1c2c3e-9a6b-4f3e-8c1d-2b7f0a9e4d11",
  "name": "Juan Rodriguez",
  "email": "juan@rodriguez.org",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Respuesta `400 Bad Request` (`application/problem+json`):

```json
{
  "title": "Los datos enviados no son válidos.",
  "status": 400,
  "instance": "/api/users",
  "errors": {
    "Email": [ "El correo ya está registrado." ]
  },
  "traceId": "0HNQR3AM8S0NS:00000001"
}
```

### Ejemplo: login

```http
POST /api/auth/login
Content-Type: application/json

{ "email": "juan@rodriguez.org", "password": "Hunter2024!" }
```

`200 OK` → `{ "token": "eyJhbGciOi..." }`
`401 Unauthorized` → `{ "title": "No autorizado.", "status": 401, "detail": "El correo o la contraseña son incorrectos." }`

### Ejemplo: posts

```http
POST /api/posts
Authorization: Bearer eyJhbGciOi...
Content-Type: application/json

{ "userId": 1, "title": "Mi primer post", "body": "Contenido de prueba" }
```

`201 Created` → `{ "userId": 1, "id": 101, "title": "Mi primer post", "body": "Contenido de prueba" }`

Sin token, con un token alterado o vencido → `401` con un JSON que explica el motivo.

## 7. Cómo probar

### Opción A – Swagger (recomendada)

1. Ejecuta `dotnet run --project src/UserApi` y abre `http://localhost:5080/swagger`.
2. Abre `POST /api/users` → **Try it out** → pega el JSON de ejemplo → **Execute**. Verás **201**; copia el valor de `token`.
3. Pulsa el botón **Authorize** (candado, arriba a la derecha), pega solo el token (sin la palabra *Bearer*) → **Authorize** → **Close**.
4. Ejecuta `GET /api/posts` (**200**) y `POST /api/posts` (**201**).
5. Vuelve a **Authorize** → **Logout** y repite `GET /api/posts`: verás el **401**.
6. Prueba los errores: repite el paso 2 (correo ya registrado), deja `name` vacío, usa `"password": "Corta1!a"`, etc.

### Opción B – Archivo `src/UserApi/UserApi.http`

Ábrelo en Visual Studio 2022 o en VS Code (extensión *REST Client*) con la API corriendo, y pulsa **Send Request** en cada bloque, en orden. Incluye 12 casos de éxito y error; el token del login (petición 7) se usa automáticamente en las peticiones 10 a 12.

### Opción C – curl

Bash / Git Bash:

```bash
curl -X POST http://localhost:5080/api/users -H "Content-Type: application/json" \
  -d '{"name":"Juan Rodriguez","email":"juan@rodriguez.org","password":"Hunter2024!","phones":[{"number":"1234567","citycode":"1","contrycode":"57"}]}'

curl -X POST http://localhost:5080/api/auth/login -H "Content-Type: application/json" \
  -d '{"email":"juan@rodriguez.org","password":"Hunter2024!"}'

curl http://localhost:5080/api/posts -H "Authorization: Bearer <TOKEN>"
```

PowerShell:

```powershell
$body = '{"name":"Juan Rodriguez","email":"juan@rodriguez.org","password":"Hunter2024!"}'
Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/users -ContentType 'application/json' -Body $body

$login = Invoke-RestMethod -Method Post -Uri http://localhost:5080/api/auth/login -ContentType 'application/json' -Body '{"email":"juan@rodriguez.org","password":"Hunter2024!"}'
Invoke-RestMethod -Uri http://localhost:5080/api/posts -Headers @{ Authorization = "Bearer $($login.token)" }
```

### Opción D – Postman

Crea las mismas peticiones del archivo `.http`. Para los endpoints de posts, en la pestaña **Authorization** elige **Bearer Token** y pega el token.

## 8. Pruebas unitarias

```bash
dotnet test
```

28 pruebas xUnit que se ejecutan sin internet y sin levantar la API:

| Clase | Qué cubre |
|---|---|
| `CreateUserRequestValidatorTests` | Request válido, nombre vacío, 4 correos inválidos, 4 contraseñas débiles (incluida una de exactamente 8 caracteres), correo duplicado sin importar mayúsculas y teléfonos inválidos. |
| `UserServiceTests` | Devuelve id, nombre, correo y token; guarda hash BCrypt (no texto plano), token y teléfonos; correo duplicado lanza `ValidationException`. |
| `AuthServiceTests` | Login correcto devuelve y persiste un token nuevo; contraseña incorrecta y correo inexistente lanzan `InvalidCredentialsException`. |
| `JwtTokenServiceTests` | El token contiene `sub` = Id del usuario, issuer y audience correctos. |
| `PostServiceTests` | Lectura e inserción con un `FakeHttpMessageHandler`; un request inválido no llama a la API; un error externo lanza `HttpRequestException`. |

## 9. Decisiones de diseño y seguridad

- **Contraseñas:** nunca se guardan en texto plano; se guarda el hash BCrypt (work factor 11, sal aleatoria incluida en el hash).
- **JWT:** firmado con HMAC-SHA256 usando `JsonWebTokenHandler`; claims `sub` (Id del usuario), `email` y `jti`. Se validan issuer, audience, firma y expiración con `ClockSkew = 0`.
- **Token persistido:** el último token emitido se guarda en la columna `Token` del usuario; se renueva en cada login junto con `LastLoginAt`.
- **Validaciones:** FluentValidation con las expresiones regulares leídas desde `appsettings.json`. El correo duplicado se valida con `MustAsync` usando el repositorio; los servicios llaman a `ValidateAndThrowAsync`.
- **Correo normalizado:** se guarda en minúsculas y sin espacios, así `JUAN@x.com` y `juan@x.com` son el mismo usuario.
- **Errores globales:** `GlobalExceptionHandler` (`IExceptionHandler` de .NET 8) convierte cada excepción en `ProblemDetails`: `ValidationException` → 400, `InvalidCredentialsException` → 401, `HttpRequestException`/`TaskCanceledException` → 502 y cualquier otra → 500 sin exponer detalles internos (el detalle queda en el log).
- **401 claro:** `JwtBearerEvents.OnChallenge` responde un JSON que indica si falta el token o si expiró.
- **Sin enumeración de usuarios:** el login responde el mismo mensaje para correo inexistente y contraseña incorrecta.
- **SQL Injection:** EF Core genera consultas parametrizadas; no hay SQL concatenado.
- **XSS:** la API solo devuelve JSON (que `System.Text.Json` escapa), nunca HTML, y la entrada se valida y se limita en longitud.
- **EF Core InMemory:** no aplica restricciones de índice único; por eso la unicidad del correo se garantiza en el validador. El índice queda declarado para cuando se use una base de datos relacional.
- **Async/await** en toda operación de E/S (base de datos y HTTP) con `CancellationToken` propagado desde el controller.
- **Program.cs corto:** el registro de dependencias está agrupado en métodos de extensión (`AddApplicationSettings`, `AddPersistence`, `AddApplicationServices`, `AddExternalApis`, `AddJwtAuthentication`, `AddSwaggerWithJwt`).

## 10. Flujo de trabajo (GitHub Flow)

`main` siempre estable. Cada funcionalidad se desarrolló en su propia rama con commits pequeños (*Conventional Commits*), se abrió un Pull Request y se hizo merge a `main`:

| # | Rama | Contenido | PR |
|---|---|---|---|
| 1 | `feature/estructura-base` | Solución, proyectos, paquetes, configuración, excepciones y manejador global de errores | [#1](https://github.com/pablogonz/EvaluacionDotnet/pull/1) |
| 2 | `feature/registro-usuarios` | Entidades y relación, InMemory, repositorio, BCrypt, JWT, validaciones y `POST /api/users` | [#2](https://github.com/pablogonz/EvaluacionDotnet/pull/2) |
| 3 | `feature/autenticacion-jwt` | `POST /api/auth/login` | [#3](https://github.com/pablogonz/EvaluacionDotnet/pull/3) |
| 4 | `feature/integracion-posts` | HttpClient tipado y `/api/posts` protegidos con `[Authorize]` | [#4](https://github.com/pablogonz/EvaluacionDotnet/pull/4) |
| 5 | `feature/configuracion-di` | Métodos de extensión de DI, 401 en JSON, Swagger con Authorize y `UserApi.http` | [#5](https://github.com/pablogonz/EvaluacionDotnet/pull/5) |
| 6 | `feature/pruebas-unitarias` | Proyecto xUnit con 28 pruebas | [#6](https://github.com/pablogonz/EvaluacionDotnet/pull/6) |
| 7 | `docs/readme` | Esta documentación | [#7](https://github.com/pablogonz/EvaluacionDotnet/pull/7) |
