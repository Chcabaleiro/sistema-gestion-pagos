using CasosUso.InterfacesCU;
using LogicaAccesoDatos.EF;

//using LogicaAccesoDatos.EF;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.CasosUso;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;

namespace Presentacion
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            //CONTAINER DE INVERSIÓN DE CONTROL (IoC) "EN ACCIÓN":
            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuarioBD>();
            builder.Services.AddScoped<IRepositorio<TipoGasto>, RepositorioTipoGastoBD>();
            builder.Services.AddScoped<IRepositorio<Pago>, RepositorioPagoBD>();
            builder.Services.AddScoped<IRepositorio<Auditoria>, RepositorioAuditoriaBD>();
            builder.Services.AddScoped<IRepositorio<Equipo>, RepositorioEquipoBD>();


            builder.Services.AddScoped<IAltaPago, CUAltaPago>();
            builder.Services.AddScoped<ILogin, CULogin>();
            builder.Services.AddScoped<IAltaTipoGasto, CUAltaTipoGasto>();
            builder.Services.AddScoped<IBajaTipoGasto, CUBajaTipoGasto>();
            builder.Services.AddScoped<IBuscarTipoGastoPorId, CUBuscarTipoGastoPorId>();
            builder.Services.AddScoped<IListadoTipoGasto, CUListadoTipoGasto>();
            builder.Services.AddScoped<IModificarTipoGasto, CUModificarTipoGasto>();
            builder.Services.AddScoped<IRegistrarAuditoria, CURegistrarAuditoria>();
            builder.Services.AddScoped<CUListadoMensualPagos>();
            builder.Services.AddScoped<IListadoMensualPagos, CUListadoMensualPagos>();
            builder.Services.AddScoped<IAltaUsuario, CUAltaUsuario>();
            builder.Services.AddScoped<IObtenerUsuariosPorMonto, CUObtenerUsuariosPorMonto>();
            builder.Services.AddScoped<IBuscarPagoPorId, CUBuscarPagoPorId>();



            //CONFIGURAMOS LA CADENA DE CONEXIÓN MEDIANTE DI (INYECCIÓN DE DEPENDENCIA)
            builder.Services.AddDbContext<PagoContext>(options =>
            options.UseSqlServer("Data Source=ASUS\\SQLEXPRESS; Initial Catalog=Obligatorio2025; Integrated Security=true;TrustServerCertificate=True"));

            //PARA USAR SESSION: Esta linea tiene que llamarse antes de var app = builder.Build();
            builder.Services.AddSession();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            //PARA USAR SESSION: Esta linea tiene que llamarse antes de var app.Run();
            app.UseSession();
            app.Run();
        }
    }
}
