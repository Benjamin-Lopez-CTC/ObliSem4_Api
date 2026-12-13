# Memorias — API Backend (`ObliSem4Api`)

API REST en **.NET 10** con **Entity Framework Core**, **MySQL**, **JWT**, **Cloudinary** (archivos adjuntos), **SMTP** (recordatorios por correo) y **Firebase Admin** (notificaciones push FCM para la app móvil) para la plataforma **Memorias**.

---

## 1. Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Servidor **MySQL** en ejecución (ej. MySQL Server / MySQL Workbench)
- Herramienta CLI de EF Core instalada globalmente:
  ```powershell
  dotnet tool install --global dotnet-ef
  ```
  *(Si ya la tenías de una versión anterior de .NET, actualizala con `dotnet tool update --global dotnet-ef`).*

---

## 2. Configuración inicial (paso a paso)

### Paso 1: Clonar y entrar a la carpeta del proyecto C#
> **Importante:** Dentro de la raíz del repositorio existe la subcarpeta `ObliSem4Api/` que contiene `ObliSem4Api.csproj`, `Program.cs` y `.env.example`. **Todos los comandos `dotnet` deben ejecutarse dentro de esa subcarpeta** para que `DotNetEnv` encuentre el archivo `.env`.

```powershell
git clone <URL_DEL_REPOSITORIO_API>
cd ObliSem4Api/ObliSem4Api
```

### Paso 2: Configurar variables de entorno (`.env`)
Copiá el archivo `.env.example` y renombralo a **`.env`** dentro de `ObliSem4Api/ObliSem4Api/` (junto a `Program.cs`):

```env
ConnectionStrings__DefaultConnection="Server=localhost;Port=3306;Database=ObliSem4Db;User=root;Password=TU_PASSWORD;"

Jwt__Key=CLAVE_ALEATORIA_DE_AL_MENOS_32_CARACTERES
Jwt__Issuer=ObliSem4Api
Jwt__Audience=ObliSem4Client

Smtp__Host=smtp.gmail.com
Smtp__Port=587
Smtp__User=tu_correo@gmail.com
Smtp__Password=TU_APP_PASSWORD_DE_16_CARACTERES
Smtp__From=tu_correo@gmail.com

Cloudinary__CloudName=TU_CLOUD_NAME
Cloudinary__ApiKey=TU_API_KEY
Cloudinary__ApiSecret=TU_API_SECRET

# Opcional (solo necesario para enviar push FCM a la app móvil)
Firebase__CredentialsPath=C:\ruta\a\tu-firebase-service-account.json
```

Podés generar una clave segura para `Jwt__Key` con Node.js:
```powershell
node -e "console.log(require('crypto').randomBytes(32).toString('hex'))"
```
*(La API valida al iniciar que `Jwt__Key` exista y tenga al menos 32 caracteres).*

- **SMTP (Gmail):** `Smtp__Password` debe ser una **Contraseña de aplicación** de 16 caracteres generada en la cuenta de Google (requiere verificación en 2 pasos), no la contraseña normal. También se puede usar Mailtrap.
- **Cloudinary:** Creá una cuenta gratuita en [Cloudinary](https://cloudinary.com/) y copiá `Cloud Name`, `API Key` y `API Secret` desde el Dashboard.
- **Firebase Admin (opcional):** Descargá el JSON de *Service Account* desde Firebase Console y apuntá `Firebase__CredentialsPath` a ese archivo. Si no está configurado, la API inicia normalmente con el envío push deshabilitado (`Push deshabilitado` en el log).
- **Zona horaria:** Todas las fechas en MySQL se leen como UTC (`DateTimeKind.Utc`, serializadas con sufijo `Z`) y los correos de `DueTaskReminderService` se convierten automáticamente a hora de Uruguay (`UTC-3`).

### Paso 3: Restaurar paquetes y aplicar migraciones
Desde `ObliSem4Api/ObliSem4Api/`:

```powershell
dotnet restore
dotnet ef database update
```

Esto creará el esquema en MySQL junto con las **cuentas y datos de prueba iniciales** (alineados a diciembre de 2026).

---

## 3. Cómo ejecutar la API (según el cliente a utilizar)

> **Atención:** Ejecutar `dotnet run` a secas levanta únicamente el primer perfil (`http://localhost:5026`), lo cual **no sirve para la Web Blazor** (que requiere HTTPS en `7287`) **ni para un celular físico** (que requiere `0.0.0.0:5026`). Usá el comando correspondiente abajo:

### Opción A — Para la Web de Escritorio (`ObliSem4Desktop`, HTTPS)
La aplicación Blazor se conecta a `https://localhost:7287/`.

1. En una PC nueva, confiá primero en el certificado HTTPS de desarrollo de .NET (una sola vez):
   ```powershell
   dotnet dev-certs https --trust
   ```
2. Iniciá la API con el perfil `https` (desde `ObliSem4Api/ObliSem4Api/`):
   ```powershell
   dotnet run --launch-profile https
   ```
   - **HTTPS:** `https://localhost:7287`
   - **HTTP:** `http://localhost:5026`
   - **Swagger UI:** `https://localhost:7287/swagger` (o `http://localhost:5026/swagger`)

### Opción B — Para la App Móvil (`ObliSem4Mobile`, red local Wi-Fi / LAN o Emulador)
Para que un teléfono físico en la misma red Wi-Fi (o el emulador Android vía `10.0.2.2`) pueda conectarse sin redirecciones a un certificado `localhost` autofirmado, levantá la API escuchando en todas las interfaces HTTP (`0.0.0.0:5026`) desde `ObliSem4Api/ObliSem4Api/`:

- **PowerShell (Windows):**
  ```powershell
  $env:ASPNETCORE_ENVIRONMENT="Development"
  dotnet run --no-launch-profile --urls "http://0.0.0.0:5026"
  ```
- **CMD (Windows):**
  ```cmd
  set ASPNETCORE_ENVIRONMENT=Development && dotnet run --no-launch-profile --urls "http://0.0.0.0:5026"
  ```
- **Bash (macOS / Linux / Git Bash):**
  ```bash
  ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls "http://0.0.0.0:5026"
  ```

Verificá que la consola muestre: `Now listening on: http://0.0.0.0:5026`.

#### Abrir el puerto 5026 en el Firewall de Windows (una sola vez)
Si `http://<IP_LOCAL_DE_TU_PC>:5026/swagger` no abre desde el navegador del teléfono, ejecutá en **PowerShell como Administrador**:
```powershell
New-NetFirewallRule -DisplayName "ObliSem4Api 5026" -Direction Inbound -LocalPort 5026 -Protocol TCP -Action Allow
```
*(Obtené la IP local Wi-Fi de tu PC ejecutando `ipconfig` → `Dirección IPv4`, ej. `192.168.1.10`).*

---

## 4. Cuentas de prueba precargadas (Seed)

Al ejecutar `dotnet ef database update`, quedan listos para iniciar sesión los siguientes usuarios con proyectos, tareas, subtareas, zonas GPS y papelera precargados:

| Email | Contraseña | Rol | Tema inicial |
|---|---|---|---|
| `usuario1@email.com` | `Usuario123` | `User` | Claro (`light`) |
| `usuario2@email.com` | `Usuario123` | `User` | Oscuro (`dark`) |
| `admin1@email.com` | `Admin1234` | `Admin` | Claro (`light`) |

> Para probar el envío real de recordatorios por correo electrónico (48 h antes del vencimiento en tareas de prioridad `"high"`), registrá una cuenta nueva desde la app o la web usando un correo electrónico real propio.

---

## 5. Resumen de Endpoints

### Users (`/api/users`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `POST` | `/api/users/register` | Pública | Registrar usuario y obtener JWT |
| `POST` | `/api/users/login` | Pública | Iniciar sesión y obtener JWT (`403` si está bloqueado) |
| `GET` | `/api/users/me` | Bearer | Obtener datos del usuario en sesión |
| `PATCH` | `/api/users/theme` | Bearer | Cambiar tema (`"light"`, `"dark"` o `null`) |
| `GET` | `/api/users` | Admin | Listar todos los usuarios |
| `PATCH` | `/api/users/{id}/block` | Admin | Bloquear o desbloquear un usuario (`{ "isBlocked": true/false }`) |

### Projects (`/api/projects`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `GET` | `/api/projects` | Bearer | Listar proyectos del usuario (filtros y `sortBy`/`sortDesc`) |
| `GET` | `/api/projects/{id}` | Bearer | Obtener un proyecto por ID |
| `POST` | `/api/projects` | Bearer | Crear proyecto |
| `PATCH` | `/api/projects/{id}/color?color=blue` | Bearer | Cambiar color del proyecto (omitir `color` para `null`) |
| `PATCH` | `/api/projects/{id}/status` | Bearer | Cambiar estado (`Pendiente`, `En progreso`, `Completado`, `Archivado`) |
| `DELETE` | `/api/projects/{id}` | Bearer | Soft delete (enviar a papelera) |
| `PATCH` | `/api/projects/{id}/restore` | Bearer | Restaurar proyecto desde la papelera |
| `GET` | `/api/projects/admin` | Admin | Listar todos los proyectos |
| `DELETE` | `/api/projects/{id}/hard` | Admin | Borrado definitivo en base de datos |

### Tasks (`/api/tasks`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `GET` | `/api/tasks` | Bearer | Listar tareas paginadas con filtros, búsqueda y `sortBy`/`sortDesc` |
| `GET` | `/api/tasks/{id}` | Bearer | Obtener una tarea por ID (incluye `subtasks`) |
| `POST` | `/api/tasks` | Bearer | Crear tarea (soporta zona geográfica y subtareas opcionales) |
| `PATCH` | `/api/tasks/{id}/complete` | Bearer | Alternar tarea completada/pendiente (valida radio GPS con Haversine al completar) |
| `PATCH` | `/api/tasks/{taskId}/subtasks/{subtaskId}/toggle` | Bearer | Alternar estado completado/pendiente de una subtarea |
| `POST` | `/api/tasks/{id}/attachment` | Bearer | Subir archivo adjunto único a Cloudinary (`form-data`, clave `file`, máx. 10 MB) |
| `DELETE` | `/api/tasks/{id}` | Bearer | Soft delete (enviar a papelera) |
| `PATCH` | `/api/tasks/{id}/restore` | Bearer | Restaurar tarea desde la papelera |
| `GET` | `/api/tasks/admin` | Admin | Listar tareas paginadas globales (incluye `creatorEmail` y filtro `userId`) |
| `DELETE` | `/api/tasks/{id}/hard` | Admin | Borrado definitivo en BD y eliminación del adjunto en Cloudinary |

### Dashboard (`/api/dashboard`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `GET` | `/api/dashboard` | Bearer | Resumen del usuario: tareas de hoy, próximas (7 días), vencidas y estadísticas |
