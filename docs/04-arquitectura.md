# 4. Arquitectura del sistema

## 4.1 Vista general

El sistema sigue una **arquitectura en 3 capas** en el servidor y un **cliente .NET MAUI** con patrón **MVVM** que consume la API REST por HTTPS.

```mermaid
flowchart TB
    subgraph Cliente["📱 SalonBellaza.App — .NET MAUI (Windows · Android)"]
        direction TB
        V["View (XAML)<br/>LoginPage · InicioPage · CitasPage · ...<br/>Estilos Noir Rosé (Colors.xaml / Styles.xaml)"]
        VM["ViewModels (CommunityToolkit.Mvvm)<br/>BaseViewModel · *ViewModel · *FormViewModel"]
        S["Services + Interfaces<br/>IClienteService · ICitaService · IPagoService · ...<br/>ApiService (HttpClient) · SesionService"]
        M["Models / Requests<br/>(espejo de los DTOs)"]
        V -- "Data binding / Commands" --> VM
        VM -- "await servicio" --> S
        S --- M
    end

    subgraph Servidor["🖥️ Backend .NET 10"]
        direction TB
        API["Capa de Presentación — SalonBelleza.Api<br/>Controllers (api/[controller] en singular)<br/>ExceptionMiddleware · CORS · Swagger"]
        LOG["Capa de Negocio — SalonBelleza.Logica<br/>Services · DTOs · ReglasCita · PasswordHasher<br/>NotFoundException · BusinessException"]
        DAT["Capa de Datos — SalonBellezaDatos<br/>AppDbContext · Models · Mappings · Migrations + Seed"]
        API -- "Interfaces I*Service (DI)" --> LOG
        LOG -- "EF Core (LINQ)" --> DAT
    end

    DB[("SQL Server<br/>SalonBellezaDB")]

    S -- "HTTPS + JSON<br/>https://localhost:7027/api/..." --> API
    DAT -- "Microsoft.EntityFrameworkCore.SqlServer" --> DB
```

## 4.2 Responsabilidades por capa

| Capa / proyecto | Responsabilidad | Elementos clave |
|---|---|---|
| **SalonBellaza.App** (MAUI) | Interfaz de usuario, navegación, validaciones de formulario, consumo de la API y manejo de sesión. | `AppShell` (menú y rutas), `MauiProgram` (inyección de dependencias), `ApiService` (traduce errores a `ApiException`), convertidores de color de estados, `PaginaBase` (diseño responsivo). |
| **SalonBelleza.Api** | Exponer endpoints REST, validar modelos (`[ApiController]`), convertir excepciones a respuestas HTTP uniformes. | 10 controladores, `ExceptionMiddleware`, Swagger, política CORS `PermitirTodo`. |
| **SalonBelleza.Logica** | Reglas de negocio y orquestación: estados de cita, horario del empleado, choques de agenda, cálculo de totales, pagos y reportes. | `CitaService`, `PagoService`, `ReporteService`, DTOs `Create*/Update*`, constantes `EstadosCita`, `MetodosPago`, `Roles`. |
| **SalonBellezaDatos** | Persistencia con EF Core: modelo, configuración de tablas, relaciones e índices únicos, migraciones y datos semilla. | `AppDbContext`, `Mappings/*`, `Migrations/20261208050032_Inicial`. |

## 4.3 Flujo de una petición: agendar una cita

```mermaid
sequenceDiagram
    actor R as Recepcionista
    participant P as CitaFormPage (XAML)
    participant VM as CitaFormViewModel
    participant SV as CitaService (MAUI)
    participant API as CitaController
    participant L as CitaService (Lógica)
    participant DB as AppDbContext / SQL Server

    R->>P: Completa cliente, empleado, fecha, hora y servicios
    P->>VM: GuardarCommand
    VM->>VM: Valida campos obligatorios y fecha no pasada
    VM->>SV: CreateAsync(CitaRequest)
    SV->>API: POST api/cita (JSON)
    API->>L: CreateAsync(CreateCitaDto)
    L->>DB: Verifica cliente, empleado, servicios, horario y choques
    alt Regla de negocio incumplida
        L-->>API: BusinessException
        API-->>SV: 400 { status, mensaje }
        SV-->>VM: ApiException(mensaje)
        VM-->>R: Alerta "No se pudo completar"
    else Todo correcto
        L->>DB: INSERT Cita + DetalleCita (transacción)
        DB-->>L: Cita creada
        L-->>API: CitaDto
        API-->>SV: 201 Created + CitaDto
        SV-->>VM: Cita
        VM-->>R: "¡Listo! Cita #N agendada" y regresa a la agenda
    end
```

## 4.4 Navegación de la app (AppShell)

```mermaid
flowchart LR
    L[Login] -->|"Crear cuenta"| RG[Registro]
    L -->|"//inicio"| I[Inicio / Dashboard]
    I --- C[Citas] & PG[Pagos] & CL[Clientes] & SE[Servicios] & CA[Categorías] & EM[Empleados] & ES[Especialidades] & H[Horarios] & RP[Reportes] & U["Usuarios (solo Admin)"]
    C --> CF[citaform] & CD[citadetalle]
    CD --> CF
    CD --> PF[pagoform]
    PG --> PF
    CL --> CLF[clienteform]
    SE --> SF[servicioform]
    CA --> CAF[categoriaform]
    EM --> EF[empleadoform]
    ES --> ESF[especialidadform]
    H --> HF[horarioform]
    U --> UF[usuarioform]
```

## 4.5 Despliegue (desarrollo)

| Componente | Ubicación | URL / conexión |
|---|---|---|
| SQL Server | Máquina local | `Server=localhost;Database=SalonBellezaDB;Trusted_Connection=True;TrustServerCertificate=True;` |
| SalonBelleza.Api | Kestrel, perfil `https` | `https://localhost:7027` (HTTP `5123`), Swagger en `/swagger` |
| App Windows | Misma máquina | `https://localhost:7027/` |
| App Android (emulador) | Emulador Android | `https://10.0.2.2:7027/` |

## 4.6 Decisiones de diseño

- **DTOs separados de entidades** para no exponer el modelo de datos ni el `PasswordHash`.
- **Borrado lógico** (`IsActive`) para conservar el historial de citas y pagos.
- **Errores centralizados** en `ExceptionMiddleware`: los controladores no necesitan `try/catch` y el cliente recibe siempre `{ status, mensaje }`.
- **MVVM con CommunityToolkit.Mvvm** (`[ObservableProperty]`, `[RelayCommand]`) para mantener la lógica fuera del code-behind.
- **Servicios Singleton y páginas Transient** en `MauiProgram`: un único `HttpClient` reutilizado y pantallas nuevas en cada navegación.
- **Sin JWT por ahora**: la sesión se guarda en memoria en `SesionService`; la autenticación por token queda como mejora futura.
