using Microsoft.Extensions.DependencyInjection;
using SalonBelleza.Logica.Interfaces;
using SalonBelleza.Logica.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddLogica(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IEspecialidadService, EspecialidadService>();
            services.AddScoped<IEmpleadoService, EmpleadoService>();
            services.AddScoped<IHorarioService, HorarioService>();
            services.AddScoped<ICategoriaServicioService, CategoriaServicioService>();
            services.AddScoped<IServicioService, ServicioService>();
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<ICitaService, CitaService>();
            services.AddScoped<IPagoService, PagoService>();
            services.AddScoped<IReporteService, ReporteService>();

            return services;
        }
    }
}
