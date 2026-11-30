# ObliSem4Api

API REST en **.NET 10** con **Entity Framework Core** y **MySQL** para la gestión de usuarios, proyectos y tareas con autenticación JWT.

---

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Servidor **MySQL** en ejecución (ej. MySQL Server / MySQL Workbench)
- Herramienta CLI de EF Core (si no está instalada):
  ```bash
  dotnet tool install --global dotnet-ef
  ```
- **Postman** (o cualquier cliente HTTP) para probar los endpoints

---

## Configuración inicial

### 1. Clonar el repositorio
```bash
git clone <URL_DEL_REPOSITORIO>
cd ObliSem4Api
```

### 2. Configurar variables de entorno (`.env`)
Copiá el archivo de ejemplo `ObliSem4Api/.env.example` y renombralo a **`ObliSem4Api/.env`** (debe quedar dentro de la carpeta del proyecto, junto a `Program.cs`):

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
```

Podés generar una clave segura para `Jwt__Key` con:
```bash
node -e "console.log(require('crypto').randomBytes(32).toString('hex'))"
```
*(La API valida al iniciar que `Jwt__Key` exista y tenga al menos 32 caracteres).*

> **Configuración SMTP (correo):** Si usás Gmail, `Smtp__Password` debe ser una **Contraseña de aplicación** (App Password de 16 caracteres, generada desde la cuenta de Google con verificación en 2 pasos activada), no la contraseña normal de la cuenta. También podés usar un servicio de pruebas como Mailtrap.
>
> **Configuración Cloudinary (archivos adjuntos):** Creá una cuenta gratuita en [Cloudinary](https://cloudinary.com/) y copiá `Cloud Name`, `API Key` y `API Secret` desde el Dashboard en el archivo `.env`.

### 3. Restaurar paquetes y aplicar migraciones
Desde la carpeta del proyecto (`ObliSem4Api/`):
```bash
cd ObliSem4Api
dotnet restore
dotnet ef database update
```
Esto creará la base de datos, las tablas y los datos de prueba iniciales.

### 4. Ejecutar la API
```bash
dotnet run
```
La API quedará disponible en:
- **HTTP:** `http://localhost:5026`
- **HTTPS:** `https://localhost:7287` *(si Postman rechaza el certificado de desarrollo, usá HTTP o desactivá SSL verification en Settings).*
- **Swagger UI (solo en desarrollo):** `http://localhost:5026/swagger`

---

## Cómo probar la API en Postman

> **Nota sobre los usuarios seed:** Los usuarios precargados (`juan@gmail.com`, `maria@gmail.com`, `admin@gmail.com`) tienen hashes de prueba (`HASH_PRUEBA_*`), por lo que no sirven para iniciar sesión. Para probar, **registrá un usuario nuevo primero**.

### Paso 1: Registrarse y obtener un token
- `POST http://localhost:5026/api/users/register`
- Body (`raw` → `JSON`):
  ```json
  {
    "email": "usuario@gmail.com",
    "password": "Password123"
  }
  ```
- Copiá el campo `token` de la respuesta (`201 Created`).

### Paso 2: Usar el token en endpoints protegidos
En Postman, en los endpoints que requieren autenticación, ir a la pestaña **Authorization → Bearer Token** y pegar el `token`.

### Paso 3: Probar endpoints de Administrador (opcional)
1. En MySQL, cambiá el rol del usuario registrado a `Admin`:
   ```sql
   UPDATE Users SET Role = 'Admin' WHERE Email = 'usuario@gmail.com';
   ```
2. Volvé a hacer `POST /api/users/login` para obtener un **nuevo token** con el rol actualizado.

### Paso 4: Probar recordatorios por correo (tareas de prioridad alta)
Al iniciar la API (y luego cada 15 minutos), un servicio en segundo plano (`DueTaskReminderService`) busca tareas con prioridad `"high"`, sin completar, que venzan dentro de las próximas **48 horas** y con `DueEmailSent = false`. Por cada una envía un único correo al email del usuario y marca `DueEmailSent = true`.

Para probarlo:
1. Registrá un usuario con un correo real al que tengas acceso (o configurá Mailtrap en `.env`).
2. Creá una tarea con `POST /api/tasks`, `"priority": "high"` y un `"dueDate"` dentro de los próximos 2 días.
3. Reiniciá la API para disparar la verificación inicial de inmediato y revisá tu bandeja de entrada (y la consola de la API).

### Paso 5: Probar archivos adjuntos y validación por zona en tareas
- **Adjuntar archivo (Cloudinary):** `POST http://localhost:5026/api/tasks/{id}/attachment` con Bearer token → Body → **form-data** → clave `file` (tipo **File**, hasta 10 MB, cualquier tipo de archivo). Cada tarea admite un único adjunto y no se puede modificar una vez subido.
- **Completar tarea con zona geográfica:** `PATCH http://localhost:5026/api/tasks/{id}/complete` enviando `{ "zoneLatitude": ..., "zoneLongitude": ... }`. Si la ubicación está fuera del radio definido devuelve `403 Forbidden`; si está dentro (o la tarea no tiene zona, incluso con body vacío) devuelve `204 No Content`.

---

## Endpoints disponibles

### Users (`/api/users`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `POST` | `/api/users/register` | Pública | Registrar usuario y obtener JWT |
| `POST` | `/api/users/login` | Pública | Iniciar sesión y obtener JWT |
| `GET` | `/api/users/me` | Bearer | Obtener datos del usuario en sesión |
| `PATCH` | `/api/users/theme` | Bearer | Cambiar tema (`"light"`, `"dark"` o `null`) |
| `GET` | `/api/users` | Admin | Listar todos los usuarios |

### Projects (`/api/projects`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `GET` | `/api/projects` | Bearer | Listar proyectos del usuario (soporta filtros y `sortBy`/`sortDesc` por query) |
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
| `GET` | `/api/tasks` | Bearer | Listar tareas paginadas del usuario con filtros opcionales por query |
| `GET` | `/api/tasks/{id}` | Bearer | Obtener una tarea por ID |
| `POST` | `/api/tasks` | Bearer | Crear tarea (soporta zona geográfica y lista de subtareas opcionales) |
| `PATCH` | `/api/tasks/{id}/complete` | Bearer | Marcar tarea como completada (valida distancia con Haversine si tiene zona) |
| `PATCH` | `/api/tasks/{taskId}/subtasks/{subtaskId}/toggle` | Bearer | Alternar estado completado/pendiente de una subtarea |
| `POST` | `/api/tasks/{id}/attachment` | Bearer | Subir archivo adjunto único a Cloudinary (`form-data`, clave `file`, máx. 10 MB) |
| `DELETE` | `/api/tasks/{id}` | Bearer | Soft delete (enviar a papelera) |
| `PATCH` | `/api/tasks/{id}/restore` | Bearer | Restaurar tarea desde la papelera |
| `GET` | `/api/tasks/admin` | Admin | Listar tareas paginadas de todos los usuarios (incluye `creatorEmail` y filtro por `userId`) |
| `DELETE` | `/api/tasks/{id}/hard` | Admin | Borrado definitivo en base de datos y eliminación del adjunto en Cloudinary |

### Dashboard (`/api/dashboard`)
| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| `GET` | `/api/dashboard` | Bearer | Resumen del usuario: tareas de hoy, próximas (7 días), vencidas y estadísticas (`completed`, `pending`, `overdue`, `onTimePercent`) |