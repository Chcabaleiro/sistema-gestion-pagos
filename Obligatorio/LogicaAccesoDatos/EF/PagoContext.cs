using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicaNegocio.EntidadesDominio;
using LogicaNegocio.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.EF
{
    public class PagoContext : DbContext
    {
        public DbSet<Auditoria> Auditorias { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<Pago> Pagos {  get; set; }
        public DbSet<TipoGasto> TipoGastos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }



        public PagoContext(DbContextOptions<PagoContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // HERENCIA: Pago → Recurrente / Unico
            //modelBuilder.Entity<Pago>().UseTphMappingStrategy();
            //modelBuilder.Entity<Unico>().HasBaseType<Pago>();
            //modelBuilder.Entity<Recurrente>().HasBaseType<Pago>();

            modelBuilder.Entity<Pago>()
            .UseTphMappingStrategy()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Unico>("Unico")
            .HasValue<Recurrente>("Recurrente");



            //modelBuilder.Entity<Recurrente>().Ignore("NumeroRecibo");

            modelBuilder.Entity<Unico>(entity =>
            {
                entity.OwnsOne(u => u.NumeroRecibo, nr =>
                {
                    nr.Property(p => p.Valor)
                      .HasColumnName("NumeroRecibo")
                      .HasMaxLength(50)
                      .IsRequired();
                });
            });


            // RELACIONES

            // Usuario → Equipo (muchos a uno)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Equipo)
                .WithMany();

            // Pago → Usuario (muchos a uno)    
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Usuario)
                .WithMany();

            // Pago → TipoGasto (muchos a uno)
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.TipoGasto)
                .WithMany();

            // Auditoria → Usuario (muchos a uno)
            modelBuilder.Entity<Auditoria>()
                .HasOne(a => a.Usuario)
                .WithMany();

            // Auditoria → TipoGasto (muchos a uno)
            modelBuilder.Entity<Auditoria>()
                .HasOne(a => a.TipoGasto)
                .WithMany();

            base.OnModelCreating(modelBuilder);
        }



    }
}
