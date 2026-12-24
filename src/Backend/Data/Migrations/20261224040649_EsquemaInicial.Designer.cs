using System;
using GestionTiendas.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace GestionTiendas.Data.Migrations
{
    [DbContext(typeof(GestionTiendasContext))]
    [Migration("20261224040649_EsquemaInicial")]
    partial class EsquemaInicial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.34")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("GestionTiendas.Entities.Articulo", b =>
                {
                    b.Property<int>("IdArticulo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdArticulo"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<DateTime>("FechaRegistro")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<string>("ImagenUrl")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<decimal>("Precio")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.HasKey("IdArticulo");

                    b.HasIndex("Codigo")
                        .IsUnique()
                        .HasDatabaseName("UX_Articulos_Codigo");

                    b.ToTable("Articulos", null, t =>
                        {
                            t.HasCheckConstraint("CK_Articulos_Precio", "[Precio] > 0");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.Carrito", b =>
                {
                    b.Property<int>("IdCarrito")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdCarrito"));

                    b.Property<DateTime>("FechaActualizacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<int>("IdCliente")
                        .HasColumnType("int");

                    b.Property<byte[]>("Version")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.HasKey("IdCarrito");

                    b.HasIndex("IdCliente")
                        .IsUnique()
                        .HasDatabaseName("UX_Carritos_IdCliente");

                    b.ToTable("Carritos", (string)null);
                });

            modelBuilder.Entity("GestionTiendas.Entities.CarritoDetalle", b =>
                {
                    b.Property<int>("IdCarritoDetalle")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdCarritoDetalle"));

                    b.Property<int>("Cantidad")
                        .HasColumnType("int");

                    b.Property<int>("IdArticulo")
                        .HasColumnType("int");

                    b.Property<int>("IdCarrito")
                        .HasColumnType("int");

                    b.Property<int>("IdTienda")
                        .HasColumnType("int");

                    b.HasKey("IdCarritoDetalle");

                    b.HasIndex("IdTienda", "IdArticulo")
                        .HasDatabaseName("IX_CarritoDetalles_TiendaArticulo");

                    b.HasIndex("IdCarrito", "IdTienda", "IdArticulo")
                        .IsUnique()
                        .HasDatabaseName("UX_CarritoDetalles_Articulo");

                    b.ToTable("CarritoDetalles", null, t =>
                        {
                            t.HasCheckConstraint("CK_CarritoDetalles_Cantidad", "[Cantidad] > 0");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.Cliente", b =>
                {
                    b.Property<int>("IdCliente")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdCliente"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<string>("Apellidos")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("ContrasenaHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Correo")
                        .IsRequired()
                        .HasMaxLength(254)
                        .HasColumnType("nvarchar(254)");

                    b.Property<string>("Direccion")
                        .IsRequired()
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<DateTime>("FechaRegistro")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Rol")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasColumnType("varchar(20)")
                        .HasDefaultValue("Cliente");

                    b.HasKey("IdCliente");

                    b.HasIndex("Correo")
                        .IsUnique()
                        .HasDatabaseName("UX_Clientes_Correo");

                    b.ToTable("Clientes", null, t =>
                        {
                            t.HasCheckConstraint("CK_Clientes_Rol", "[Rol] IN ('Cliente', 'Administrador')");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.Compra", b =>
                {
                    b.Property<int>("IdCompra")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdCompra"));

                    b.Property<DateTime>("FechaCompra")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<int>("IdCliente")
                        .HasColumnType("int");

                    b.Property<decimal>("Total")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.HasKey("IdCompra");

                    b.HasIndex("FechaCompra")
                        .HasDatabaseName("IX_Compras_FechaCompra");

                    b.HasIndex("IdCliente", "FechaCompra")
                        .HasDatabaseName("IX_Compras_IdCliente_FechaCompra");

                    b.ToTable("Compras", null, t =>
                        {
                            t.HasCheckConstraint("CK_Compras_Total", "[Total] >= 0");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.CompraDetalle", b =>
                {
                    b.Property<int>("IdCompraDetalle")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdCompraDetalle"));

                    b.Property<int>("Cantidad")
                        .HasColumnType("int");

                    b.Property<string>("CodigoArticulo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("DescripcionArticulo")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<int>("IdArticulo")
                        .HasColumnType("int");

                    b.Property<int>("IdCompra")
                        .HasColumnType("int");

                    b.Property<int>("IdTienda")
                        .HasColumnType("int");

                    b.Property<string>("NombreSucursal")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<decimal>("PrecioUnitario")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.HasKey("IdCompraDetalle");

                    b.HasIndex("IdArticulo")
                        .HasDatabaseName("IX_CompraDetalles_IdArticulo");

                    b.HasIndex("IdCompra")
                        .HasDatabaseName("IX_CompraDetalles_IdCompra");

                    b.HasIndex("IdTienda")
                        .HasDatabaseName("IX_CompraDetalles_IdTienda");

                    b.ToTable("CompraDetalles", null, t =>
                        {
                            t.HasCheckConstraint("CK_CompraDetalles_Cantidad", "[Cantidad] > 0");

                            t.HasCheckConstraint("CK_CompraDetalles_PrecioUnitario", "[PrecioUnitario] > 0");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.Tienda", b =>
                {
                    b.Property<int>("IdTienda")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdTienda"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bit")
                        .HasDefaultValue(true);

                    b.Property<string>("Direccion")
                        .IsRequired()
                        .HasMaxLength(250)
                        .HasColumnType("nvarchar(250)");

                    b.Property<DateTime>("FechaRegistro")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<string>("Sucursal")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("IdTienda");

                    b.HasIndex("Sucursal")
                        .IsUnique()
                        .HasDatabaseName("UX_Tiendas_Sucursal");

                    b.ToTable("Tiendas", (string)null);
                });

            modelBuilder.Entity("GestionTiendas.Entities.TiendaArticulo", b =>
                {
                    b.Property<int>("IdTienda")
                        .HasColumnType("int");

                    b.Property<int>("IdArticulo")
                        .HasColumnType("int");

                    b.Property<DateTime>("FechaAsignacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("datetime2(3)")
                        .HasDefaultValueSql("SYSUTCDATETIME()");

                    b.Property<int>("Stock")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasDefaultValue(0);

                    b.HasKey("IdTienda", "IdArticulo");

                    b.HasIndex("IdArticulo")
                        .HasDatabaseName("IX_TiendaArticulo_IdArticulo");

                    b.ToTable("TiendaArticulo", null, t =>
                        {
                            t.HasCheckConstraint("CK_TiendaArticulo_Stock", "[Stock] >= 0");
                        });
                });

            modelBuilder.Entity("GestionTiendas.Entities.Carrito", b =>
                {
                    b.HasOne("GestionTiendas.Entities.Cliente", "Cliente")
                        .WithOne("Carrito")
                        .HasForeignKey("GestionTiendas.Entities.Carrito", "IdCliente")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_Carritos_Clientes");

                    b.Navigation("Cliente");
                });

            modelBuilder.Entity("GestionTiendas.Entities.CarritoDetalle", b =>
                {
                    b.HasOne("GestionTiendas.Entities.Carrito", "Carrito")
                        .WithMany("Detalles")
                        .HasForeignKey("IdCarrito")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("FK_CarritoDetalles_Carritos");

                    b.HasOne("GestionTiendas.Entities.TiendaArticulo", "Inventario")
                        .WithMany()
                        .HasForeignKey("IdTienda", "IdArticulo")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("FK_CarritoDetalles_TiendaArticulo");

                    b.Navigation("Carrito");

                    b.Navigation("Inventario");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Compra", b =>
                {
                    b.HasOne("GestionTiendas.Entities.Cliente", "Cliente")
                        .WithMany("Compras")
                        .HasForeignKey("IdCliente")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_Compras_Clientes");

                    b.Navigation("Cliente");
                });

            modelBuilder.Entity("GestionTiendas.Entities.CompraDetalle", b =>
                {
                    b.HasOne("GestionTiendas.Entities.Articulo", "Articulo")
                        .WithMany()
                        .HasForeignKey("IdArticulo")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_CompraDetalles_Articulos");

                    b.HasOne("GestionTiendas.Entities.Compra", "Compra")
                        .WithMany("Detalles")
                        .HasForeignKey("IdCompra")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("FK_CompraDetalles_Compras");

                    b.HasOne("GestionTiendas.Entities.Tienda", "Tienda")
                        .WithMany()
                        .HasForeignKey("IdTienda")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_CompraDetalles_Tiendas");

                    b.Navigation("Articulo");

                    b.Navigation("Compra");

                    b.Navigation("Tienda");
                });

            modelBuilder.Entity("GestionTiendas.Entities.TiendaArticulo", b =>
                {
                    b.HasOne("GestionTiendas.Entities.Articulo", "Articulo")
                        .WithMany("Inventario")
                        .HasForeignKey("IdArticulo")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_TiendaArticulo_Articulos");

                    b.HasOne("GestionTiendas.Entities.Tienda", "Tienda")
                        .WithMany("Inventario")
                        .HasForeignKey("IdTienda")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("FK_TiendaArticulo_Tiendas");

                    b.Navigation("Articulo");

                    b.Navigation("Tienda");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Articulo", b =>
                {
                    b.Navigation("Inventario");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Carrito", b =>
                {
                    b.Navigation("Detalles");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Cliente", b =>
                {
                    b.Navigation("Carrito");

                    b.Navigation("Compras");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Compra", b =>
                {
                    b.Navigation("Detalles");
                });

            modelBuilder.Entity("GestionTiendas.Entities.Tienda", b =>
                {
                    b.Navigation("Inventario");
                });
#pragma warning restore 612, 618
        }
    }
}
