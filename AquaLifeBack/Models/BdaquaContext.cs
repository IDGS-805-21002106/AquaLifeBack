using Microsoft.EntityFrameworkCore;

namespace AquaLifeBack.Models
{
    public class BdaquaContext : DbContext
    {
        public BdaquaContext(DbContextOptions<BdaquaContext> options)
            : base(options)
        {
        }

        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<Valoracion> Valoraciones { get; set; }


        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cotizacion> Cotizaciones { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Insumo> Insumos { get; set; }
        public DbSet<MovimientoInsumo> MovimientosInsumo { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoInsumo> ProductoInsumos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<DetalleCompra> DetallesCompra { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductoInsumo>()
                .HasOne(pi => pi.Producto)
                .WithMany(p => p.ProductoInsumos)
                .HasForeignKey(pi => pi.ProductoId);

            modelBuilder.Entity<ProductoInsumo>()
                .HasOne(pi => pi.Insumo)
                .WithMany(i => i.ProductoInsumos)
                .HasForeignKey(pi => pi.InsumoId);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Usuario)
                .WithMany(u => u.Ventas)
                .HasForeignKey(v => v.UsuarioId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(dv => dv.Venta)
                .WithMany(v => v.DetallesVenta)
                .HasForeignKey(dv => dv.VentaId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(dv => dv.Producto)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(dv => dv.ProductoId);

            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Proveedor)
                .WithMany(p => p.Compras)
                .HasForeignKey(c => c.ProveedorId);

            modelBuilder.Entity<DetalleCompra>()
                .HasOne(dc => dc.Compra)
                .WithMany(c => c.DetallesCompra)
                .HasForeignKey(dc => dc.CompraId);

            modelBuilder.Entity<DetalleCompra>()
                .HasOne(dc => dc.Insumo)
                .WithMany()
                .HasForeignKey(dc => dc.InsumoId);

            modelBuilder.Entity<MovimientoInsumo>()
                .HasOne(mi => mi.Insumo)
                .WithMany(i => i.Movimientos)
                .HasForeignKey(mi => mi.InsumoId);


            // DAtos semilla
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    NombreCompleto = "Admin",
                    Correo = "admin@aqualife.com",
                    Contrasena = "1234",
                    Rol = "Administrador"
                },
                new Usuario
                {
                    Id = 2,
                    NombreCompleto = "Jorge",
                    Correo = "cliente@correo.com",
                    Contrasena = "demo",
                    Rol = "Cliente"
                }
            );

            modelBuilder.Entity<Proveedor>().HasData(
                new Proveedor
                {
                    Id = 1,
                    Nombre = "AguaDistribuidor",
                    Correo = "agua@dist.com",
                    Telefono = "555-1234",
                    Ubicacion = "CDMX"
                }
            );

            modelBuilder.Entity<Insumo>().HasData(
                new Insumo
                {
                    Id = 1,
                    Nombre = "Válvula electrónica",
                    UnidadMedida = "Piezas",
                    CantidadDisponible = 50
                },
                new Insumo
                {
                    Id = 2,
                    Nombre = "Tubo PVC",
                    UnidadMedida = "Metros",
                    CantidadDisponible = 100
                }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto
                {
                    Id = 1,
                    Nombre = "Kit Riego Básico",
                    Descripcion = "Sistema básico para jardines pequeños",
                    Precio = 1200
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Kit Avanzado",
                    Descripcion = "Sistema completo con sensores y automatización",
                    Precio = 2400
                }
            );

            modelBuilder.Entity<ProductoInsumo>().HasData(
                new ProductoInsumo { Id = 1, ProductoId = 1, InsumoId = 1, Cantidad = 1 },
                new ProductoInsumo { Id = 2, ProductoId = 1, InsumoId = 2, Cantidad = 2 },
                new ProductoInsumo { Id = 3, ProductoId = 2, InsumoId = 1, Cantidad = 2 },
                new ProductoInsumo { Id = 4, ProductoId = 2, InsumoId = 2, Cantidad = 4 }
            );
        }
    }
}
