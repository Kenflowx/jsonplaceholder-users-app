# Documento de Entrega — Proyecto Integrador Final

> **Cómo usar esta plantilla:** Rellena los campos entre `[...]`, inserta tus capturas de pantalla en la sección 4 y exporta este documento a **PDF** (por ejemplo, desde Word, Google Docs o VS Code con extensión de Markdown a PDF).

---

## 1. Portada

- **Institución:** Universidad Federico Henríquez y Carvajal (UFHEC)
- **Asignatura:** Programación Web II
- **Docente:** [Nombre del profesor/a]
- **Sección:** [Número de sección]
- **Nombre del proyecto:** Agencia de Viajes Kenflow
- **Estudiante / Integrantes:** Kenovit Garcia — Matrícula `Lr-2024-00841`
- **Repositorio de GitHub:** https://github.com/Kenflowx/jsonplaceholder-users-app
- **Fecha de entrega:** [DD/MM/2026]

---

## 2. Descripción de la aplicación

**Agencia de Viajes Kenflow** es una aplicación web full-stack orientada a la gestión de destinos turísticos y reservas de viaje. Permite a los usuarios autenticarse de forma segura y administrar información en tiempo real conectada a una base de datos PostgreSQL.

### Arquitectura y tecnologías

- **Frontend:** Vue 3 + TypeScript + Vite + Pinia + Vue Router.
- **Backend:** ASP.NET Core Web API (`net10.0`, C#) + Entity Framework Core.
- **Base de datos:** PostgreSQL 17 (contenedor Docker + script SQL `database/schema_and_seed.sql` + migraciones EF Core).
- **Seguridad:** Hash de contraseñas con BCrypt, autenticación mediante JWT guardado en cookie `HttpOnly` (`SameSite=Lax`), rutas protegidas con `[Authorize]` y guards de navegación en Vue Router.

### Entidades relacionadas y CRUD implementado

1. **`Users` (Usuarios):** Registro, inicio de sesión, cierre de sesión y consulta de sesión actual (`/api/auth`).
2. **`Destinations` (Destinos):** Operaciones CRUD completas (`GET`, `POST`, `PUT`, `DELETE`) con validación de campos, búsqueda en tiempo real y protección `409 Conflict` si un destino tiene reservas asociadas.
3. **`Reservations` (Reservas):** Operaciones CRUD completas (`GET`, `POST`, `PUT`, `DELETE`) asociadas al usuario autenticado y al destino seleccionado, con cálculo del total en el servidor.

---

## 3. Endpoints principales de la API REST

| Módulo | Método | Ruta | Descripción |
| --- | --- | --- | --- |
| Auth | `POST` | `/api/auth/register` | Registro de usuario con hash BCrypt |
| Auth | `POST` | `/api/auth/login` | Inicio de sesión y emisión de cookie JWT `HttpOnly` |
| Auth | `POST` | `/api/auth/logout` | Cierre de sesión |
| Auth | `GET` | `/api/auth/me` | Usuario autenticado actual |
| Destinos | `GET` | `/api/destinations` | Listar destinos |
| Destinos | `GET` | `/api/destinations/{id}` | Consultar destino por ID |
| Destinos | `POST` | `/api/destinations` | Crear destino |
| Destinos | `PUT` | `/api/destinations/{id}` | Actualizar destino |
| Destinos | `DELETE` | `/api/destinations/{id}` | Eliminar destino |
| Reservas | `GET` | `/api/reservations` | Listar reservas del usuario |
| Reservas | `GET` | `/api/reservations/{id}` | Consultar reserva por ID |
| Reservas | `POST` | `/api/reservations` | Crear reserva |
| Reservas | `PUT` | `/api/reservations/{id}` | Actualizar reserva |
| Reservas | `DELETE` | `/api/reservations/{id}` | Cancelar/eliminar reserva |

---

## 4. Capturas de pantalla de funcionalidades principales

> Reemplaza cada recuadro por una captura de pantalla nítida de tu aplicación funcionando.

### 4.1 Inicio de sesión (Login)
`[Insertar captura de /login]`

### 4.2 Registro de nuevo usuario
`[Insertar captura de /register]`

### 4.3 Catálogo de destinos (Consulta y búsqueda)
`[Insertar captura de / mostrando las tarjetas de destinos y el buscador]`

### 4.4 Crear / Editar destino
`[Insertar captura del formulario de creación o edición de destino]`

### 4.5 Crear reserva desde un destino
`[Insertar captura del formulario de reserva con el total estimado]`

### 4.6 Mis reservas (Consulta, edición y cancelación)
`[Insertar captura de /reservations mostrando una reserva y el formulario de edición]`

### 4.7 Cookie `HttpOnly` en DevTools (opcional pero recomendado)
`[Insertar captura de Application -> Cookies mostrando kenflow_token con HttpOnly marcado]`

### 4.8 Base de datos en PostgreSQL
`[Insertar captura de las tablas Users, Destinations y Reservations en pgAdmin/DBeaver]`

---

## 5. Instrucciones básicas para ejecutar el proyecto

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/Kenflowx/jsonplaceholder-users-app.git
   cd jsonplaceholder-users-app
   ```
2. **Levantar PostgreSQL con Docker:**
   ```bash
   docker compose up -d
   ```
   *(Alternativa sin EF Core Migrations: ejecutar el script `database/schema_and_seed.sql` en la base de datos `kenflow_db`).*
3. **Ejecutar el backend (`http://localhost:5000`):**
   ```bash
   cd backend
   dotnet run
   ```
   *Al arrancar, las migraciones y los datos iniciales se aplican automáticamente.*
4. **Ejecutar el frontend (`http://localhost:5173`):**
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
5. Abrir `http://localhost:5173` en el navegador e iniciar sesión con las credenciales de prueba.

---

## 6. Credenciales de prueba

- **Correo electrónico:** `kenovit@example.com`
- **Contraseña:** `Admin123*`

*(También es posible crear nuevos usuarios desde la opción **Regístrate** en la pantalla de login).*
