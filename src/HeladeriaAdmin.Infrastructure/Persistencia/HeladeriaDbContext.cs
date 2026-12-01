using HeladeriaAdmin.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace HeladeriaAdmin.Infrastructure.Persistencia;

public class HeladeriaDbContext : DbContext
{
    public HeladeriaDbContext(DbContextOptions<HeladeriaDbContext> options)
        : base(options)
    {
    }

    public DbSet<CategoriaGasto> CategoriasGasto => Set<CategoriaGasto>();
    public DbSet<Gasto> Gastos => Set<Gasto>();
    public DbSet<VentaDiaria> VentasDiarias => Set<VentaDiaria>();
    public DbSet<Socio> Socios => Set<Socio>();
    public DbSet<CierreMes> CierresMes => Set<CierreMes>();
    public DbSet<LiquidacionCierre> LiquidacionesCierre => Set<LiquidacionCierre>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<MovimientoColchon> MovimientosColchon => Set<MovimientoColchon>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaGasto>(entity =>
        {
            entity.ToTable("CategoriasGasto");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.Nombre).HasColumnType("varchar(100)").IsRequired();
            ConfigurarAuditoria(entity);
            entity.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Gasto>(entity =>
        {
            entity.ToTable("Gastos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.Descripcion).HasColumnType("varchar(250)").IsRequired();
            entity.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            entity.Property(x => x.FormaPago).HasColumnType("varchar(20)").IsRequired().HasDefaultValue("Efectivo");
            ConfigurarAuditoria(entity);
            entity.HasOne(x => x.CategoriaGasto)
                .WithMany(x => x.Gastos)
                .HasForeignKey(x => x.CategoriaGastoId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Fecha);
            entity.HasIndex(x => x.FormaPago);
        });

        modelBuilder.Entity<VentaDiaria>(entity =>
        {
            entity.ToTable("VentasDiarias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.MontoEfectivo).HasColumnType("decimal(18,2)");
            entity.Property(x => x.MontoTransferencia).HasColumnType("decimal(18,2)");
            entity.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            entity.Property(x => x.Nota).HasColumnType("varchar(250)");
            ConfigurarAuditoria(entity);
            entity.HasIndex(x => x.Fecha).IsUnique();
        });

        modelBuilder.Entity<Socio>(entity =>
        {
            entity.ToTable("Socios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.Nombre).HasColumnType("varchar(100)").IsRequired();
            entity.Property(x => x.PorcentajeParticipacion).HasColumnType("decimal(5,2)");
            ConfigurarAuditoria(entity);
        });

        modelBuilder.Entity<CierreMes>(entity =>
        {
            entity.ToTable("CierresMes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.TotalVentas).HasColumnType("decimal(18,2)");
            entity.Property(x => x.TotalGastos).HasColumnType("decimal(18,2)");
            entity.Property(x => x.ResultadoNeto).HasColumnType("decimal(18,2)");
            entity.Property(x => x.ReservaSiguienteMes).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
            entity.Property(x => x.Estado).HasColumnType("varchar(20)").IsRequired();
            ConfigurarAuditoria(entity);
            entity.HasIndex(x => new { x.Anio, x.Mes }).IsUnique();
        });

        modelBuilder.Entity<LiquidacionCierre>(entity =>
        {
            entity.ToTable("LiquidacionesCierre");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            ConfigurarAuditoria(entity);
            entity.HasOne(x => x.CierreMes)
                .WithMany(x => x.Liquidaciones)
                .HasForeignKey(x => x.CierreMesId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Socio)
                .WithMany(x => x.Liquidaciones)
                .HasForeignKey(x => x.SocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.NombreUsuario).HasColumnType("varchar(50)").IsRequired();
            entity.Property(x => x.HashClave).HasColumnType("varchar(200)").IsRequired();
            ConfigurarAuditoria(entity);
            entity.HasIndex(x => x.NombreUsuario).IsUnique();
        });

        modelBuilder.Entity<MovimientoColchon>(entity =>
        {
            entity.ToTable("MovimientosColchon");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasDefaultValueSql("NEWID()");
            entity.Property(x => x.TipoMovimiento).HasColumnType("varchar(20)").IsRequired();
            entity.Property(x => x.Monto).HasColumnType("decimal(18,2)");
            entity.Property(x => x.Observacion).HasColumnType("varchar(250)").IsRequired();
            ConfigurarAuditoria(entity);
            entity.HasIndex(x => x.Fecha);
        });
    }

    private static void ConfigurarAuditoria<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : EntidadAuditable
    {
        entity.Property(x => x.UsuarioCreacion).HasColumnType("varchar(50)").IsRequired();
        entity.Property(x => x.UsuarioModificacion).HasColumnType("varchar(50)");
        entity.Property(x => x.FechaCreacion).HasDefaultValueSql("GETDATE()").IsRequired();
    }
}
