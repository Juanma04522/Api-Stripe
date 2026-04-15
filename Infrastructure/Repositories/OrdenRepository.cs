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
        public class OrdenRepository : IOrdenRepository
        {
            private readonly ApplicationDbContext _context;

            public OrdenRepository(ApplicationDbContext context) => _context = context;

            public async Task Create(Orden orden)
            {
                await _context.Ordenes.AddAsync(orden);
            }

            public void Delete(OrdenItem item)
            {
                _context.OrdenItems.Remove(item);
            }

            public async Task AgregarItem(IEnumerable<OrdenItem> item)
            {
                await _context.OrdenItems.AddRangeAsync(item);
            }

            public void Uptade(Orden orden)
            {
                _context.Ordenes.Update(orden);
            }

            public async Task<bool> SaveChangeAsync()
            {
                return await _context.SaveChangesAsync() > 0;
            }

            public async Task<Orden> ObtenerPorId(int ordenId)
            {
                return _context.Ordenes.FirstOrDefault(o => o.Id == ordenId);
            }
        }
    }
