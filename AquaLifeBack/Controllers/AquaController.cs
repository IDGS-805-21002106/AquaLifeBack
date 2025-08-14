using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AquaLifeBack.Models;
using AquaLifeBack.Models.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace AquaLifeBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AquaController : ControllerBase
    {
        private readonly BdaquaContext _context;

        public AquaController(BdaquaContext context)
        {
            _context = context;
        }

        // Usuarios
        [Authorize]
        [HttpGet]
        [Route("ListaUsuarios")]
        public async Task<IActionResult> ListaUsuarios() =>
            Ok(await _context.Usuarios.ToListAsync());



        [Authorize]
        [HttpPost]
        [Route("AgregarUsuario")]
        public async Task<IActionResult> AgregarUsuario([FromBody] Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return Ok(usuario);
        }



        [Authorize]
        [HttpPut]
        [Route("ModificarUsuario/{id:int}")]
        public async Task<IActionResult> ModificarUsuario(int id, [FromBody] Usuario usuario)
        {
            var actual = await _context.Usuarios.FindAsync(id);
            if (actual == null) return NotFound();

            actual.NombreCompleto = usuario.NombreCompleto;
            actual.Correo = usuario.Correo;
            actual.Contrasena = usuario.Contrasena;
            actual.Rol = usuario.Rol;

            await _context.SaveChangesAsync();
            return Ok(actual);
        }



        [Authorize]
        [HttpDelete]
        [Route("EliminarUsuario/{id:int}")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var user = await _context.Usuarios.FindAsync(id);
            if (user == null) return NotFound();
            _context.Usuarios.Remove(user);
            await _context.SaveChangesAsync();
            return Ok();
        }

        //Produccion

        [Authorize]
        [HttpPost("ProducirProducto")]
        public async Task<IActionResult> ProducirProducto([FromBody] ProduccionDTO dto)
        {
            var producto = await _context.Productos
                .Include(p => p.ProductoInsumos)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductoId);

            if (producto == null)
                return NotFound("Producto no encontrado");

            foreach (var pi in producto.ProductoInsumos)
            {
                var insumo = await _context.Insumos
                    .Include(i => i.Movimientos.OrderBy(m => m.Fecha))
                    .FirstOrDefaultAsync(i => i.Id == pi.InsumoId);

                if (insumo == null)
                    return NotFound($"Insumo ID {pi.InsumoId} no encontrado");

                int cantidadRequerida = pi.Cantidad * dto.Cantidad;

                if (insumo.CantidadDisponible < cantidadRequerida)
                    return BadRequest(new { message = $"Insumo insuficiente: {insumo.Nombre}" });

                decimal promedio = insumo.Movimientos.LastOrDefault()?.Promedio ?? 0;
                decimal saldo = insumo.Movimientos.LastOrDefault()?.Saldo ?? 0;
                int existencias = insumo.CantidadDisponible;

                decimal haber = cantidadRequerida * promedio;
                saldo -= haber;
                existencias -= cantidadRequerida;

                var movimiento = new MovimientoInsumo
                {
                    InsumoId = insumo.Id,
                    Fecha = DateTime.Now,
                    Tipo = "salida",
                    Cantidad = cantidadRequerida,
                    CostoUnitario = promedio,
                    Promedio = promedio,
                    Haber = haber,
                    Debe = 0,
                    Saldo = saldo
                };

                insumo.CantidadDisponible = existencias;

                _context.MovimientosInsumo.Add(movimiento);
            }

            var inventario = await _context.Inventarios.FirstOrDefaultAsync(i => i.ProductoId == dto.ProductoId);
            if (inventario == null)
            {
                inventario = new Inventario
                {
                    ProductoId = dto.ProductoId,
                    Cantidad = dto.Cantidad
                };
                _context.Inventarios.Add(inventario);
            }
            else
            {
                inventario.Cantidad += dto.Cantidad;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Producto producido exitosamente." });
        }



        [Authorize]
        [HttpGet("ListaInventario")]
        public async Task<IActionResult> ObtenerInventario()
        {
            var lista = await _context.Inventarios
                .Include(i => i.Producto)
                .ToListAsync();

            return Ok(lista);
        }





        //Cotizaciones
        [Authorize]
        [HttpGet]
        [Route("ListaCotizaciones")]
        public async Task<IActionResult> ListaCotizaciones()
        {
            var cotizaciones = await _context.Cotizaciones.ToListAsync();
            return Ok(cotizaciones);
        }



        [Authorize]
        [HttpPost]
        [Route("AgregarCotizacion")]
        public async Task<IActionResult> AgregarCotizacion([FromBody] Cotizacion cotizacion)
        {
            cotizacion.Fecha = DateTime.Now;
            cotizacion.EstadoCotizacion ??= "Pendiente";

            _context.Cotizaciones.Add(cotizacion);
            await _context.SaveChangesAsync();

            return Ok(cotizacion);
        }



        [Authorize]
        [HttpPut]
        [Route("ModificarCotizacion/{id:int}")]
        public async Task<IActionResult> ModificarCotizacion(int id, [FromBody] Cotizacion cotizacion)
        {
            var actual = await _context.Cotizaciones.FindAsync(id);
            if (actual == null) return NotFound();

            actual.Nombre = cotizacion.Nombre;
            actual.ApellidoPaterno = cotizacion.ApellidoPaterno;
            actual.ApellidoMaterno = cotizacion.ApellidoMaterno;
            actual.Correo = cotizacion.Correo;
            actual.Telefono = cotizacion.Telefono;
            actual.Estado = cotizacion.Estado;
            actual.Ciudad = cotizacion.Ciudad;
            actual.Fecha = cotizacion.Fecha;

            actual.ProductoNombre = cotizacion.ProductoNombre;
            actual.PrecioFinal = cotizacion.PrecioFinal;
            actual.EstadoCotizacion = cotizacion.EstadoCotizacion;

            await _context.SaveChangesAsync();
            return Ok(actual);
        }


        [Authorize]
        [HttpDelete]
        [Route("EliminarCotizacion/{id:int}")]
        public async Task<IActionResult> EliminarCotizacion(int id)
        {
            var cot = await _context.Cotizaciones.FindAsync(id);
            if (cot == null) return NotFound();
            _context.Cotizaciones.Remove(cot);
            await _context.SaveChangesAsync();
            return Ok();
        }

        //carrito
        [Authorize]
        [HttpGet("Usuario/{usuarioId}")]
        public async Task<IActionResult> GetCotizacionesPorUsuario(int usuarioId)
        {
            var cotizaciones = await _context.Cotizaciones
                .Where(c => c.UsuarioId == usuarioId)
                .ToListAsync();

            return Ok(cotizaciones);
        }


        // Proveedores
        [Authorize]
        [HttpGet]
        [Route("ListaProveedores")]
        public async Task<IActionResult> ListaProveedores() =>
            Ok(await _context.Proveedores.ToListAsync());



        [Authorize]
        [HttpPost]
        [Route("AgregarProveedor")]
        public async Task<IActionResult> AgregarProveedor([FromBody] Proveedor proveedor)
        {
            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();
            return Ok(proveedor);
        }



        [Authorize]
        [HttpPut]
        [Route("ModificarProveedor/{id:int}")]
        public async Task<IActionResult> ModificarProveedor(int id, [FromBody] Proveedor proveedor)
        {
            var actual = await _context.Proveedores.FindAsync(id);
            if (actual == null) return NotFound();

            actual.Nombre = proveedor.Nombre;
            actual.Correo = proveedor.Correo;
            actual.Telefono = proveedor.Telefono;
            actual.Ubicacion = proveedor.Ubicacion;

            await _context.SaveChangesAsync();
            return Ok(actual);
        }



        [Authorize]
        [HttpDelete]
        [Route("EliminarProveedor/{id:int}")]
        public async Task<IActionResult> EliminarProveedor(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();
            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // Insumos

        [Authorize]
        [HttpGet]
        [Route("ListaInsumos")]
        public async Task<IActionResult> ListaInsumos()
        {
            var insumos = await _context.Insumos
                .Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.UnidadMedida,
                    i.CantidadDisponible,
                    Promedio = _context.MovimientosInsumo
                        .Where(m => m.InsumoId == i.Id && m.Promedio.HasValue)
                        .OrderByDescending(m => m.Fecha)
                        .Select(m => m.Promedio.Value)
                        .FirstOrDefault(),
                    Movimientos = _context.MovimientosInsumo
                        .Where(m => m.InsumoId == i.Id)
                        .OrderBy(m => m.Fecha)
                        .Select(m => new
                        {
                            m.Fecha,
                            m.Tipo,
                            m.Cantidad,
                            m.CostoUnitario,
                            m.Promedio,
                            m.Saldo,
                            m.Debe,
                            m.Haber
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(insumos);
        }



        [Authorize]
        [HttpPost]
        [Route("AgregarInsumo")]
        public async Task<IActionResult> AgregarInsumo([FromBody] Insumo insumo)
        {
            _context.Insumos.Add(insumo);
            await _context.SaveChangesAsync();
            return Ok(insumo);
        }



        [Authorize]
        [HttpPut]
        [Route("ModificarInsumo/{id:int}")]
        public async Task<IActionResult> ModificarInsumo(int id, [FromBody] Insumo insumo)
        {
            var actual = await _context.Insumos.FindAsync(id);
            if (actual == null) return NotFound();

            actual.Nombre = insumo.Nombre;
            actual.CantidadDisponible = insumo.CantidadDisponible;
            actual.UnidadMedida = insumo.UnidadMedida;

            await _context.SaveChangesAsync();
            return Ok(actual);
        }



        [Authorize]
        [HttpDelete]
        [Route("EliminarInsumo/{id:int}")]
        public async Task<IActionResult> EliminarInsumo(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();
            _context.Insumos.Remove(insumo);
            await _context.SaveChangesAsync();
            return Ok();
        }



        [Authorize]
        [HttpPost]
        [Route("AgregarMovimiento")]
        public async Task<IActionResult> AgregarMovimiento([FromBody] MovimientoInsumoDTO dto)
        {
            if (dto.InsumoId <= 0)
                return BadRequest("InsumoId es requerido");

            if (string.IsNullOrEmpty(dto.Tipo))
                return BadRequest("Tipo es requerido");

            if (dto.Cantidad <= 0)
                return BadRequest("Cantidad debe ser mayor que cero");

            var insumo = await _context.Insumos
                .Include(i => i.Movimientos.OrderBy(m => m.Fecha)) 
                .FirstOrDefaultAsync(i => i.Id == dto.InsumoId);

            if (insumo == null)
                return NotFound("Insumo no encontrado");

            if (dto.Tipo == "entrada")
            {
                if (!dto.CostoUnitario.HasValue || dto.CostoUnitario <= 0)
                    return BadRequest("Costo unitario es requerido para entradas");
            }

            if (dto.Tipo == "salida" && insumo.CantidadDisponible < dto.Cantidad)
                return BadRequest("No hay suficiente stock disponible");

            var movimientosAnteriores = insumo.Movimientos ?? new List<MovimientoInsumo>();
            decimal promedio = movimientosAnteriores.LastOrDefault()?.Promedio ?? 0;
            decimal saldo = movimientosAnteriores.LastOrDefault()?.Saldo ?? 0;
            int existencias = insumo.CantidadDisponible;

            var movimiento = new MovimientoInsumo
            {
                InsumoId = dto.InsumoId,
                Fecha = dto.Fecha,
                Tipo = dto.Tipo,
                Cantidad = dto.Cantidad,
                CostoUnitario = dto.CostoUnitario
            };

            if (dto.Tipo == "entrada")
            {
                decimal debe = dto.Cantidad * dto.CostoUnitario.Value;
                saldo += debe;
                existencias += dto.Cantidad;
                promedio = saldo / existencias;

                movimiento.Debe = debe;
                movimiento.Haber = 0;
                movimiento.Saldo = saldo;
                movimiento.Promedio = promedio;
            }
            else if (dto.Tipo == "salida")
            {
                decimal haber = dto.Cantidad * promedio;
                saldo -= haber;
                existencias -= dto.Cantidad;

                movimiento.Haber = haber;
                movimiento.Debe = 0;
                movimiento.Saldo = saldo;
                movimiento.Promedio = promedio;
            }

            insumo.CantidadDisponible = existencias;

            _context.MovimientosInsumo.Add(movimiento);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                movimiento.Id,
                movimiento.InsumoId,
                movimiento.Fecha,
                movimiento.Tipo,
                movimiento.Cantidad,
                movimiento.CostoUnitario,
                movimiento.Promedio,
                movimiento.Saldo,
                movimiento.Debe,
                movimiento.Haber,
                StockActual = insumo.CantidadDisponible
            });
        }




        //Productos
        [Authorize]
        [HttpGet]
        [Route("ListaProductos")]
        public async Task<IActionResult> ListaProductos()
        {
            try
            {
                var productos = await _context.Productos
                    .Include(p => p.ProductoInsumos)
                        .ThenInclude(pi => pi.Insumo)
                    .ToListAsync();

                var resultado = productos.Select(p => new ProductoConInsumosDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    ProductoInsumos = p.ProductoInsumos.Select(pi => new ProductoInsumoDetalleDTO
                    {
                        InsumoId = pi.InsumoId,
                        Cantidad = pi.Cantidad,
                        Nombre = pi.Insumo?.Nombre ?? "",
                        UnidadMedida = pi.Insumo?.UnidadMedida ?? ""
                    }).ToList()
                }).ToList();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener productos: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost]
        [Route("AgregarProducto")]
        public async Task<IActionResult> AgregarProducto([FromBody] ProductoDTO productoDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (productoDTO.Insumos == null || !productoDTO.Insumos.Any())
                return BadRequest("Debe proporcionar al menos un insumo para el producto.");

            decimal precioTotal = 0;

            foreach (var insumoDTO in productoDTO.Insumos)
            {
                var promedioActual = await _context.MovimientosInsumo
                    .Where(m => m.InsumoId == insumoDTO.InsumoId && m.Promedio.HasValue)
                    .OrderByDescending(m => m.Id) 
                    .Select(m => m.Promedio.Value)
                    .FirstOrDefaultAsync();

                if (promedioActual == 0)
                    return BadRequest($"No hay movimientos registrados para el insumo con ID {insumoDTO.InsumoId}");

                precioTotal += promedioActual * insumoDTO.Cantidad;
            }

            var producto = new Producto
            {
                Nombre = productoDTO.Nombre,
                Descripcion = productoDTO.Descripcion,
                Precio = precioTotal
            };

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            foreach (var insumo in productoDTO.Insumos)
            {
                _context.ProductoInsumos.Add(new ProductoInsumo
                {
                    ProductoId = producto.Id,
                    InsumoId = insumo.InsumoId,
                    Cantidad = insumo.Cantidad
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                producto.Id,
                producto.Nombre,
                producto.Descripcion,
                producto.Precio
            });
        }




        [Authorize]
        [HttpPut]
        [Route("ModificarProducto/{id:int}")]
        public async Task<IActionResult> ModificarProducto(int id, [FromBody] Producto producto)
        {
            var actual = await _context.Productos.FindAsync(id);
            if (actual == null) return NotFound();

            actual.Nombre = producto.Nombre;
            actual.Descripcion = producto.Descripcion;
            actual.Precio = producto.Precio;

            await _context.SaveChangesAsync();
            return Ok(actual);
        }



        [Authorize]
        [HttpDelete]
        [Route("EliminarProducto/{id:int}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return Ok();
        }

        //Compras
        [Authorize]
        [HttpGet]
        [Route("ListaCompras")]
        public async Task<IActionResult> ListaCompras()
        {
            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.DetallesCompra)
                    .ThenInclude(dc => dc.Insumo)
                .ToListAsync();

            var resultado = compras.Select(c => new CompraConProveedorDTO
            {
                Id = c.Id,
                Fecha = c.Fecha.ToString("yyyy-MM-dd"),
                Total = c.Total,
                NombreProveedor = c.Proveedor?.Nombre ?? "Desconocido",
                DetallesCompra = c.DetallesCompra.Select(dc => new DetalleCompraConNombreDTO
                {
                    NombreInsumo = dc.Insumo?.Nombre ?? "",
                    Cantidad = dc.Cantidad,
                    PrecioUnitario = dc.PrecioUnitario
                }).ToList()
            }).ToList();

            return Ok(resultado);
        }


        [Authorize]
        [HttpPost]
        [Route("AgregarCompra")]
        public async Task<IActionResult> AgregarCompra([FromBody] CompraDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var detallesCompra = new List<DetalleCompra>();

            foreach (var d in dto.DetallesCompra)
            {
                int insumoId;

                if (d.InsumoId.HasValue)
                {
                    insumoId = d.InsumoId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(d.NombreInsumo))
                {
                    var insumoExistente = await _context.Insumos
                        .FirstOrDefaultAsync(i => i.Nombre == d.NombreInsumo);

                    if (insumoExistente == null)
                    {
                        var nuevoInsumo = new Insumo
                        {
                            Nombre = d.NombreInsumo,
                            CantidadDisponible = 0,
                            UnidadMedida = "unidad"
                        };
                        _context.Insumos.Add(nuevoInsumo);
                        await _context.SaveChangesAsync();
                        insumoId = nuevoInsumo.Id;
                    }
                    else
                    {
                        insumoId = insumoExistente.Id;
                    }
                }
                else
                {
                    return BadRequest("Debe especificar InsumoId o NombreInsumo en cada detalle.");
                }

                var insumo = await _context.Insumos
                    .Include(i => i.Movimientos.OrderBy(m => m.Fecha))
                    .FirstOrDefaultAsync(i => i.Id == insumoId);

                if (insumo == null)
                    return BadRequest("Error interno: insumo no encontrado después de creación");

                decimal saldoAnterior = insumo.Movimientos.LastOrDefault()?.Saldo ?? 0;
                int existencias = insumo.CantidadDisponible;
                decimal promedioAnterior = insumo.Movimientos.LastOrDefault()?.Promedio ?? 0;

                decimal debe = d.Cantidad * d.PrecioUnitario;
                saldoAnterior += debe;
                existencias += d.Cantidad;

                decimal nuevoPromedio = saldoAnterior / existencias;

                var movimiento = new MovimientoInsumo
                {
                    InsumoId = insumo.Id,
                    Fecha = dto.Fecha,
                    Tipo = "entrada",
                    Cantidad = d.Cantidad,
                    CostoUnitario = d.PrecioUnitario,
                    Debe = debe,
                    Haber = 0,
                    Saldo = saldoAnterior,
                    Promedio = nuevoPromedio
                };

                insumo.CantidadDisponible = existencias;

                _context.MovimientosInsumo.Add(movimiento);

                detallesCompra.Add(new DetalleCompra
                {
                    InsumoId = insumo.Id,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                });
            }

            var compra = new Compra
            {
                ProveedorId = dto.ProveedorId,
                Fecha = dto.Fecha,
                Total = dto.Total,
                DetallesCompra = detallesCompra
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                compra.Id,
                compra.Fecha,
                compra.Total,
                compra.ProveedorId,
                Detalles = detallesCompra.Select(d => new
                {
                    d.Id,
                    d.InsumoId,
                    d.Cantidad,
                    d.PrecioUnitario
                })
            });
        }

        //Consulras
        [Authorize]
        [HttpGet("Dashboard/VentasMes")]
        public IActionResult ObtenerVentasDelMes()
        {
            var hoy = DateTime.Today;
            var ventasMes = _context.Ventas
                .Where(v => v.Fecha.Month == hoy.Month && v.Fecha.Year == hoy.Year)
                .Sum(v => v.Total);

            return Ok(ventasMes);
        }


        [Authorize]
        [HttpGet("Dashboard/GananciasNetas")]
        public IActionResult ObtenerGananciasNetas()
        {
            var totalVentas = _context.Ventas.Sum(v => v.Total);
            var totalCompras = _context.Compras.Sum(c => c.Total);
            var ganancia = totalVentas - totalCompras;
            return Ok(ganancia);
        }



        [Authorize]
        [HttpGet("Dashboard/ComprasRealizadas")]
        public IActionResult ObtenerComprasRealizadas()
        {
            var totalCompras = _context.Compras.Count();
            return Ok(totalCompras);
        }


        [Authorize]
        [HttpGet("Dashboard/CotizacionesPendientes")]
        public IActionResult ObtenerCotizacionesPendientes()
        {
            var pendientes = _context.Cotizaciones.Count(c => c.EstadoCotizacion == "Pendiente");
            return Ok(pendientes);
        }


        [Authorize]
        [HttpGet("Dashboard/ProductosEnStock")]
        public IActionResult ObtenerProductosEnStock()
        {
            var totalEnInventario = _context.Inventarios.Sum(i => i.Cantidad);
            return Ok(totalEnInventario);
        }

        [Authorize]
        [HttpPut]
        [Route("ModificarCompra/{id:int}")]
        public async Task<IActionResult> ModificarCompra(int id, [FromBody] CompraDTO dto)
        {
            var compraExistente = await _context.Compras
                .Include(c => c.DetallesCompra)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (compraExistente == null)
                return NotFound("Compra no encontrada");

            compraExistente.Fecha = dto.Fecha;
            compraExistente.Total = dto.Total;
            compraExistente.ProveedorId = dto.ProveedorId;

            _context.DetallesCompra.RemoveRange(compraExistente.DetallesCompra);

            var nuevosDetalles = new List<DetalleCompra>();

            foreach (var d in dto.DetallesCompra)
            {
                int insumoId;

                if (d.InsumoId.HasValue)
                {
                    insumoId = d.InsumoId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(d.NombreInsumo))
                {
                    var insumoExistente = await _context.Insumos
                        .FirstOrDefaultAsync(i => i.Nombre == d.NombreInsumo);

                    if (insumoExistente == null)
                    {
                        var nuevoInsumo = new Insumo
                        {
                            Nombre = d.NombreInsumo,
                            CantidadDisponible = 0,
                            UnidadMedida = "unidad"
                        };
                        _context.Insumos.Add(nuevoInsumo);
                        await _context.SaveChangesAsync(); 
                        insumoId = nuevoInsumo.Id;
                    }
                    else
                    {
                        insumoId = insumoExistente.Id;
                    }
                }
                else
                {
                    return BadRequest("Debe especificar InsumoId o NombreInsumo.");
                }

                nuevosDetalles.Add(new DetalleCompra
                {
                    InsumoId = insumoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                });
            }

            compraExistente.DetallesCompra = nuevosDetalles;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                compraExistente.Id,
                compraExistente.Fecha,
                compraExistente.Total,
                compraExistente.ProveedorId,
                Detalles = nuevosDetalles.Select(d => new {
                    d.InsumoId,
                    d.Cantidad,
                    d.PrecioUnitario
                })
            });
        }

        [Authorize]
        [HttpDelete]
        [Route("EliminarCompra/{id:int}")]
        public async Task<IActionResult> EliminarCompra(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra == null) return NotFound();
            _context.Compras.Remove(compra);
            await _context.SaveChangesAsync();
            return Ok();
        }


        //Ventas
        [Authorize]
        [HttpGet]
        [Route("ListaVentas")]
        public async Task<IActionResult> ListaVentas()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Usuario)
                .Include(v => v.DetallesVenta)
                    .ThenInclude(dv => dv.Producto)
                .ToListAsync();

            var resultado = ventas.Select(v => new
            {
                v.Id,
                Fecha = v.Fecha.ToString("yyyy-MM-dd"),
                v.Total,
                Usuario = new
                {
                    v.Usuario.Id,
                    Nombre = v.Usuario.NombreCompleto
                },
                DetallesVenta = v.DetallesVenta.Select(d => new
                {
                    d.ProductoId,
                    NombreProducto = d.Producto.Nombre,
                    d.Cantidad,
                    d.PrecioUnitario
                }).ToList()
            });

            return Ok(resultado);
        }


        [Authorize]
        [HttpPost]
        [Route("AgregarVenta")]
        public async Task<IActionResult> AgregarVenta([FromBody] VentaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreCliente))
                return BadRequest("El nombre del cliente es obligatorio.");

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreCompleto == dto.NombreCliente);

            if (usuario == null)
            {
                usuario = new Usuario
                {
                    NombreCompleto = dto.NombreCliente,
                    Correo = dto.NombreCliente.ToLower().Replace(" ", "") + "@correo.com",
                    Contrasena = "1234",
                    Rol = "cliente"
                };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }

            var detalles = new List<DetalleVenta>();

            foreach (var item in dto.DetallesVenta)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Id == item.ProductoId);

                if (producto == null)
                    return BadRequest($"El producto con ID '{item.ProductoId}' no existe.");

                var inventario = await _context.Inventarios
                    .FirstOrDefaultAsync(i => i.ProductoId == producto.Id);

                if (inventario == null)
                    return BadRequest($"No hay inventario registrado para el producto '{producto.Nombre}'");

                if (inventario.Cantidad < item.Cantidad)
                    return BadRequest($"Stock insuficiente para el producto '{producto.Nombre}'");

                inventario.Cantidad -= item.Cantidad;

                detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                });
            }

            var venta = new Venta
            {
                UsuarioId = usuario.Id,
                Fecha = dto.Fecha,
                Total = dto.Total,
                DetallesVenta = detalles
            };

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                venta.Id,
                Cliente = usuario.NombreCompleto,
                venta.Fecha,
                venta.Total,
                Detalles = detalles.Select(d => new {
                    d.ProductoId,
                    d.Cantidad,
                    d.PrecioUnitario
                })
            });
        }




        [Authorize]
        [HttpGet("ObtenerUsuarioPorCorreo/{correo}")]
        public async Task<IActionResult> ObtenerUsuarioPorCorreo(string correo)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);
            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [Authorize]
        [HttpDelete]
        [Route("EliminarVenta/{id:int}")]
        public async Task<IActionResult> EliminarVenta(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null) return NotFound();
            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
