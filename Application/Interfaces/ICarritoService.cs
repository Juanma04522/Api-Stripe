using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICarritoService
    {
        Task<BaseResponse<CarritoItemDTO>> AgregarProducto(AgregarAlCarritoDto dto);
        Task<BaseResponse<CarritoItemDTO>> ObtenerProducto(int usuarioId);
        Task<BaseResponse<CarritoItemDTO>> RestarProducto(int usuarioId, int productoId);
        Task<BaseResponse<CarritoItemDTO>> SumarProducto(int usuarioId, int productoId);
        Task<BaseResponse<CarritoItemDTO>> SeleccionarProducto(int usuarioId, int productoId, bool seleccionado);
        Task<BaseResponse<bool>> EliminarProducto(int usuarioId, int productoId);
        Task<BaseResponse<bool>> VaciarCarrito(int usuarioId);

        Task<BaseResponse<OrdenResumenDto>> ProcesarPedido(ProcesarPedidoDTO dto);
        Task<BaseResponse<bool>> ConfirmarPagoExitoso(string paymentMethodId);
    }
}
