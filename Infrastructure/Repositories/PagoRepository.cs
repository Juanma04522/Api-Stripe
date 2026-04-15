using Domain.Interfaces;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PagoRepository : IPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public PagoRepository(ApplicationDbContext context) => _context = context;

        public async Task Create(Pago pago)
        {
            await _context.Pagos.AddAsync(pago);
        }

        public void Update(Pago pago)
        {
            _context.Pagos.Update(pago);
        }

        public async Task<bool> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Pago> ObtenerPorReferenecia(string paymentIntentId)
        {
            return await _context.Pagos
                .Include(p => p.Orden)
                .FirstOrDefaultAsync(p => p.Referencia == paymentIntentId);
        }
    }
}
