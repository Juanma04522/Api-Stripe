using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.DTOs;
using Domain.Entities;
using Domain.Enum;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Application.Services
{
    public class CarritoService : ICarritoService
    {
        private readonly ICarritoRepository _carritoRepo;
        private readonly IInventarioRepository _inventarioRepo;
        private readonly IOrdenRepository _ordenRepo;
        private readonly ITransactionManager _transactionManager;
        private readonly IStripeService _stripeService;
        private readonly IPagoRepository _pagoRepo;
        private readonly IMetodoPagoRepository _metodoPagoRepo;

        public CarritoService(ICarritoRepository carritoRepo, IInventarioRepository inventarioRepo, IOrdenRepository ordenRepo, ITransactionManager transactionManager, IStripeService stripeService, IPagoRepository pagoRepo, IMetodoPagoRepository metodoPagoRepo)
        {
            _carritoRepo = carritoRepo;
            _inventarioRepo = inventarioRepo;
            _ordenRepo = ordenRepo;
            _transactionManager = transactionManager;
            _stripeService = stripeService;
            _pagoRepo = pagoRepo;
            _metodoPagoRepo = metodoPagoRepo;
        }

        public async Task<BaseResponse<CarritoItemDTO>> AgregarProducto(AgregarAlCarritoDto dto)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(dto.UsuarioId);

                if (carrito == null)
                {
                    carrito = new Carrito
                    {
                        UsuarioId = dto.UsuarioId,
                        FechaCreacion = DateTime.Now
                    };
                    await _carritoRepo.Create(carrito);
                    await _carritoRepo.SaveChangesAsync();
                }

                var inventario = await _inventarioRepo.ObtenerCantidad(dto.ProductoId);

                if (inventario == null)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        CodeResponse = 404,
                        Message = "No se encontró registro de inventario para este producto."
                    };
                }

                var item = carrito.Items?.FirstOrDefault(x => x.ProductoId == dto.ProductoId);
                int cantidadDeseada = (item?.Cantidad ?? 0) + dto.Cantidad;

                if (inventario.CantidadDisponible < cantidadDeseada)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        CodeResponse = 400,
                        Message = $"No hay suficiente stock. Disponible: {inventario.CantidadDisponible}"
                    };
                }

                if (item == null)
                {
                    item = new CarritoItem
                    {
                        CarritoId = carrito.Id,
                        ProductoId = dto.ProductoId,
                        Cantidad = dto.Cantidad,
                        PrecioUnitario = inventario.Producto.Precio,
                        Seleccionado = true,
                    };
                    await _carritoRepo.AgregarItem(item);
                }
                else
                {
                    item.Cantidad = cantidadDeseada;
                    _carritoRepo.ActualizarItem(item);
                }

                var guardado = await _carritoRepo.SaveChangesAsync();

                if (!guardado)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        CodeResponse = 500,
                        Message = "Error al guardar los datos en la base de datos."
                    };
                }

                var itemDto = new CarritoItemDTO
                {
                    ProductoId = item.ProductoId,
                    Nombre = item.Producto?.Nombre ?? "Producto",
                    Cantidad = item.Cantidad,
                    UsuarioId = dto.UsuarioId,
                    PrecioUnitario = item.PrecioUnitario,
                    Seleccionado = item.Seleccionado
                };

                var total = carrito.Items.Where(i => i.Seleccionado).Sum(x => x.Cantidad * x.PrecioUnitario);
                var resultado = carrito.Items.Where(i => i.Seleccionado).Sum(i => i.Cantidad);

                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Success",
                    CodeResponse = 200,
                    Message = "Producto añadido al carrito",
                    Id = dto.UsuarioId,
                    Object = itemDto,
                    Resultado = resultado,
                    Total = total
                };
            }
            catch (Exception ex) 
            {
                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Error",
                    CodeResponse = 500,
                    Message = "Error interno: " + ex.Message
                };
            }
        }

        public async Task<BaseResponse<bool>> EliminarProducto(int usuarioId, int productoId)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(usuarioId);

                if (carrito == null)
                {
                    return new BaseResponse<bool>
                    {
                        Message = "Carrito no encontrado",
                        RespCode = "Error",
                        CodeResponse = 404
                    };
                }

                var eliminarProducto = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);

                if (eliminarProducto == null)
                {
                    return new BaseResponse<bool>
                    {
                        Message = "Producto no encontrado en el carrito",
                        RespCode = "Error",
                        CodeResponse = 404
                    };
                }

                _carritoRepo.DeleteItem(eliminarProducto);

                var guardado = await _carritoRepo.SaveChangesAsync();

                return new BaseResponse<bool>
                {
                    RespCode = guardado ? "Success" : "Error",
                    CodeResponse = guardado ? 200 : 500,
                    Message = guardado ? "Producto eliminado" : "No se pudo eliminar",
                    Object = guardado
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse<bool> 
                {
                    RespCode = "Error", 
                    CodeResponse = 500, 
                    Message = "Error al eliminar: " + ex.Message };
            }
        }

        public async Task<BaseResponse<CarritoItemDTO>> ObtenerProducto(int usuarioId)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(usuarioId);

                if (carrito == null || !carrito.Items.Any())
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        Message = "El carrito esta vacio",
                        CodeResponse = 200,
                        Id = usuarioId,
                        RespCode = "Success",
                        List = new List<CarritoItemDTO>(),
                        Object = new CarritoItemDTO { UsuarioId = usuarioId }
                    };
                }

                var listItem = carrito.Items.Select(i => new CarritoItemDTO
                {
                    ProductoId = i.ProductoId,
                    Nombre = i.Producto.Nombre,
                    Cantidad = i.Cantidad,
                    UsuarioId = usuarioId,
                    PrecioUnitario = i.PrecioUnitario,
                    Seleccionado = i.Seleccionado
                }).ToList();


                var total = listItem.Where(i => i.Seleccionado).Sum(x => x.SubTotal);
                var resultado = listItem.Where(i => i.Seleccionado).Sum(x => x.Cantidad);

                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Success",
                    CodeResponse = 200,
                    List = listItem,
                    Total = total,
                    Resultado = resultado,
                    Id = usuarioId
                };
            }
            catch(Exception ex)
            {
                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Error",
                    CodeResponse = 500,
                    Message = "Error al obtener el carrito: " + ex.Message
                };
            }
        }

        public async Task<BaseResponse<CarritoItemDTO>> RestarProducto(int usuarioId, int productoId)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(usuarioId);
                if (carrito == null)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        Message = "Carrito no encontrado",
                        CodeResponse = 404
                    };
                }

                var productos = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
                if (productos == null)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        Message = "Producto no encontrado",
                        CodeResponse = 404
                    };
                }

                if (productos.Cantidad > 1)
                {
                    productos.Cantidad--;
                    _carritoRepo.ActualizarItem(productos);
                }
                else
                {
                    _carritoRepo.DeleteItem(productos);
                }

                await _carritoRepo.SaveChangesAsync();

                CarritoItemDTO itemDto = null;

                if (productos.Cantidad > 0)
                {
                    itemDto = new CarritoItemDTO
                    {
                        ProductoId = productos.ProductoId,
                        Nombre = productos.Producto?.Nombre ?? "Producto",
                        Cantidad = productos.Cantidad,
                        UsuarioId = usuarioId,
                        PrecioUnitario = productos.PrecioUnitario,
                        Seleccionado = productos.Seleccionado
                    };
                }

                var total = carrito.Items.Where(i => i.Seleccionado).Sum(x => x.Cantidad * x.PrecioUnitario);
                var resultados = carrito.Items.Where(i => i.Seleccionado).Sum(x => x.Cantidad);

                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Success",
                    Message = "Cantidad actualizada",
                    Id = usuarioId,
                    CodeResponse = 200,
                    Object = itemDto,
                    Resultado = resultados,
                    Total = total
                };
            }
            catch(Exception ex)
            {
                return new BaseResponse<CarritoItemDTO> 
                { 
                    RespCode = "Error",
                    CodeResponse = 500, 
                    Message = "Error: " + ex.Message };
            }
        }

        public async Task<BaseResponse<CarritoItemDTO>> SumarProducto(int usuarioId, int productoId)
        {
            var producto = new AgregarAlCarritoDto
            {
                UsuarioId = usuarioId,
                ProductoId = productoId,
                Cantidad = 1
            };

            return await AgregarProducto(producto);
        }

        public async Task<BaseResponse<bool>> VaciarCarrito(int usuarioId)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(usuarioId);

                if (carrito == null || !carrito.Items.Any())
                {
                    return new BaseResponse<bool>
                    {
                        RespCode = "Success",
                        Message = "El carrito se encuentra vacio",
                        CodeResponse = 200,
                        Object = true
                    };
                }

                _carritoRepo.Clear(carrito);
                var guardado = await _carritoRepo.SaveChangesAsync();

                return new BaseResponse<bool>
                {
                    RespCode = guardado ? "Success" : "Error",
                    CodeResponse = guardado ? 200 : 500,
                    Message = guardado ? "Carrito vaciado con éxito" : "Error al vaciar",
                    Object = guardado
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse<bool> 
                { 
                    RespCode = "Error", 
                    CodeResponse = 500, 
                    Message = "Error al vaciar carrito: " + ex.Message };
            }

        }

        public async Task<BaseResponse<CarritoItemDTO>> SeleccionarProducto(int usuarioId, int productoId, bool seleccionado)
        {
            try
            {
                var carrito = await _carritoRepo.ObtenerCarrito(usuarioId);
                if (carrito == null)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        CodeResponse = 404,
                        Message = "Carrito no encontrado"
                    };
                }

                var existeProducto = carrito?.Items.FirstOrDefault(i => i.ProductoId == productoId);
                if (existeProducto == null)
                {
                    return new BaseResponse<CarritoItemDTO>
                    {
                        RespCode = "Error",
                        CodeResponse = 404,
                        Message = "Producto no encontrado en carrito"
                    };
                }

                existeProducto.Seleccionado = seleccionado;
                _carritoRepo.ActualizarItem(existeProducto);
                await _carritoRepo.SaveChangesAsync();

                var itemDto = new CarritoItemDTO
                {
                    ProductoId = existeProducto.ProductoId,
                    Nombre = existeProducto.Producto?.Nombre ?? "Producto",
                    Cantidad = existeProducto.Cantidad,
                    UsuarioId = usuarioId,
                    PrecioUnitario = existeProducto.PrecioUnitario,
                    Seleccionado = existeProducto.Seleccionado
                };

                var total = carrito.Items.Where(i => i.Seleccionado).Sum(x => x.Cantidad * x.PrecioUnitario);
                var resultados = carrito.Items.Where(i => i.Seleccionado).Sum(x => x.Cantidad);

                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Success",
                    CodeResponse = 200,
                    Message = seleccionado ? "Producto seleccionado" : "Producto desmarcado",
                    Object = itemDto,
                    Total = total,
                    Resultado = resultados
                };
            }
            catch(Exception ex)
            {
                return new BaseResponse<CarritoItemDTO>
                {
                    RespCode = "Error",
                    CodeResponse = 500,
                    Message = "Error al actualizar selección: " + ex.Message
                };
            }
        }

        public async Task<BaseResponse<OrdenResumenDto>> ProcesarPedido(ProcesarPedidoDTO dto)
        {
            var carrito = await _carritoRepo.ObtenerCarrito(dto.UsuarioId);
            if (carrito == null || !carrito.Items.Any())
            {
                return new BaseResponse<OrdenResumenDto>
                {
                    RespCode = "Error",
                    CodeResponse = 404,
                    Message = "El usuario no tiene productos"
                };
            }

            try
            {
                var resultado = await _transactionManager.ExecuteAsync(async () =>
                {
                    var total = carrito.Items.Where(i => i.Seleccionado).Sum(i => i.Cantidad * i.PrecioUnitario);

                    var nuevaOrden = new Orden
                    {
                        UsuarioId = dto.UsuarioId,
                        Estado = EstadoOrden.PendientePago,
                        Total = total,
                        FechaCreacion = DateTime.Now,
                    };

                    await _ordenRepo.Create(nuevaOrden);

                    var nuevaOrdenItem = carrito.Items.Where(i => i.Seleccionado).Select(item => new OrdenItem
                    {
                        Orden = nuevaOrden,
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario,
                        SubTotal = item.Cantidad * item.PrecioUnitario,
                    }).ToList();

                    await _ordenRepo.AgregarItem(nuevaOrdenItem);

                    foreach(var item in carrito.Items.Where(i => i.Seleccionado))
                    {
                        int exito = await _inventarioRepo.RestarStock(item.ProductoId, item.Cantidad);

                        if (exito == 0)
                            throw new Exception($"Sin stock para el producto {item.ProductoId}");
                    }

                    return nuevaOrden;
                });


                var stripeIntent = await _stripeService.CrearIntentoPago(resultado.Total);

                var detallesTarjeta = await _stripeService.ObtenerDetallesMetodoPago(dto.PaymentMethodId);
                detallesTarjeta.UsuarioId = dto.UsuarioId;

                await _metodoPagoRepo.Create(detallesTarjeta);
                await _metodoPagoRepo.SaveChangeAsync();

                var pago = new Pago
                {
                    OrdenId = resultado.Id,
                    Monto = resultado.Total,
                    Estado = EstadoPago.Pendiente,
                    MetodoPagoId = detallesTarjeta.Id,
                    Referencia = stripeIntent.Id,
                    FechaPago = DateTime.Now
                };

                await _pagoRepo.Create(pago);
                var guardado = await _pagoRepo.SaveChangeAsync();

                if (!guardado)
                {
                    return new BaseResponse<OrdenResumenDto>
                    {
                        RespCode = "Error",
                        CodeResponse = 500,
                        Message = "Error al guardar datos de pago"
                    };
                }

                var respuesta = new OrdenResumenDto
                {
                    OrdenId = resultado.Id,
                    Total = resultado.Total,
                    Estado = resultado.Estado.ToString(),
                    Fecha = resultado.FechaCreacion,
                    Items = carrito.Items.Where(i => i.Seleccionado).Select(i => new OrdenItemDTO
                    {
                        ProductoId = i.ProductoId,
                        Nombre = i.Producto.Nombre,
                        Cantidad = i.Cantidad,
                        SubTotal = i.Cantidad * i.PrecioUnitario,
                        UsuarioId = dto.UsuarioId
                    }).ToList(),
                    ClientSecret = stripeIntent.ClientSecret
                };


                return new BaseResponse<OrdenResumenDto>
                {
                    RespCode = "Success",
                    CodeResponse = 200,
                    Id = resultado.Id,
                    Message = "Orden generada exitosamente",
                    Object = respuesta
                };

            }
            catch(Exception ex)
            {
                return new BaseResponse<OrdenResumenDto>
                {
                    RespCode = "Error",
                    CodeResponse = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<BaseResponse<bool>> ConfirmarPagoExitoso(string paymentIntentId)
        {
            try
            {
                var pago = await _pagoRepo.ObtenerPorReferenecia(paymentIntentId);

                if (pago == null)
                    return new BaseResponse<bool> { RespCode = "Error", Message = "Pago no encontrado", CodeResponse = 404 };

                if (pago.Estado == EstadoPago.Aprobado)
                    return new BaseResponse<bool> { RespCode = "Success" , Message = "Pago ya procesado", Object = true };

                pago.Estado = EstadoPago.Aprobado;
                pago.FechaPago = DateTime.Now;
                _pagoRepo.Update(pago);

                var orden = await _ordenRepo.ObtenerPorId(pago.OrdenId);
                orden.Estado = EstadoOrden.Pagada;
                _ordenRepo.Uptade(orden);

                foreach (var item in orden.Items)
                {
                    await _inventarioRepo.ConfirmarSalida(item.ProductoId, item.Cantidad);
                }

                var carrito = await _carritoRepo.ObtenerCarrito(orden.UsuarioId);
                if (carrito != null)
                    _carritoRepo.Clear(carrito);

                var guardado = await _pagoRepo.SaveChangeAsync();

                if (!guardado)
                    throw new Exception("Error al persistir los cambios finales en la base de datos.");

                return new BaseResponse<bool>
                {
                    RespCode = "Success",
                    CodeResponse = 200,
                    Message = "Pago confirmado y stock actualizado",
                    Object = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse<bool>
                { 
                    RespCode = "Success", 
                    Message = ex.Message, 
                    CodeResponse = 500 
                };
            }
        }

        public async Task<BaseResponse<bool>> ManejarPagoFallido(string paymentIntentId)
        {
            var pago = await _pagoRepo.ObtenerPorReferenecia(paymentIntentId);
            if (pago == null) 
                return new BaseResponse<bool> 
                {
                    RespCode = "Error",
                    CodeResponse = 404,
                    Message = "Pago no encontrado"
                };

            pago.Estado = EstadoPago.Rechazado;
            _pagoRepo.Update(pago);

            var orden = await _ordenRepo.ObtenerPorId(pago.OrdenId);
            orden.Estado = EstadoOrden.Cancelada;
            _ordenRepo.Uptade(orden);

            foreach (var item in orden.Items)
            {
                await _inventarioRepo.RegresarStock(item.ProductoId, item.Cantidad);
            }

            await _pagoRepo.SaveChangeAsync();
            return new BaseResponse<bool> 
            { 
                RespCode = "Success", 
                Message = "Stock liberado tras pago fallido",
                CodeResponse = 200
            };
        }

    }
}

