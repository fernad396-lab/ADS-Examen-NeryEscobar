# 💅 Salón de Belleza — Sistema de Citas y Punto de Venta

| | |
|---|---|
| **Sistema** | Salón de Belleza (`ADS-Examen-NeryEscobar`) |
| **Estudiante** | Nery Fernando Escobar Mejia |
| **Número de cuenta** | `123390072` |
| **Asignatura** | Análisis y Diseño de Sistemas (ADS) |

---

## 1. Problema que resuelve

Muchos salones de belleza todavía agendan en cuadernos o por mensajes, lo que provoca **citas duplicadas**, estilistas con dos clientes a la misma hora, cobros sin registro y cero visibilidad de cuánto vende cada empleado.

Este sistema centraliza la operación diaria del salón:

- **Agenda de citas** con validación del horario del empleado y de choques de agenda.
- **Catálogo** de servicios por categoría, con precio y duración.
- **Equipo**: empleados, especialidades y horarios semanales.
- **Caja**: registro de pagos (efectivo, tarjeta o transferencia) y corte del día.
- **Reportes** de ventas por empleado en un rango de fechas.
- **Usuarios** con roles `Admin` y `Recepcionista`.

## 2. Arquitectura

Arquitectura en **3 capas** en el backend + cliente multiplataforma **.NET MAUI**:

```
┌───────────────────────────────┐        HTTPS / JSON         ┌──────────────────────────────────────────────┐
│  SalonBellaza.App (.NET MAUI) │  ───────────────────────▶   │  SalonBelleza.Api   (Presentación / REST)    │
│  MVVM: Views · ViewModels ·   │  https://localhost:7027/    │  Controllers · ExceptionMiddleware · Swagger │
│  Services (HttpClient)        │                             ├──────────────────────────────────────────────┤
│  Windows · Android            │                             │  SalonBelleza.Logica (Negocio)               │
└───────────────────────────────┘                             │  Services · DTOs · Reglas · Excepciones      │
                                                              ├──────────────────────────────────────────────┤
                                                              │  SalonBellezaDatos (Acceso a datos)          │
                                                              │  EF Core · AppDbContext · Mappings · Seed    │
                                                              └───────────────────────┬──────────────────────┘
                                                                                      │
                                                                           SQL Server (SalonBellezaDB)
```

Detalle completo en [`docs/04-arquitectura.md`](docs/04-arquitectura.md).

## 3. Tecnologías y versiones

| Capa | Tecnología | Versión |
|---|---|---|
| Backend | .NET / ASP.NET Core Web API | **.NET 10** (`net10.0`) |
| ORM | Entity Framework Core + SqlServer | 10.0.15 |
| Documentación API | Swashbuckle (Swagger UI) + OpenAPI | 10.3.1 / 10.0.14 |
| Base de datos | SQL Server (Express / Developer / LocalDB) | 2019 o superior |
| Frontend | .NET MAUI (Windows y Android) | .NET 10 (`net10.0-android`, `net10.0-windows10.0.19041.0`) |
| MVVM | CommunityToolkit.Mvvm | 8.4.2 |

### Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **SQL Server** (Express, Developer o LocalDB) y, opcionalmente, SQL Server Management Studio.
- Herramienta de EF Core: `dotnet tool install --global dotnet-ef`
- **Workload de .NET MAUI**: `dotnet workload install maui` (o Visual Studio con la carga de trabajo *Desarrollo de interfaz de usuario de aplicaciones multiplataforma de .NET*).
- Para Android: emulador o dispositivo con Android 5.0 (API 21) o superior.

## 4. Instalación y ejecución

### 4.1 Clonar

```bash
git clone https://github.com/fernad396-lab/ADS-Examen-NeryEscobar.git
```

```bash
cd ADS-Examen-NeryEscobar
```

### 4.2 Backend (API)

1. **Cadena de conexión.** Edita `SalonBelleza.Api/appsettings.json` (ruta completa: `backend/SalonBelleza.Api/SalonBelleza.Api/appsettings.json`). Cadena recomendada:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=SalonBellezaDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

   > Con SQL Express usa `Server=localhost\\SQLEXPRESS` y con LocalDB `Server=(localdb)\\MSSQLLocalDB` (en JSON la barra invertida se escribe doble).

2. **Crear la base de datos** (aplica la migración `Inicial` con los datos de prueba `HasData()`). Desde la carpeta de la solución backend (`backend/SalonBelleza.Api`):

   ```bash
   dotnet ef database update --project SalonBelleza.Datos --startup-project SalonBelleza.Api
   ```

   > En este repositorio la carpeta del proyecto de datos se llama `SalonBellezaDatos`. Si el comando anterior no encuentra el proyecto, usa:
   > `dotnet ef database update --project SalonBellezaDatos --startup-project SalonBelleza.Api`

3. **Ejecutar la API** con el perfil HTTPS (puerto **7027**):

   ```bash
   dotnet dev-certs https --trust
   ```

   ```bash
   dotnet run --project SalonBelleza.Api --launch-profile https
   ```

4. Abre **Swagger**: <https://localhost:7027/swagger>

### 4.3 Frontend (.NET MAUI)

La app apunta a `https://localhost:7027/` (archivo `frontend/SalonBellaza.App/SalonBellaza.App/Config/EnvironmentConfig.cs`). En el **emulador Android** se usa automáticamente `https://10.0.2.2:7027/` (la IP con la que el emulador ve tu PC) y, solo en Debug, se acepta el certificado de desarrollo de esa máquina.

- **Visual Studio:** abre `frontend/SalonBellaza.App/SalonBellaza.App.slnx`, elige *Windows Machine* o un emulador Android y presiona **F5** (con la API ya corriendo).
- **Línea de comandos** (desde `frontend/SalonBellaza.App/SalonBellaza.App`):

  ```bash
  dotnet build -t:Run -f net10.0-windows10.0.19041.0
  ```

  ```bash
  dotnet build -t:Run -f net10.0-android
  ```

### 4.4 Usuarios de prueba (seed)

| Rol | Correo | Contraseña |
|---|---|---|
| Admin | `admin@salonbelleza.com` | `Admin123*` |
| Admin | `gzelaya@salonbelleza.com` | `Admin123*` |
| Recepcionista | `dflores@salonbelleza.com` | `Recep123*` |

También puedes crear una cuenta nueva desde **Crear cuenta** en la pantalla de login.

## 5. Funcionalidades de la app MAUI

- **Login moderno**, **Crear cuenta** y **Cerrar sesión** (pie del menú lateral o botón *Salir* del dashboard).
- **Dashboard**: saludo, avance del día, KPIs (citas de hoy, pendientes, ingresos del día, clientes activos), accesos rápidos y agenda de hoy.
- **CRUD completo** de Clientes, Empleados, Especialidades, Categorías, Servicios, Horarios y Usuarios (solo Admin), con búsqueda y filtros, confirmación antes de desactivar y validaciones de campos obligatorios, numéricos, correo, teléfono y fechas.
- **Citas**: filtros por fecha, estado y empleado; formulario maestro-detalle con selección múltiple de servicios y total en vivo; detalle con acciones **Confirmar**, **Reprogramar**, **Cancelar** y **Registrar pago**.
- **Pagos**: corte de caja por día con totales por método de pago.
- **Reporte combinado** de ventas por empleado (citas + servicios + pagos + empleados + especialidades) con ranking y barras de progreso.
- **Diseño "Noir Rosé"**: tema oscuro con oro rosa, champagne y lavanda; tarjetas redondeadas, badges de estado semánticos (Pendiente, Confirmada, Completada, Cancelada, Activo/Inactivo), indicadores de carga y diseño responsivo (Windows con menú fijo, Android con menú deslizable).

## 6. Endpoints principales de la API

Todas las rutas están en **singular** (`api/[controller]`).

| Recurso | Método | Ruta | Descripción |
|---|---|---|---|
| Usuario | `POST` | `/api/usuario/login` | Iniciar sesión |
| Usuario | `GET` · `POST` | `/api/usuario` | Listar · Crear cuenta |
| Usuario | `GET` · `PUT` · `DELETE` | `/api/usuario/{id}` | Obtener · Editar · Desactivar |
| Cliente | `GET` | `/api/cliente?nombre=&telefono=` | Listar / buscar |
| Cliente | `POST` · `GET/PUT/DELETE` | `/api/cliente` · `/api/cliente/{id}` | CRUD |
| Empleado | `GET` · `POST` · `GET/PUT/DELETE` | `/api/empleado` · `/api/empleado/{id}` | CRUD |
| Especialidad | `GET` · `POST` · `GET/PUT/DELETE` | `/api/especialidad` · `/api/especialidad/{id}` | CRUD |
| CategoriaServicio | `GET` · `POST` · `GET/PUT/DELETE` | `/api/categoriaservicio` · `/api/categoriaservicio/{id}` | CRUD |
| Servicio | `GET` | `/api/servicio?categoriaId=` | Listar / filtrar por categoría |
| Servicio | `POST` · `GET/PUT/DELETE` | `/api/servicio` · `/api/servicio/{id}` | CRUD |
| Horario | `GET` | `/api/horario?empleadoId=` | Listar / filtrar por empleado |
| Horario | `POST` · `GET/PUT/DELETE` | `/api/horario` · `/api/horario/{id}` | CRUD |
| Cita | `GET` | `/api/cita?fecha=yyyy-MM-dd&estado=&empleadoId=` | Agenda con filtros |
| Cita | `POST` | `/api/cita` | Crear cita con sus servicios (maestro-detalle) |
| Cita | `GET` · `PUT` | `/api/cita/{id}` | Detalle · Reprogramar |
| Cita | `PATCH` | `/api/cita/{id}/confirmar` | Confirmar |
| Cita | `PATCH` | `/api/cita/{id}/cancelar` | Cancelar |
| Pago | `GET` | `/api/pago?fecha=yyyy-MM-dd` | Pagos / corte de caja |
| Pago | `POST` · `GET` | `/api/pago` · `/api/pago/{id}` | Registrar pago (cita → Completada) · Detalle |
| Reporte | `GET` | `/api/reporte/ventas-por-empleado?desde=&hasta=` | Ventas por empleado |

Los `DELETE` realizan **desactivación lógica** (`IsActive = false`). Además, `DELETE /api/{entidad}/{id}/permanente` (cliente, empleado, especialidad, categoriaservicio, servicio, horario, usuario) elimina definitivamente el registro **solo si no tiene registros relacionados**; si los tiene, responde 400 y se debe desactivar. En la app, Eliminar y Desactivar solo los ve el **Admin**; el Recepcionista accede a Inicio, Citas, Pagos y Clientes. Los errores se devuelven como `{ "status": 400, "mensaje": "..." }` y la app los muestra con `ApiException`.

## 7. Documentación

| Documento | Contenido |
|---|---|
| [`docs/01-requisitos.md`](docs/01-requisitos.md) | Requisitos funcionales y no funcionales |
| [`docs/02-casos-de-uso.md`](docs/02-casos-de-uso.md) | Actores, diagrama y especificación de casos de uso |
| [`docs/03-diagrama-er.md`](docs/03-diagrama-er.md) | Diagrama Entidad-Relación y diccionario de datos |
| [`docs/04-arquitectura.md`](docs/04-arquitectura.md) | Diagrama de arquitectura, capas y flujo de una petición |

## 8. Tablero de Trello

Tablero del proyecto **ADS-SalonBelleza**:

> 🔗 **Enlace a Trello:** `https://trello.com/invite/b/6b18dc2001b0801518e208b1/ATTIe824f444a834ebd0039b34e3f18b30c5280C8D68/ads-salonbelleza`

## 9. Capturas de pantalla

Guarda las imágenes en `docs/capturas/` con estos nombres. Cuando las tengas, quita las comillas invertidas de cada celda para que se muestren.

| Pantalla | Captura |
|---|---|
| Login | `![Login](docs/capturas/01-login.png)` |
| Crear cuenta | `![Crear cuenta](docs/capturas/02-crear-cuenta.png)` |
| Dashboard | `![Dashboard](docs/capturas/03-dashboard.png)` |
| Citas (agenda y filtros) | `![Citas](docs/capturas/04-citas.png)` |
| Nueva cita | `![Nueva cita](docs/capturas/05-nueva-cita.png)` |
| Detalle de cita | `![Detalle de cita](docs/capturas/06-detalle-cita.png)` |
| Pagos / corte de caja | `![Pagos](docs/capturas/07-pagos.png)` |
| Reporte de ventas por empleado | `![Reporte](docs/capturas/08-reporte.png)` |
| Clientes | `![Clientes](docs/capturas/09-clientes.png)` |
| Swagger de la API | `![Swagger](docs/capturas/10-swagger.png)` |

## 10. Estructura del repositorio

```
ADS-Examen-NeryEscobar/
├── backend/SalonBelleza.Api/
│   ├── SalonBelleza.Api/        # Controllers, middleware, Program.cs, appsettings.json
│   ├── SalonBelleza.Logica/     # Services, DTOs, reglas de negocio, constantes
│   └── SalonBellezaDatos/       # AppDbContext, Models, Mappings, Migrations (seed)
├── frontend/SalonBellaza.App/SalonBellaza.App/
│   ├── Models/ · Models/Requests/
│   ├── Services/ · Services/Interface/
│   ├── ViewModels/ · View/
│   ├── Converters/ · Helpers/ · Config/
│   └── Resources/Styles/        # Colors.xaml, Styles.xaml (tema Noir Rosé)
└── docs/                        # Requisitos, casos de uso, ER, arquitectura, capturas
```
