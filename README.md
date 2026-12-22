# Agencia de Viajes Kenflow — Proyecto Integrador (Programación Web II)

**Autor:** Kenovit Garcia (`Lr-2024-00841`)

Aplicación web full-stack de una agencia de viajes con **autenticación segura (JWT en cookie `HttpOnly` + BCrypt)** y **operaciones CRUD completas (Crear, Consultar, Actualizar y Eliminar)** sobre las entidades **Destinos (`Destinations`)** y **Reservas (`Reservations`)**, integradas con PostgreSQL.

## Tecnologías utilizadas

- **Frontend (`frontend/`):** Vue 3, TypeScript, Vite, Pinia y Vue Router (con guards de autenticación).
- **Backend (`backend/`):** ASP.NET Core Web API (`net10.0`, C#), Entity Framework Core con migraciones, `BCrypt.Net-Next` y `JwtBearer`.
- **Base de datos (`database/` + `docker-compose.yml`):** PostgreSQL 17 en Docker.

## Estructura del proyecto

```text
jsonplaceholder-users-app/
├── backend/                     # ASP.NET Core Web API (C#)
│   ├── Data/                    # AppDbContext y DbSeeder
│   ├── Migrations/              # Migraciones de Entity Framework Core
│   ├── Modules/
│   │   ├── Auth/                # Registro, login, logout, /me y TokenService
│   │   ├── Destinations/        # CRUD completo de destinos
│   │   └── Reservations/        # CRUD completo de reservas
│   ├── Program.cs
│   ├── appsettings.json
│   └── Backend.http             # Ejemplos de peticiones REST
├── frontend/                    # Aplicación Vue 3 + TypeScript
│   └── src/
│       ├── api/                 # Cliente HTTP y servicios REST
│       ├── router/              # Rutas y guard de autenticación
│       ├── stores/              # Estado de sesión con Pinia
│       └── views/               # Login, Registro, Destinos y Reservas
├── database/
│   ├── kenflow_db_export.sql    # Exportación real (pg_dump) con estructura y datos
│   └── schema_and_seed.sql      # Script SQL limpio para crear tablas y datos iniciales
├── docker-compose.yml           # Contenedor PostgreSQL 17
└── legacy-jsonplaceholder/      # Práctica anterior en TypeScript conservada como historial
```

## Endpoints de la API REST

### Autenticación (`/api/auth`)

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Pública | Registra un nuevo usuario (hash BCrypt). |
| `POST` | `/api/auth/login` | Pública | Inicia sesión y emite JWT en cookie `HttpOnly`. |
| `POST` | `/api/auth/logout` | Pública | Elimina la cookie de sesión. |
| `GET` | `/api/auth/me` | JWT | Devuelve los datos del usuario autenticado. |

### Destinos (`/api/destinations`) — CRUD completo

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| `GET` | `/api/destinations` | JWT | Lista todos los destinos ordenados por nombre. |
| `GET` | `/api/destinations/{id}` | JWT | Obtiene el detalle de un destino por ID. |
| `POST` | `/api/destinations` | JWT | Crea un nuevo destino con validación de campos. |
| `PUT` | `/api/destinations/{id}` | JWT | Actualiza un destino existente. |
| `DELETE` | `/api/destinations/{id}` | JWT | Elimina un destino (`409 Conflict` si tiene reservas asociadas). |

### Reservas (`/api/reservations`) — CRUD completo

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| `GET` | `/api/reservations` | JWT | Lista las reservas del usuario autenticado. |
| `GET` | `/api/reservations/{id}` | JWT | Obtiene una reserva específica del usuario. |
| `POST` | `/api/reservations` | JWT | Crea una nueva reserva y calcula el total en servidor. |
| `PUT` | `/api/reservations/{id}` | JWT | Actualiza destino, viajeros o fecha de una reserva propia. |
| `DELETE` | `/api/reservations/{id}` | JWT | Cancela/elimina una reserva propia. |

## Seguridad implementada

- Contraseñas almacenadas únicamente como hash **BCrypt** (`BCrypt.Net-Next`).
- **JWT** firmado con `HMAC-SHA256`, validación estricta de `Issuer`, `Audience`, `Lifetime`, `SigningKey` y `ClockSkew = TimeSpan.Zero`.
- Token guardado en cookie **`HttpOnly`** (`SameSite=Lax`, `Secure` cuando la conexión es HTTPS), no accesible desde JavaScript.
- Rutas protegidas con **`[Authorize]`** en el backend y navigation guards (`meta.requiresAuth`) en Vue Router.
- Verificación de propiedad (`UserId`) en todas las operaciones sobre reservas.
- Validación de datos en cliente y servidor, y manejo claro de errores (`400`, `401`, `404`, `409`).

## Cómo ejecutar el proyecto

### 1. Clonar el repositorio

```bash
git clone https://github.com/Kenflowx/jsonplaceholder-users-app.git
cd jsonplaceholder-users-app
```

### 2. Levantar la base de datos (PostgreSQL con Docker)

```bash
docker compose up -d
```

Al iniciar el backend, Entity Framework Core aplica las migraciones y carga los datos iniciales automáticamente (`DbSeeder.cs`).  
También puedes crear la estructura y datos iniciales manualmente ejecutando [database/schema_and_seed.sql](database/schema_and_seed.sql) o restaurar el respaldo exportado con `pg_dump` desde [database/kenflow_db_export.sql](database/kenflow_db_export.sql) en PostgreSQL (por ejemplo con TablePlus, DBeaver, pgAdmin o `psql`).

### 3. Iniciar el backend (ASP.NET Core Web API)

```bash
cd backend
dotnet run
```

La API quedará disponible en `http://localhost:5000`.

### 4. Iniciar el frontend (Vue.js + Vite)

En otra terminal:

```bash
cd frontend
npm install
npm run dev
```

Abre en el navegador la URL que indique Vite (normalmente `http://localhost:5173`). El proxy configurado en `frontend/vite.config.ts` redirige `/api` hacia `http://localhost:5000`.

## Credenciales de prueba

- **Correo:** `kenovit@example.com`
- **Contraseña:** `Admin123*`

También puedes registrar una cuenta nueva desde la pantalla de **Registro**.

> **Nota sobre seguridad:** La clave JWT y credenciales de PostgreSQL incluidas en `backend/appsettings.json` son únicamente para ejecución académica local. En un entorno de producción deben gestionarse mediante variables de entorno o secretos.
