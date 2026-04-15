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
    public class InventarioRepository : IInventarioRepository
    {
        private readonly ApplicationDbContext _context;

        public InventarioRepository(ApplicationDbContext context) => _context = context;

        public async Task<Inventario> ObtenerCantidad(int productoId)
        {
            return await _context.Inventarios
                .Include(i => i.Producto)
                .FirstOrDefaultAsync(i => i.ProductoId == productoId);
        }

        public async Task<int> RestarStock(int productoId, int cantidad)
        {
            var producto = await _context.Inventarios
                .FirstOrDefaultAsync(i => i.ProductoId == productoId);

            if (producto == null || producto.CantidadDisponible < cantidad)
                return 0;

            producto.CantidadDisponible -= cantidad;
            producto.CantidadReservada += cantidad;

            return 1;

        }

        public async Task ConfirmarSalida(int productoId, int cantidad)
        {
            var producto = await _context.Inventarios
                .FirstOrDefaultAsync(i => i.ProductoId == productoId);

            if (producto == null)
                return;

            producto.CantidadReservada -= cantidad;
        }

        public async Task<bool> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task RegresarStock(int productoId, int cantidad)
        {
            var inventario = await _context.Inventarios
                .FirstOrDefaultAsync(i => i.ProductoId == productoId);

            if (inventario != null)
            {
                inventario.CantidadDisponible += cantidad;
                _context.Inventarios.Update(inventario);
            }
        }

    }
}
