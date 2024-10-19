using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace StreamWorksAPI.Models;

public partial class StreamWorksContext : DbContext
{
    public StreamWorksContext()
    {
    }

    public StreamWorksContext(DbContextOptions<StreamWorksContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Capitulo> Capitulos { get; set; }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Descripcion> Descripcions { get; set; }

    public virtual DbSet<DetalleCategorium> DetalleCategoria { get; set; }

    public virtual DbSet<DetalleHistorial> DetalleHistorials { get; set; }

    public virtual DbSet<EstadoUsuario> EstadoUsuarios { get; set; }

    public virtual DbSet<Historial> Historials { get; set; }

    public virtual DbSet<Membresium> Membresia { get; set; }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<Perfil> Perfils { get; set; }

    public virtual DbSet<Serie> Series { get; set; }

    public virtual DbSet<Temporadum> Temporada { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(local); DataBase=StreamWorks;Integrated Security=true;TrustServerCertificate=true; Trusted_Connection=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Capitulo>(entity =>
        {
            entity.HasKey(e => e.IdCapitulo).HasName("pkCapitulo");

            entity.ToTable("Capitulo");

            entity.Property(e => e.IdCapitulo)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idCapitulo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdTemporada)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idTemporada");
            entity.Property(e => e.NombreCapitulo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreCapitulo");

            entity.HasOne(d => d.IdTemporadaNavigation).WithMany(p => p.Capitulos)
                .HasForeignKey(d => d.IdTemporada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkTemporadaC");
        });

        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("pkCategoria");

            entity.Property(e => e.IdCategoria)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idCategoria");
            entity.Property(e => e.NombreCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreCategoria");
        });

        modelBuilder.Entity<Descripcion>(entity =>
        {
            entity.HasKey(e => e.IdDescripcion).HasName("pkDescripcion");

            entity.ToTable("Descripcion");

            entity.Property(e => e.IdDescripcion).HasColumnName("idDescripcion");
            entity.Property(e => e.Año).HasColumnName("año");
            entity.Property(e => e.Descripcion1)
                .HasMaxLength(900)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<DetalleCategorium>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.IdCategoria)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idCategoria");
            entity.Property(e => e.IdDescripcion).HasColumnName("idDescripcion");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany()
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("pkCategoriaD");

            entity.HasOne(d => d.IdDescripcionNavigation).WithMany()
                .HasForeignKey(d => d.IdDescripcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("pkDescripcionD");
        });

        modelBuilder.Entity<DetalleHistorial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DetalleHistorial");

            entity.Property(e => e.IdDescripcion).HasColumnName("idDescripcion");
            entity.Property(e => e.IdHistorial).HasColumnName("idHistorial");

            entity.HasOne(d => d.IdDescripcionNavigation).WithMany()
                .HasForeignKey(d => d.IdDescripcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkDescripcionD");

            entity.HasOne(d => d.IdHistorialNavigation).WithMany()
                .HasForeignKey(d => d.IdHistorial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkHistorialD");
        });

        modelBuilder.Entity<EstadoUsuario>(entity =>
        {
            entity.HasKey(e => e.IdEstadoUsuario).HasName("pkEstadoUsuario");

            entity.ToTable("EstadoUsuario");

            entity.Property(e => e.IdEstadoUsuario).HasColumnName("idEstadoUsuario");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Historial>(entity =>
        {
            entity.HasKey(e => e.IdHistorial).HasName("pkHistorial");

            entity.ToTable("Historial");

            entity.Property(e => e.IdHistorial).HasColumnName("idHistorial");
            entity.Property(e => e.IdPerfil)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idPerfil");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Historials)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkPerfilHistorial");
        });

        modelBuilder.Entity<Membresium>(entity =>
        {
            entity.HasKey(e => e.IdMembresia).HasName("pkMembresia");

            entity.Property(e => e.IdMembresia)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idMembresia");
            entity.Property(e => e.CalidadVideo)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("calidadVideo");
            entity.Property(e => e.CantidadPerfiles).HasColumnName("cantidadPerfiles");
            entity.Property(e => e.Costo)
                .HasColumnType("money")
                .HasColumnName("costo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Membresia)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("membresia");
        });

        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.IdPelicula).HasName("pkPelicula");

            entity.ToTable("Pelicula");

            entity.Property(e => e.IdPelicula)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idPelicula");
            entity.Property(e => e.Duracion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("duracion");
            entity.Property(e => e.IdDescripcion).HasColumnName("idDescripcion");
            entity.Property(e => e.ImagenUrl).HasMaxLength(255);
            entity.Property(e => e.Pelicula1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("pelicula");

            entity.HasOne(d => d.IdDescripcionNavigation).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.IdDescripcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkDescripcionP");
        });

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil).HasName("pkPerfil");

            entity.ToTable("Perfil");

            entity.Property(e => e.IdPerfil)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idPerfil");
            entity.Property(e => e.Foto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("foto");
            entity.Property(e => e.IdUsuario)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idUsuario");
            entity.Property(e => e.NombrePerfil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombrePerfil");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Perfils)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkUsuarioPerfil");
        });

        modelBuilder.Entity<Serie>(entity =>
        {
            entity.HasKey(e => e.IdSerie).HasName("pkSerie");

            entity.ToTable("Serie");

            entity.Property(e => e.IdSerie)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idSerie");
            entity.Property(e => e.IdDescripcion).HasColumnName("idDescripcion");
            entity.Property(e => e.ImagenUrl).HasMaxLength(255);
            entity.Property(e => e.Serie1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("serie");

            entity.HasOne(d => d.IdDescripcionNavigation).WithMany(p => p.Series)
                .HasForeignKey(d => d.IdDescripcion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkDescripcionS");
        });

        modelBuilder.Entity<Temporadum>(entity =>
        {
            entity.HasKey(e => e.IdTemporada).HasName("pkTemporada");

            entity.Property(e => e.IdTemporada)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idTemporada");
            entity.Property(e => e.IdSerie)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idSerie");
            entity.Property(e => e.NombreTemporada)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreTemporada");

            entity.HasOne(d => d.IdSerieNavigation).WithMany(p => p.Temporada)
                .HasForeignKey(d => d.IdSerie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkSerieT");
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.IdTipoUsuario).HasName("pkTipoUsuario");

            entity.ToTable("TipoUsuario");

            entity.Property(e => e.IdTipoUsuario).HasColumnName("idTipoUsuario");
            entity.Property(e => e.TipoUsuario1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipoUsuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("pkUsuario");

            entity.ToTable("Usuario", tb => tb.HasTrigger("generarIdUsuario"));

            entity.Property(e => e.IdUsuario)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("Z")
                .IsFixedLength()
                .HasColumnName("idUsuario");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("apellidos");
            entity.Property(e => e.Clave)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("clave");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.Edad).HasColumnName("edad");
            entity.Property(e => e.FechaNacimiento)
                .HasColumnType("datetime")
                .HasColumnName("fechaNacimiento");
            entity.Property(e => e.IdEstadoUsuario)
                .HasDefaultValue(1)
                .HasColumnName("idEstadoUsuario");
            entity.Property(e => e.IdMembresia)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("M1")
                .IsFixedLength()
                .HasColumnName("idMembresia");
            entity.Property(e => e.IdTipoUsuario)
                .HasDefaultValue(1)
                .HasColumnName("idTipoUsuario");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreUsuario");
            entity.Property(e => e.Nombres)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombres");

            entity.HasOne(d => d.IdEstadoUsuarioNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdEstadoUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkEstadoU");

            entity.HasOne(d => d.IdMembresiaNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkMembresiaU");

            entity.HasOne(d => d.IdTipoUsuarioNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdTipoUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkTipoU");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
