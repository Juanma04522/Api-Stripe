using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IInventarioRepository
    {
        Task<Inventario> ObtenerCantidad(int productoId);
        Task<int> RestarStock(int productoId, int cantidad);
        Task ConfirmarSalida(int productoId, int cantidad);
        Task<bool> SaveChangeAsync();
        Task RegresarStock(int productoId, int cantidad);
    }
}
