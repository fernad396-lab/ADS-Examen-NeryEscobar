using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalonBellezaDatos.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriaServicio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriaServicio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especialidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCompleto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servicio_CategoriaServicio_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategoriaServicio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Empleado",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Empleado_Especialidad_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cita",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    EmpleadoId = table.Column<int>(type: "int", nullable: false),
                    FechaCita = table.Column<DateOnly>(type: "date", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    TotalPagar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cita_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cita_Empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Horario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpleadoId = table.Column<int>(type: "int", nullable: false),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Horario_Empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleCita",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: false),
                    PrecioAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleCita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetalleCita_Cita_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Cita",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleCita_Servicio_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontoPagado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MetodoPago = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pago", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pago_Cita_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Cita",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CategoriaServicio",
                columns: new[] { "Id", "IsActive", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Cabello" },
                    { 2, true, "Color" },
                    { 3, true, "Uñas" },
                    { 4, true, "Maquillaje" },
                    { 5, true, "Facial" }
                });

            migrationBuilder.InsertData(
                table: "Cliente",
                columns: new[] { "Id", "Correo", "FechaRegistro", "IsActive", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, "valeria.ramos@gmail.com", new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), true, "Valeria Ramos", "3311-2233" },
                    { 2, "jose.aguilar@gmail.com", new DateTime(2026, 10, 5, 10, 30, 0, 0, DateTimeKind.Unspecified), true, "José Aguilar", "3322-4455" },
                    { 3, "karla.medina@hotmail.com", new DateTime(2026, 10, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), true, "Karla Medina", "3344-5566" },
                    { 4, null, new DateTime(2026, 10, 20, 11, 15, 0, 0, DateTimeKind.Unspecified), true, "Patricia Suazo", "3355-6677" },
                    { 5, "luis.carcamo@yahoo.com", new DateTime(2026, 11, 2, 16, 45, 0, 0, DateTimeKind.Unspecified), true, "Luis Cárcamo", "3366-7788" },
                    { 6, "fernanda.ortiz@gmail.com", new DateTime(2026, 11, 15, 8, 20, 0, 0, DateTimeKind.Unspecified), true, "Fernanda Ortiz", "3377-8899" }
                });

            migrationBuilder.InsertData(
                table: "Especialidad",
                columns: new[] { "Id", "Descripcion", "IsActive", "Nombre" },
                values: new object[,]
                {
                    { 1, "Cortes de cabello para dama y caballero", true, "Estilismo y Corte" },
                    { 2, "Tintes, mechas y balayage", true, "Colorimetría" },
                    { 3, "Cuidado y decoración de uñas", true, "Manicure y Pedicure" },
                    { 4, "Maquillaje social y para eventos", true, "Maquillaje" },
                    { 5, "Limpiezas e hidratación facial", true, "Tratamientos Faciales" }
                });

            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "Id", "Correo", "IsActive", "NombreCompleto", "PasswordHash", "Rol" },
                values: new object[,]
                {
                    { 1, "admin@salonbelleza.com", true, "Fernando Rivera", "0a5bc3e342432f1bad92ffd51b785343ec72906cdba6a26131060b008e786656", "Admin" },
                    { 2, "gzelaya@salonbelleza.com", true, "Gabriela Zelaya", "0a5bc3e342432f1bad92ffd51b785343ec72906cdba6a26131060b008e786656", "Admin" },
                    { 3, "dflores@salonbelleza.com", true, "Daniela Flores", "1a0b64055c3f9b88ba48b71a91e54789b4fa4b602e3f906e211b3d6cff552c8f", "Recepcionista" },
                    { 4, "kpaz@salonbelleza.com", true, "Kevin Paz", "1a0b64055c3f9b88ba48b71a91e54789b4fa4b602e3f906e211b3d6cff552c8f", "Recepcionista" },
                    { 5, "abanegas@salonbelleza.com", false, "Andrea Banegas", "1a0b64055c3f9b88ba48b71a91e54789b4fa4b602e3f906e211b3d6cff552c8f", "Recepcionista" }
                });

            migrationBuilder.InsertData(
                table: "Empleado",
                columns: new[] { "Id", "Codigo", "EspecialidadId", "IsActive", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, "EMP-001", 1, true, "María López", "9876-5432" },
                    { 2, "EMP-002", 2, true, "Carlos Mejía", "9765-4321" },
                    { 3, "EMP-003", 3, true, "Ana Martínez", "9654-3210" },
                    { 4, "EMP-004", 4, true, "Sofía Hernández", "9543-2109" },
                    { 5, "EMP-005", 5, true, "Laura Castillo", "9432-1098" }
                });

            migrationBuilder.InsertData(
                table: "Servicio",
                columns: new[] { "Id", "CategoriaId", "Codigo", "Descripcion", "DuracionMinutos", "IsActive", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, 1, "SRV-001", "Corte, lavado y secado", 45, true, "Corte de dama", 250.00m },
                    { 2, 1, "SRV-002", "Corte clásico o moderno", 30, true, "Corte de caballero", 150.00m },
                    { 3, 2, "SRV-003", "Aplicación de tinte en todo el cabello", 120, true, "Tinte completo", 900.00m },
                    { 4, 2, "SRV-004", "Técnica de aclarado degradado", 150, true, "Balayage", 1500.00m },
                    { 5, 3, "SRV-005", "Limado, cutícula y esmaltado", 40, true, "Manicure tradicional", 200.00m },
                    { 6, 3, "SRV-006", "Exfoliación, masaje y esmaltado", 60, true, "Pedicure spa", 350.00m },
                    { 7, 4, "SRV-007", "Maquillaje para eventos", 60, true, "Maquillaje social", 600.00m },
                    { 8, 5, "SRV-008", "Limpieza, extracción e hidratación", 75, true, "Limpieza facial profunda", 700.00m }
                });

            migrationBuilder.InsertData(
                table: "Cita",
                columns: new[] { "Id", "ClienteId", "EmpleadoId", "Estado", "FechaCita", "HoraFin", "HoraInicio", "TotalPagar" },
                values: new object[,]
                {
                    { 1, 1, 1, "Completada", new DateOnly(2026, 11, 30), new TimeOnly(9, 45, 0), new TimeOnly(9, 0, 0), 250.00m },
                    { 2, 2, 2, "Completada", new DateOnly(2026, 11, 30), new TimeOnly(12, 0, 0), new TimeOnly(10, 0, 0), 900.00m },
                    { 3, 3, 3, "Completada", new DateOnly(2026, 12, 1), new TimeOnly(15, 40, 0), new TimeOnly(14, 0, 0), 550.00m },
                    { 4, 4, 4, "Completada", new DateOnly(2026, 12, 1), new TimeOnly(10, 0, 0), new TimeOnly(9, 0, 0), 600.00m },
                    { 5, 5, 1, "Confirmada", new DateOnly(2026, 12, 7), new TimeOnly(15, 45, 0), new TimeOnly(15, 0, 0), 250.00m },
                    { 6, 6, 5, "Solicitud", new DateOnly(2026, 12, 8), new TimeOnly(11, 15, 0), new TimeOnly(10, 0, 0), 700.00m },
                    { 7, 1, 2, "Cancelada", new DateOnly(2026, 12, 8), new TimeOnly(15, 30, 0), new TimeOnly(13, 0, 0), 1500.00m },
                    { 8, 2, 3, "Completada", new DateOnly(2026, 12, 7), new TimeOnly(10, 40, 0), new TimeOnly(10, 0, 0), 200.00m }
                });

            migrationBuilder.InsertData(
                table: "Horario",
                columns: new[] { "Id", "DiaSemana", "EmpleadoId", "HoraFin", "HoraInicio", "IsActive" },
                values: new object[,]
                {
                    { 1, 1, 1, new TimeOnly(17, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 2, 2, 1, new TimeOnly(17, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 3, 1, 2, new TimeOnly(18, 0, 0), new TimeOnly(9, 0, 0), true },
                    { 4, 2, 2, new TimeOnly(18, 0, 0), new TimeOnly(9, 0, 0), true },
                    { 5, 1, 3, new TimeOnly(17, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 6, 2, 3, new TimeOnly(17, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 7, 2, 4, new TimeOnly(16, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 8, 3, 4, new TimeOnly(16, 0, 0), new TimeOnly(8, 0, 0), true },
                    { 9, 2, 5, new TimeOnly(18, 0, 0), new TimeOnly(9, 0, 0), true },
                    { 10, 4, 5, new TimeOnly(18, 0, 0), new TimeOnly(9, 0, 0), true }
                });

            migrationBuilder.InsertData(
                table: "DetalleCita",
                columns: new[] { "Id", "CitaId", "DuracionMinutos", "PrecioAplicado", "ServicioId" },
                values: new object[,]
                {
                    { 1, 1, 45, 250.00m, 1 },
                    { 2, 2, 120, 900.00m, 3 },
                    { 3, 3, 40, 200.00m, 5 },
                    { 4, 3, 60, 350.00m, 6 },
                    { 5, 4, 60, 600.00m, 7 },
                    { 6, 5, 45, 250.00m, 1 },
                    { 7, 6, 75, 700.00m, 8 },
                    { 8, 7, 150, 1500.00m, 4 },
                    { 9, 8, 40, 200.00m, 5 }
                });

            migrationBuilder.InsertData(
                table: "Pago",
                columns: new[] { "Id", "CitaId", "FechaPago", "MetodoPago", "MontoPagado" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 30, 9, 50, 0, 0, DateTimeKind.Unspecified), "Efectivo", 250.00m },
                    { 2, 2, new DateTime(2026, 11, 30, 12, 5, 0, 0, DateTimeKind.Unspecified), "Tarjeta", 900.00m },
                    { 3, 3, new DateTime(2026, 12, 1, 15, 45, 0, 0, DateTimeKind.Unspecified), "Transferencia", 550.00m },
                    { 4, 4, new DateTime(2026, 12, 1, 10, 5, 0, 0, DateTimeKind.Unspecified), "Tarjeta", 600.00m },
                    { 5, 8, new DateTime(2026, 12, 7, 10, 45, 0, 0, DateTimeKind.Unspecified), "Efectivo", 200.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cita_ClienteId",
                table: "Cita",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Cita_EmpleadoId",
                table: "Cita",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCita_CitaId",
                table: "DetalleCita",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCita_ServicioId",
                table: "DetalleCita",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Empleado_Codigo",
                table: "Empleado",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleado_EspecialidadId",
                table: "Empleado",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Horario_EmpleadoId",
                table: "Horario",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_CitaId",
                table: "Pago",
                column: "CitaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servicio_CategoriaId",
                table: "Servicio",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Servicio_Codigo",
                table: "Servicio",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Correo",
                table: "Usuario",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleCita");

            migrationBuilder.DropTable(
                name: "Horario");

            migrationBuilder.DropTable(
                name: "Pago");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Servicio");

            migrationBuilder.DropTable(
                name: "Cita");

            migrationBuilder.DropTable(
                name: "CategoriaServicio");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "Empleado");

            migrationBuilder.DropTable(
                name: "Especialidad");
        }
    }
}
