# 1. Requisitos del sistema

## 1.1 Alcance

El sistema **Salón de Belleza** gestiona la agenda de citas, el catálogo de servicios, el personal y la caja de un salón. Está formado por una API REST en .NET 10 (3 capas) y una aplicación cliente .NET MAUI para Windows y Android.

**Actores:** `Admin` (administrador del salón) y `Recepcionista`. Ambos son registros de la entidad **Usuario** con el campo `Rol`.

## 1.2 Requisitos funcionales

### Acceso y usuarios

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-01 | El sistema debe permitir iniciar sesión con correo y contraseña; las contraseñas se almacenan con hash SHA-256. | Alta | `POST api/usuario/login` |
| RF-02 | El sistema debe permitir crear una cuenta indicando nombre completo, correo único, contraseña (mín. 6 caracteres) y rol (`Admin` o `Recepcionista`). | Alta | `POST api/usuario` |
| RF-03 | El sistema debe impedir el acceso a usuarios inactivos. | Alta | `POST api/usuario/login` |
| RF-04 | El administrador debe poder listar, editar (incluido cambio de contraseña) y desactivar usuarios. | Media | `GET/PUT/DELETE api/usuario/{id}` |
| RF-05 | El usuario debe poder cerrar sesión desde cualquier pantalla. | Alta | — (cliente) |

### Clientes

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-06 | Registrar clientes con nombre, teléfono (obligatorios) y correo (opcional). | Alta | `POST api/cliente` |
| RF-07 | Buscar clientes por nombre o teléfono. | Alta | `GET api/cliente?nombre=&telefono=` |
| RF-08 | Editar los datos de un cliente y activarlo/desactivarlo. | Media | `PUT api/cliente/{id}` |
| RF-09 | Desactivar un cliente (borrado lógico) previa confirmación. | Media | `DELETE api/cliente/{id}` |

### Personal

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-10 | Gestionar (CRUD) especialidades; no se puede desactivar una especialidad con empleados activos. | Media | `api/especialidad` |
| RF-11 | Gestionar empleados con código único, nombre, teléfono y especialidad; no se puede desactivar un empleado con citas pendientes. | Alta | `api/empleado` |
| RF-12 | Registrar horarios semanales por empleado (día 1=lunes … 7=domingo, hora inicio < hora fin) y filtrarlos por empleado. | Alta | `api/horario?empleadoId=` |

### Catálogo

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-13 | Gestionar categorías de servicio; no se puede desactivar una categoría con servicios activos. | Media | `api/categoriaservicio` |
| RF-14 | Gestionar servicios con código único, nombre, descripción, precio (> 0), duración (5–600 min) y categoría. | Alta | `api/servicio` |
| RF-15 | Filtrar servicios por categoría. | Media | `GET api/servicio?categoriaId=` |

### Citas

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-16 | Agendar una cita para un cliente activo, con un empleado activo, en una fecha no pasada, con uno o más servicios (maestro-detalle). | Alta | `POST api/cita` |
| RF-17 | Calcular automáticamente la hora de fin (suma de duraciones) y el total a pagar (suma de precios) guardando el precio aplicado en cada detalle. | Alta | `POST api/cita` |
| RF-18 | Validar que la cita quede dentro del horario del empleado y que no se cruce con otra cita no cancelada del mismo empleado. | Alta | `POST/PUT api/cita` |
| RF-19 | Consultar la agenda filtrando por fecha, estado y empleado. | Alta | `GET api/cita?fecha=&estado=&empleadoId=` |
| RF-20 | Confirmar una cita en estado `Solicitud`. | Alta | `PATCH api/cita/{id}/confirmar` |
| RF-21 | Reprogramar una cita (empleado, fecha, hora y servicios) mientras no esté Completada ni Cancelada. | Media | `PUT api/cita/{id}` |
| RF-22 | Cancelar una cita que no esté Completada. | Alta | `PATCH api/cita/{id}/cancelar` |
| RF-23 | Ver el detalle de una cita con sus servicios, total y estado de pago. | Alta | `GET api/cita/{id}` |

### Pagos y reportes

| ID | Requisito | Prioridad | Endpoint |
|---|---|---|---|
| RF-24 | Registrar el pago de una cita (Efectivo, Tarjeta o Transferencia) por el total de la cita; la cita pasa a `Completada`. No se paga una cita cancelada o ya pagada. | Alta | `POST api/pago` |
| RF-25 | Consultar los pagos de un día (corte de caja) con totales por método. | Alta | `GET api/pago?fecha=` |
| RF-26 | Generar el reporte de ventas por empleado en un rango de fechas: citas totales, completadas, canceladas, pendientes, servicios realizados e ingresos. | Alta | `GET api/reporte/ventas-por-empleado?desde=&hasta=` |
| RF-27 | Mostrar un dashboard con citas del día, pendientes de confirmar, ingresos del día y clientes activos. | Media | (combina `cita`, `pago`, `cliente`) |

## 1.3 Requisitos no funcionales

| ID | Categoría | Requisito |
|---|---|---|
| RNF-01 | Arquitectura | Backend en 3 capas (API · Lógica · Datos) con inyección de dependencias; cliente MAUI con patrón MVVM. |
| RNF-02 | Plataforma | La app debe funcionar en **Windows** y **Android** con diseño responsivo (menú fijo en escritorio, deslizable en móvil). |
| RNF-03 | Tecnología | .NET 10, EF Core 10 con SQL Server, .NET MAUI, CommunityToolkit.Mvvm. |
| RNF-04 | Seguridad | Contraseñas con hash SHA-256; comunicación por HTTPS (`https://localhost:7027`); CORS configurado. (JWT queda fuera del alcance actual.) |
| RNF-05 | Integridad | Borrado lógico (`IsActive`) para conservar el historial; claves foráneas con `Restrict` y códigos/correos únicos. |
| RNF-06 | Usabilidad | Validación en el cliente de campos obligatorios, numéricos, correos, teléfonos y fechas; confirmación antes de desactivar, cancelar o cobrar; mensajes claros de éxito y error. |
| RNF-07 | Manejo de errores | La API responde errores uniformes `{ status, mensaje }` (400/404/500) mediante `ExceptionMiddleware`; la app los muestra como `ApiException`. |
| RNF-08 | Rendimiento | Las consultas de listado deben responder en menos de 2 s con los datos de prueba; el dashboard carga sus fuentes en paralelo. |
| RNF-09 | Diseño | Interfaz con identidad visual consistente (tema oscuro "Noir Rosé"), contraste alto (texto principal > 15:1), badges de estado con colores semánticos e indicadores de carga. |
| RNF-10 | Mantenibilidad | Rutas REST en singular (`api/[controller]`), DTOs separados de entidades y documentación Swagger. |
| RNF-11 | Portabilidad | La cadena de conexión se configura en `SalonBelleza.Api/appsettings.json`; la base se crea con migraciones de EF Core y datos semilla. |

## 1.4 Reglas de negocio

| ID | Regla |
|---|---|
| RN-01 | Estados de cita: `Solicitud` (pendiente) → `Confirmada` → `Completada`; o `Cancelada` desde Solicitud/Confirmada. |
| RN-02 | Una cita se completa únicamente al registrar su pago. |
| RN-03 | El monto pagado es igual al `TotalPagar` de la cita. |
| RN-04 | Una cita no puede pasar de la medianoche. |
| RN-05 | Roles válidos: `Admin`, `Recepcionista`. Métodos de pago válidos: `Efectivo`, `Tarjeta`, `Transferencia`. |
