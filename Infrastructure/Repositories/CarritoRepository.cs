using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CarritoRepository : ICarritoRepository
    {
        private readonly ApplicationDbContext _context;

        public CarritoRepository(ApplicationDbContext context) => _context = context;
        public void Clear(Carrito carrito)
        {
            var itemAEliminar = carrito.Items.Where(i => i.CarritoId == carrito.Id && i.Seleccionado);

            _context.CarritoItems.RemoveRange(itemAEliminar);
               
        }

        public async Task Create(Carrito carrito)
        {
            await _context.Carritos.AddAsync(carrito);
        }

        public void DeleteItem(CarritoItem item)
        {
            _context.CarritoItems.Remove(item);
        }

        public async Task<Carrito> ObtenerCarrito(int usuarioId)
        {
            return await _context.Carritos
                .Include(i => i.Items)
                .ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(i => i.UsuarioId == usuarioId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public void Update(Carrito carrito)
        {
            _context.Carritos.Update(carrito);
        }

        public async Task AgregarItem(CarritoItem item)
        {
            await _context.CarritoItems.AddAsync(item);
        }

        public void ActualizarItem(CarritoItem item)
        {
            _context.CarritoItems.Update(item);
        }


    }
}
