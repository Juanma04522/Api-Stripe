using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly ICarritoService _carService;

        public CarritoController(ICarritoService carService)
        {
            _carService = carService;
        }

        [HttpGet("{usuarioId}")]
        public async Task<ActionResult<BaseResponse<CarritoItemDTO>>> ObtenerCarrito([FromRoute] int usuarioId)
        {
            var result = await _carService.ObtenerProducto(usuarioId);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpPost("agregar")]
        public async Task<ActionResult<BaseResponse<CarritoItemDTO>>> Agregar([FromBody] AgregarAlCarritoDto dto)
        {
            var result = await _carService.AgregarProducto(dto);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpPost("sumar/{usuarioId}/{productoId}")]
        public async Task<ActionResult<BaseResponse<CarritoItemDTO>>> Sumar([FromRoute] int usuarioId, [FromRoute] int productoId)
        {
            var result = await _carService.SumarProducto(usuarioId, productoId);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpPost("restar/{usuarioId}/{productoId}")]
        public async Task<ActionResult<BaseResponse<CarritoItemDTO>>> Restar([FromRoute] int usuarioId, [FromRoute] int productoId)
        {
            var result = await _carService.RestarProducto(usuarioId, productoId);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpPatch("seleccionar")]
        public async Task<ActionResult<BaseResponse<CarritoItemDTO>>> Seleccionar([FromQuery] int usuarioId, [FromQuery] int productoId, [FromQuery] bool seleccionado)
        {
            var result = await _carService.SeleccionarProducto(usuarioId, productoId, seleccionado);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpDelete("eliminar/{usuarioId}/{productoId}")]
        public async Task<ActionResult<BaseResponse<bool>>> Eliminar([FromRoute] int usuarioId, [FromRoute] int productoId)
        {
            var result = await _carService.EliminarProducto(usuarioId, productoId);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpDelete("vaciar/{usuarioId}")]
        public async Task<ActionResult<BaseResponse<bool>>> Vaciar([FromRoute] int usuarioId)
        {
            var result = await _carService.VaciarCarrito(usuarioId);
            return StatusCode(result.CodeResponse, result);
        }

        [HttpPost("procesar-pedido")]
        public async Task<ActionResult<BaseResponse<OrdenResumenDto>>> ProcesarPedido([FromBody] ProcesarPedidoDTO dto)
        {
            // Este es el corazón del checkout
            var result = await _carService.ProcesarPedido(dto);
            return StatusCode(result.CodeResponse, result);
        }
    }
}