using Microsoft.EntityFrameworkCore;
using SalonBellezaDatos.Models;

namespace SalonBellezaDatos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuario { get; set; }
    public DbSet<Especialidad> Especialidad { get; set; }
    public DbSet<Empleado> Empleado { get; set; }
    public DbSet<Horario> Horario { get; set; }
    public DbSet<CategoriaServicio> CategoriaServicio { get; set; }
    public DbSet<Servicio> Servicio { get; set; }
    public DbSet<Cliente> Cliente { get; set; }
    public DbSet<Cita> Cita { get; set; }
    public DbSet<DetalleCita> DetalleCita { get; set; }
    public DbSet<Pago> Pago { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica automáticamente todas las clases de Mappings/ (UsuarioMap, CitaMap, etc.)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        SeedUsuarios(modelBuilder);
        SeedEspecialidades(modelBuilder);
        SeedEmpleados(modelBuilder);
        SeedHorarios(modelBuilder);
        SeedCategorias(modelBuilder);
        SeedServicios(modelBuilder);
        SeedClientes(modelBuilder);
        SeedCitas(modelBuilder);
        SeedDetallesCita(modelBuilder);
        SeedPagos(modelBuilder);
    }

    private static void SeedUsuarios(ModelBuilder modelBuilder)
    {
        // PasswordHash = SHA256 en hexadecimal
        // Admin123*  -> 0a5bc3e3...  |  Recep123* -> 1a0b6405...
        const string hashAdmin = "0a5bc3e342432f1bad92ffd51b785343ec72906cdba6a26131060b008e786656";
        const string hashRecep = "1a0b64055c3f9b88ba48b71a91e54789b4fa4b602e3f906e211b3d6cff552c8f";

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { Id = 1, NombreCompleto = "Fernando Rivera", Correo = "admin@salonbelleza.com", PasswordHash = hashAdmin, Rol = "Admin", IsActive = true },
            new Usuario { Id = 2, NombreCompleto = "Gabriela Zelaya", Correo = "gzelaya@salonbelleza.com", PasswordHash = hashAdmin, Rol = "Admin", IsActive = true },
            new Usuario { Id = 3, NombreCompleto = "Daniela Flores", Correo = "dflores@salonbelleza.com", PasswordHash = hashRecep, Rol = "Recepcionista", IsActive = true },
            new Usuario { Id = 4, NombreCompleto = "Kevin Paz", Correo = "kpaz@salonbelleza.com", PasswordHash = hashRecep, Rol = "Recepcionista", IsActive = true },
            new Usuario { Id = 5, NombreCompleto = "Andrea Banegas", Correo = "abanegas@salonbelleza.com", PasswordHash = hashRecep, Rol = "Recepcionista", IsActive = false }
        );
    }

    private static void SeedEspecialidades(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { Id = 1, Nombre = "Estilismo y Corte", Descripcion = "Cortes de cabello para dama y caballero", IsActive = true },
            new Especialidad { Id = 2, Nombre = "Colorimetría", Descripcion = "Tintes, mechas y balayage", IsActive = true },
            new Especialidad { Id = 3, Nombre = "Manicure y Pedicure", Descripcion = "Cuidado y decoración de uñas", IsActive = true },
            new Especialidad { Id = 4, Nombre = "Maquillaje", Descripcion = "Maquillaje social y para eventos", IsActive = true },
            new Especialidad { Id = 5, Nombre = "Tratamientos Faciales", Descripcion = "Limpiezas e hidratación facial", IsActive = true }
        );
    }

    private static void SeedEmpleados(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>().HasData(
            new Empleado { Id = 1, Codigo = "EMP-001", Nombre = "María López", Telefono = "9876-5432", EspecialidadId = 1, IsActive = true },
            new Empleado { Id = 2, Codigo = "EMP-002", Nombre = "Carlos Mejía", Telefono = "9765-4321", EspecialidadId = 2, IsActive = true },
            new Empleado { Id = 3, Codigo = "EMP-003", Nombre = "Ana Martínez", Telefono = "9654-3210", EspecialidadId = 3, IsActive = true },
            new Empleado { Id = 4, Codigo = "EMP-004", Nombre = "Sofía Hernández", Telefono = "9543-2109", EspecialidadId = 4, IsActive = true },
            new Empleado { Id = 5, Codigo = "EMP-005", Nombre = "Laura Castillo", Telefono = "9432-1098", EspecialidadId = 5, IsActive = true }
        );
    }

    private static void SeedHorarios(ModelBuilder modelBuilder)
    {
        // DiaSemana: 1 = Lunes ... 7 = Domingo
        modelBuilder.Entity<Horario>().HasData(
            new Horario { Id = 1, EmpleadoId = 1, DiaSemana = 1, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(17, 0), IsActive = true },
            new Horario { Id = 2, EmpleadoId = 1, DiaSemana = 2, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(17, 0), IsActive = true },
            new Horario { Id = 3, EmpleadoId = 2, DiaSemana = 1, HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(18, 0), IsActive = true },
            new Horario { Id = 4, EmpleadoId = 2, DiaSemana = 2, HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(18, 0), IsActive = true },
            new Horario { Id = 5, EmpleadoId = 3, DiaSemana = 1, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(17, 0), IsActive = true },
            new Horario { Id = 6, EmpleadoId = 3, DiaSemana = 2, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(17, 0), IsActive = true },
            new Horario { Id = 7, EmpleadoId = 4, DiaSemana = 2, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0), IsActive = true },
            new Horario { Id = 8, EmpleadoId = 4, DiaSemana = 3, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0), IsActive = true },
            new Horario { Id = 9, EmpleadoId = 5, DiaSemana = 2, HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(18, 0), IsActive = true },
            new Horario { Id = 10, EmpleadoId = 5, DiaSemana = 4, HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(18, 0), IsActive = true }
        );
    }

    private static void SeedCategorias(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaServicio>().HasData(
            new CategoriaServicio { Id = 1, Nombre = "Cabello", IsActive = true },
            new CategoriaServicio { Id = 2, Nombre = "Color", IsActive = true },
            new CategoriaServicio { Id = 3, Nombre = "Uñas", IsActive = true },
            new CategoriaServicio { Id = 4, Nombre = "Maquillaje", IsActive = true },
            new CategoriaServicio { Id = 5, Nombre = "Facial", IsActive = true }
        );
    }

    private static void SeedServicios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Servicio>().HasData(
            new Servicio { Id = 1, Codigo = "SRV-001", Nombre = "Corte de dama", Descripcion = "Corte, lavado y secado", Precio = 250.00m, DuracionMinutos = 45, CategoriaId = 1, IsActive = true },
            new Servicio { Id = 2, Codigo = "SRV-002", Nombre = "Corte de caballero", Descripcion = "Corte clásico o moderno", Precio = 150.00m, DuracionMinutos = 30, CategoriaId = 1, IsActive = true },
            new Servicio { Id = 3, Codigo = "SRV-003", Nombre = "Tinte completo", Descripcion = "Aplicación de tinte en todo el cabello", Precio = 900.00m, DuracionMinutos = 120, CategoriaId = 2, IsActive = true },
            new Servicio { Id = 4, Codigo = "SRV-004", Nombre = "Balayage", Descripcion = "Técnica de aclarado degradado", Precio = 1500.00m, DuracionMinutos = 150, CategoriaId = 2, IsActive = true },
            new Servicio { Id = 5, Codigo = "SRV-005", Nombre = "Manicure tradicional", Descripcion = "Limado, cutícula y esmaltado", Precio = 200.00m, DuracionMinutos = 40, CategoriaId = 3, IsActive = true },
            new Servicio { Id = 6, Codigo = "SRV-006", Nombre = "Pedicure spa", Descripcion = "Exfoliación, masaje y esmaltado", Precio = 350.00m, DuracionMinutos = 60, CategoriaId = 3, IsActive = true },
            new Servicio { Id = 7, Codigo = "SRV-007", Nombre = "Maquillaje social", Descripcion = "Maquillaje para eventos", Precio = 600.00m, DuracionMinutos = 60, CategoriaId = 4, IsActive = true },
            new Servicio { Id = 8, Codigo = "SRV-008", Nombre = "Limpieza facial profunda", Descripcion = "Limpieza, extracción e hidratación", Precio = 700.00m, DuracionMinutos = 75, CategoriaId = 5, IsActive = true }
        );
    }

    private static void SeedClientes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Valeria Ramos", Telefono = "3311-2233", Correo = "valeria.ramos@gmail.com", FechaRegistro = new DateTime(2026, 10, 1, 9, 0, 0), IsActive = true },
            new Cliente { Id = 2, Nombre = "José Aguilar", Telefono = "3322-4455", Correo = "jose.aguilar@gmail.com", FechaRegistro = new DateTime(2026, 10, 5, 10, 30, 0), IsActive = true },
            new Cliente { Id = 3, Nombre = "Karla Medina", Telefono = "3344-5566", Correo = "karla.medina@hotmail.com", FechaRegistro = new DateTime(2026, 10, 12, 14, 0, 0), IsActive = true },
            new Cliente { Id = 4, Nombre = "Patricia Suazo", Telefono = "3355-6677", Correo = null, FechaRegistro = new DateTime(2026, 10, 20, 11, 15, 0), IsActive = true },
            new Cliente { Id = 5, Nombre = "Luis Cárcamo", Telefono = "3366-7788", Correo = "luis.carcamo@yahoo.com", FechaRegistro = new DateTime(2026, 11, 2, 16, 45, 0), IsActive = true },
            new Cliente { Id = 6, Nombre = "Fernanda Ortiz", Telefono = "3377-8899", Correo = "fernanda.ortiz@gmail.com", FechaRegistro = new DateTime(2026, 11, 15, 8, 20, 0), IsActive = true }
        );
    }

    private static void SeedCitas(ModelBuilder modelBuilder)
    {
        // TotalPagar = suma de precios de sus detalles
        // HoraFin    = HoraInicio + suma de duraciones de sus detalles
        modelBuilder.Entity<Cita>().HasData(
            new Cita { Id = 1, ClienteId = 1, EmpleadoId = 1, FechaCita = new DateOnly(2026, 11, 30), HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(9, 45), TotalPagar = 250.00m, Estado = "Completada" },
            new Cita { Id = 2, ClienteId = 2, EmpleadoId = 2, FechaCita = new DateOnly(2026, 11, 30), HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(12, 0), TotalPagar = 900.00m, Estado = "Completada" },
            new Cita { Id = 3, ClienteId = 3, EmpleadoId = 3, FechaCita = new DateOnly(2026, 12, 1), HoraInicio = new TimeOnly(14, 0), HoraFin = new TimeOnly(15, 40), TotalPagar = 550.00m, Estado = "Completada" },
            new Cita { Id = 4, ClienteId = 4, EmpleadoId = 4, FechaCita = new DateOnly(2026, 12, 1), HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(10, 0), TotalPagar = 600.00m, Estado = "Completada" },
            new Cita { Id = 5, ClienteId = 5, EmpleadoId = 1, FechaCita = new DateOnly(2026, 12, 7), HoraInicio = new TimeOnly(15, 0), HoraFin = new TimeOnly(15, 45), TotalPagar = 250.00m, Estado = "Confirmada" },
            new Cita { Id = 6, ClienteId = 6, EmpleadoId = 5, FechaCita = new DateOnly(2026, 12, 8), HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(11, 15), TotalPagar = 700.00m, Estado = "Solicitud" },
            new Cita { Id = 7, ClienteId = 1, EmpleadoId = 2, FechaCita = new DateOnly(2026, 12, 8), HoraInicio = new TimeOnly(13, 0), HoraFin = new TimeOnly(15, 30), TotalPagar = 1500.00m, Estado = "Cancelada" },
            new Cita { Id = 8, ClienteId = 2, EmpleadoId = 3, FechaCita = new DateOnly(2026, 12, 7), HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(10, 40), TotalPagar = 200.00m, Estado = "Completada" }
        );
    }

    private static void SeedDetallesCita(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetalleCita>().HasData(
            new DetalleCita { Id = 1, CitaId = 1, ServicioId = 1, PrecioAplicado = 250.00m, DuracionMinutos = 45 },
            new DetalleCita { Id = 2, CitaId = 2, ServicioId = 3, PrecioAplicado = 900.00m, DuracionMinutos = 120 },
            new DetalleCita { Id = 3, CitaId = 3, ServicioId = 5, PrecioAplicado = 200.00m, DuracionMinutos = 40 },
            new DetalleCita { Id = 4, CitaId = 3, ServicioId = 6, PrecioAplicado = 350.00m, DuracionMinutos = 60 },
            new DetalleCita { Id = 5, CitaId = 4, ServicioId = 7, PrecioAplicado = 600.00m, DuracionMinutos = 60 },
            new DetalleCita { Id = 6, CitaId = 5, ServicioId = 1, PrecioAplicado = 250.00m, DuracionMinutos = 45 },
            new DetalleCita { Id = 7, CitaId = 6, ServicioId = 8, PrecioAplicado = 700.00m, DuracionMinutos = 75 },
            new DetalleCita { Id = 8, CitaId = 7, ServicioId = 4, PrecioAplicado = 1500.00m, DuracionMinutos = 150 },
            new DetalleCita { Id = 9, CitaId = 8, ServicioId = 5, PrecioAplicado = 200.00m, DuracionMinutos = 40 }
        );
    }

    private static void SeedPagos(ModelBuilder modelBuilder)
    {
        // Solo las citas "Completada" tienen pago
        modelBuilder.Entity<Pago>().HasData(
            new Pago { Id = 1, CitaId = 1, FechaPago = new DateTime(2026, 11, 30, 9, 50, 0), MontoPagado = 250.00m, MetodoPago = "Efectivo" },
            new Pago { Id = 2, CitaId = 2, FechaPago = new DateTime(2026, 11, 30, 12, 5, 0), MontoPagado = 900.00m, MetodoPago = "Tarjeta" },
            new Pago { Id = 3, CitaId = 3, FechaPago = new DateTime(2026, 12, 1, 15, 45, 0), MontoPagado = 550.00m, MetodoPago = "Transferencia" },
            new Pago { Id = 4, CitaId = 4, FechaPago = new DateTime(2026, 12, 1, 10, 5, 0), MontoPagado = 600.00m, MetodoPago = "Tarjeta" },
            new Pago { Id = 5, CitaId = 8, FechaPago = new DateTime(2026, 12, 7, 10, 45, 0), MontoPagado = 200.00m, MetodoPago = "Efectivo" }
        );
    }
}
