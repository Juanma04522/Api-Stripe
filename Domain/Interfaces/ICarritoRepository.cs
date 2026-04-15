using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICarritoRepository
    {
        Task<Carrito> ObtenerCarrito(int usuarioId);
        Task Create(Carrito carrito);
        void Update(Carrito carrito);
        void DeleteItem(CarritoItem item);
        void Clear(Carrito carrito);
        Task<bool> SaveChangesAsync();
        Task AgregarItem(CarritoItem item);
        void ActualizarItem(CarritoItem item);

    }
}
