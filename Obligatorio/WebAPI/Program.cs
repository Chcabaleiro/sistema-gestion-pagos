
using System.Reflection;
using System.Security.Claims;
using System.Text;
using CasosUso.InterfacesCU;
using LogicaAccesoDatos.EF;
using LogicaAccesoDatos.Repositorios;
using LogicaAplicacion.CasosUso;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            var archivo = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var ruta = Path.Combine(AppContext.BaseDirectory, archivo);

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer"
                });

                options.IncludeXmlComments(ruta);

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                        Array.Empty<string>()
                    }
                });
            });


            // REPOS [INICIO]
            builder.Services.AddScoped<IRepositorio<Pago>, RepositorioPagoBD>();
            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuarioBD>();
            builder.Services.AddScoped<IRepositorioPago, RepositorioPagoBD>();
            builder.Services.AddScoped<IRepositorio<Equipo>, RepositorioEquipoBD>();
            builder.Services.AddScoped<IRepositorio<TipoGasto>, RepositorioTipoGastoBD>();
            builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoriaBD>();
            builder.Services.AddScoped<IRepositorioPago, RepositorioPagoBD>();
            // REPOS [FIN]


            // CU [INICIO]
            builder.Services.AddScoped<IBuscarPagoPorId, CUBuscarPagoPorId>();
            builder.Services.AddScoped<IAltaPago, CUAltaPago>();
            builder.Services.AddScoped<ILogin, CULogin>();
            builder.Services.AddScoped<IBuscarPagosPorUsuario, CUBuscarPagosPorUsuario>();
            builder.Services.AddScoped<IRestablecerContrasenia, CURestablecerContrasenia>();
            builder.Services.AddScoped<IEquiposPagosUnicos, CUEquiposConPagosUnicos>();
            builder.Services.AddScoped<IInfoAuditoria, CUInfoAuditoria>();
            // CU [FIN]


            //CONFIGURAMOS LA CADENA DE CONEXIÓN MEDIANTE DI (INYECCIÓN DE DEPENDENCIA)

            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddDbContext<PagoContext>(options =>
                  options.UseSqlServer(builder.Configuration.GetConnectionString("MiConexion")));
            }

            if (builder.Environment.IsProduction())
            {
              builder.Services.AddDbContext<PagoContext>(options =>
              options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionAzure")));
            }


            builder.Services.AddDistributedMemoryCache();

            //JWT [INICIO]
            var claveSecreta = "ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=";

            builder.Services.AddAuthentication(aut =>
            {
                aut.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                aut.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(aut =>
            {
                aut.RequireHttpsMetadata = false;
                aut.SaveToken = true;
                aut.TokenValidationParameters = new TokenValidationParameters
                {
                    RoleClaimType = ClaimTypes.Role,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(claveSecreta)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });
            //JWT [FIN]



            builder.Services.AddSession();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseSession();
            app.UseAuthorization();


            app.MapControllers();
            app.Run();
        }
    }
}
