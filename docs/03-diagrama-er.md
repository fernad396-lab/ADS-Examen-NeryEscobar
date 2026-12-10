# 3. Diagrama Entidad-Relación

Modelo de la base de datos `SalonBellezaDB`, generado por EF Core a partir de `SalonBellezaDatos/Models` y `SalonBellezaDatos/Mappings` (migración `20261208050032_Inicial`). Cada entidad corresponde a una tabla con el mismo nombre en singular.

## 3.1 Diagrama

```mermaid
erDiagram
    USUARIO {
        int Id PK
        nvarchar(100) NombreCompleto
        nvarchar(100) Correo UK
        nvarchar(250) PasswordHash
        nvarchar(30) Rol "Admin | Recepcionista"
        bit IsActive
    }

    ESPECIALIDAD {
        int Id PK
        nvarchar(60) Nombre
        nvarchar(200) Descripcion "nullable"
        bit IsActive
    }

    EMPLEADO {
        int Id PK
        nvarchar(20) Codigo UK
        nvarchar(100) Nombre
        nvarchar(20) Telefono "nullable"
        int EspecialidadId FK
        bit IsActive
    }

    HORARIO {
        int Id PK
        int EmpleadoId FK
        int DiaSemana "1=Lunes ... 7=Domingo"
        time HoraInicio
        time HoraFin
        bit IsActive
    }

    CATEGORIASERVICIO {
        int Id PK
        nvarchar(60) Nombre
        bit IsActive
    }

    SERVICIO {
        int Id PK
        nvarchar(20) Codigo UK
        nvarchar(75) Nombre
        nvarchar(500) Descripcion "nullable"
        decimal(18_2) Precio
        int DuracionMinutos
        int CategoriaId FK
        bit IsActive
    }

    CLIENTE {
        int Id PK
        nvarchar(100) Nombre
        nvarchar(20) Telefono
        nvarchar(100) Correo "nullable"
        datetime2 FechaRegistro
        bit IsActive
    }

    CITA {
        int Id PK
        int ClienteId FK
        int EmpleadoId FK
        date FechaCita
        time HoraInicio
        time HoraFin
        decimal(18_2) TotalPagar
        nvarchar(20) Estado "Solicitud | Confirmada | Completada | Cancelada"
    }

    DETALLECITA {
        int Id PK
        int CitaId FK
        int ServicioId FK
        decimal(18_2) PrecioAplicado
        int DuracionMinutos
    }

    PAGO {
        int Id PK
        int CitaId FK, UK
        datetime2 FechaPago
        decimal(18_2) MontoPagado
        nvarchar(30) MetodoPago "Efectivo | Tarjeta | Transferencia"
    }

    ESPECIALIDAD      ||--o{ EMPLEADO     : "clasifica"
    EMPLEADO          ||--o{ HORARIO      : "trabaja en"
    EMPLEADO          ||--o{ CITA         : "atiende"
    CLIENTE           ||--o{ CITA         : "solicita"
    CATEGORIASERVICIO ||--o{ SERVICIO     : "agrupa"
    CITA              ||--|{ DETALLECITA  : "incluye"
    SERVICIO          ||--o{ DETALLECITA  : "se presta en"
    CITA              ||--o| PAGO         : "se liquida con"
```

> `USUARIO` es independiente: controla el acceso al sistema (no tiene claves foráneas).

## 3.2 Relaciones

| Relación | Cardinalidad | FK | Al eliminar |
|---|---|---|---|
| Especialidad → Empleado | 1 : N | `Empleado.EspecialidadId` | Restrict |
| Empleado → Horario | 1 : N | `Horario.EmpleadoId` | Restrict |
| Empleado → Cita | 1 : N | `Cita.EmpleadoId` | Restrict |
| Cliente → Cita | 1 : N | `Cita.ClienteId` | Restrict |
| CategoriaServicio → Servicio | 1 : N | `Servicio.CategoriaId` | Restrict |
| Cita → DetalleCita (maestro-detalle) | 1 : N (mín. 1) | `DetalleCita.CitaId` | **Cascade** |
| Servicio → DetalleCita | 1 : N | `DetalleCita.ServicioId` | Restrict |
| Cita → Pago | 1 : 0..1 | `Pago.CitaId` (único) | Restrict |

`DetalleCita` resuelve la relación **muchos a muchos** entre `Cita` y `Servicio`, guardando además el precio y la duración vigentes al momento de agendar (histórico de precios).

## 3.3 Diccionario de datos resumido

| Tabla | Campo | Tipo | Restricción / descripción |
|---|---|---|---|
| Usuario | Correo | nvarchar(100) | Único. Login del sistema |
| Usuario | PasswordHash | nvarchar(250) | SHA-256 en hexadecimal |
| Usuario | Rol | nvarchar(30) | `Admin` o `Recepcionista` |
| Empleado | Codigo | nvarchar(20) | Único (ej. `EMP-001`) |
| Horario | DiaSemana | int | 1 (lunes) a 7 (domingo) |
| Servicio | Codigo | nvarchar(20) | Único (ej. `SRV-001`) |
| Servicio | Precio | decimal(18,2) | > 0 |
| Servicio | DuracionMinutos | int | 5 a 600 |
| Cita | HoraFin | time | HoraInicio + suma de duraciones del detalle |
| Cita | TotalPagar | decimal(18,2) | Suma de `PrecioAplicado` del detalle |
| Cita | Estado | nvarchar(20) | `Solicitud`, `Confirmada`, `Completada`, `Cancelada` |
| DetalleCita | PrecioAplicado | decimal(18,2) | Precio del servicio al agendar |
| Pago | MontoPagado | decimal(18,2) | Igual al `TotalPagar` de la cita |
| Pago | MetodoPago | nvarchar(30) | `Efectivo`, `Tarjeta`, `Transferencia` |
| (todas) | IsActive | bit | Borrado lógico (excepto Cita, DetalleCita y Pago) |

## 3.4 Datos semilla (`HasData`)

La migración inicial carga datos de prueba: 5 usuarios (2 Admin, 3 Recepcionistas, 1 inactivo), especialidades, empleados con sus horarios, categorías, servicios, clientes, 8 citas en distintos estados con su detalle y los pagos de las citas completadas.
