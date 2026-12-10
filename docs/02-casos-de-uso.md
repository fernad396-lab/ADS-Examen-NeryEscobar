# 2. Casos de uso

## 2.1 Actores

| Actor | Descripción |
|---|---|
| **Recepcionista** | Atiende a los clientes: agenda, confirma, reprograma y cancela citas, registra pagos y mantiene el directorio de clientes. |
| **Admin** | Tiene todos los permisos de la recepcionista y además administra catálogo, personal, horarios, usuarios y reportes. |
| **Visitante** | Persona sin sesión que puede iniciar sesión o crear una cuenta. |

## 2.2 Diagrama general

```mermaid
flowchart LR
    V([Visitante])
    R([Recepcionista])
    A([Admin])

    subgraph Sistema["Sistema Salón de Belleza"]
        CU01((CU-01 Iniciar sesión))
        CU02((CU-02 Crear cuenta))
        CU03((CU-03 Cerrar sesión))
        CU04((CU-04 Ver dashboard))
        CU05((CU-05 Gestionar clientes))
        CU06((CU-06 Agendar cita))
        CU07((CU-07 Consultar agenda))
        CU08((CU-08 Confirmar cita))
        CU09((CU-09 Reprogramar cita))
        CU10((CU-10 Cancelar cita))
        CU11((CU-11 Registrar pago))
        CU12((CU-12 Corte de caja))
        CU13((CU-13 Gestionar servicios y categorías))
        CU14((CU-14 Gestionar empleados y especialidades))
        CU15((CU-15 Gestionar horarios))
        CU16((CU-16 Reporte de ventas por empleado))
        CU17((CU-17 Gestionar usuarios))
    end

    V --> CU01
    V --> CU02
    R --> CU03 & CU04 & CU05 & CU06 & CU07 & CU08 & CU09 & CU10 & CU11 & CU12
    A --> CU13 & CU14 & CU15 & CU16 & CU17
    A -. hereda .-> R
    CU11 -. include .-> CU07
    CU06 -. include .-> CU15
```

## 2.3 Especificación de casos de uso principales

### CU-01 Iniciar sesión

| Campo | Detalle |
|---|---|
| Actor | Visitante (Admin / Recepcionista) |
| Precondición | El usuario existe y está activo. |
| Flujo principal | 1. El usuario abre la app y ve la pantalla de Login. 2. Ingresa correo y contraseña. 3. La app valida formato de correo y campos obligatorios. 4. Envía `POST api/usuario/login`. 5. La API verifica el hash de la contraseña y devuelve el usuario. 6. La app guarda la sesión, muestra su nombre y rol en el menú y abre el Dashboard. |
| Flujos alternos | 3a. Campos vacíos o correo inválido → mensaje "Revisa el formulario". 5a. Credenciales incorrectas → "Correo o contraseña incorrectos." 5b. Usuario inactivo → "El usuario está inactivo." 5c. API apagada → "Sin conexión". |
| Postcondición | Sesión iniciada; el menú "Usuarios" solo es visible para Admin. |

### CU-02 Crear cuenta

| Campo | Detalle |
|---|---|
| Actor | Visitante |
| Flujo principal | 1. En Login pulsa "Crear cuenta". 2. Ingresa nombre, correo, contraseña y confirmación (la cuenta siempre se crea como `Recepcionista`; el Admin asigna roles desde Usuarios). 3. La app valida (correo, ≥ 6 caracteres, contraseñas iguales). 4. `POST api/usuario`. 5. Mensaje de éxito y regreso al Login. |
| Flujos alternos | 4a. Correo repetido → "Ya existe un usuario con el correo …". |

### CU-06 Agendar cita

| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Precondición | Existen clientes, empleados con horario y servicios activos. |
| Flujo principal | 1. En Citas o Dashboard pulsa "Nueva cita". 2. Elige cliente y empleado. 3. Elige fecha (no pasada) y hora de inicio. 4. Marca uno o varios servicios; la app muestra el total y la hora de fin estimada. 5. Pulsa "Guardar cita" → `POST api/cita`. 6. La API valida horario del empleado y choques, calcula total y hora fin y crea la cita en estado `Solicitud` junto con su detalle. 7. La app muestra el resumen de la cita creada. |
| Flujos alternos | 4a. Sin servicios → validación. 6a. Fuera del horario del empleado → "El empleado no trabaja ese día o la cita queda fuera de su horario." 6b. Choque → "El empleado ya tiene otra cita entre …". |
| Postcondición | Cita registrada con estado Pendiente (Solicitud). |

### CU-08 / CU-09 / CU-10 Confirmar, reprogramar o cancelar cita

| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Flujo principal | 1. Abre el detalle de la cita. 2. La app muestra solo las acciones permitidas por el estado. 3a. **Confirmar** → confirmación → `PATCH api/cita/{id}/confirmar`. 3b. **Reprogramar** → formulario con datos actuales → `PUT api/cita/{id}`. 3c. **Cancelar** → confirmación → `PATCH api/cita/{id}/cancelar`. 4. Mensaje de éxito y recarga del detalle. |
| Reglas | Solo se confirma una `Solicitud`; no se modifica ni cancela una cita `Completada` o `Cancelada`. |

### CU-11 Registrar pago

| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Flujo principal | 1. Desde Pagos, Dashboard o el detalle de la cita pulsa "Cobrar". 2. Selecciona la cita (solo aparecen las pendientes de cobro) y el método de pago. 3. La app muestra el resumen y pide confirmación. 4. `POST api/pago`. 5. La API registra el pago por el total y marca la cita como `Completada`. 6. Mensaje con número de pago y monto. |
| Flujos alternos | 4a. Cita cancelada o ya pagada → mensaje de error de negocio. |

### CU-12 Corte de caja

| Campo | Detalle |
|---|---|
| Actor | Recepcionista / Admin |
| Flujo principal | 1. Abre Pagos. 2. Elige el día (o desmarca la fecha para ver todo). 3. `GET api/pago?fecha=`. 4. La app muestra total cobrado y totales por Efectivo, Tarjeta y Transferencia, y la lista de pagos. |

### CU-16 Reporte de ventas por empleado

| Campo | Detalle |
|---|---|
| Actor | Admin |
| Flujo principal | 1. Abre Reportes (se genera automáticamente el mes en curso). 2. Ajusta "desde/hasta" o usa los rangos rápidos (Hoy, 7 días, Este mes, Este año). 3. `GET api/reporte/ventas-por-empleado?desde=&hasta=`. 4. La app muestra ingresos totales, citas, tasa de cumplimiento, ticket promedio y el ranking de empleados con barras proporcionales. |
| Flujos alternos | 2a. "Desde" mayor que "hasta" → validación. |

### CU-05 / CU-13 / CU-14 / CU-15 / CU-17 Mantenimientos (CRUD)

| Campo | Detalle |
|---|---|
| Actor | Recepcionista (clientes) · Admin (resto) |
| Flujo principal | 1. Abre el módulo desde el menú. 2. Busca o filtra. 3. "Nuevo" abre el formulario vacío; "Editar" lo abre con los datos (`GET …/{id}`). 4. Guardar valida en cliente y envía `POST` o `PUT`. 5. "Desactivar" pide confirmación y envía `DELETE` (borrado lógico); "Eliminar" (solo Admin) pide confirmación y envía `DELETE …/{id}/permanente`, que la API rechaza si el registro tiene datos relacionados. 6. La lista se recarga. |
| Flujos alternos | 5a. Reglas de integridad (p. ej. categoría con servicios activos) → mensaje del backend. |
