using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class MetodoPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public MetodoPagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Create(MetodoPago metodoPago)
        {
            await _context.MetodosPago.AddAsync(metodoPago);
        }

        public async Task<List<MetodoPago>> ObtenerPorUsuario(int usuarioId)
        {
            return await _context.MetodosPago
                .Where(x => x.UsuarioId == usuarioId)
                .ToListAsync();
        }

        public async Task<bool> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
}
