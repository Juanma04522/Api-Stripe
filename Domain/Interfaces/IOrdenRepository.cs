using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IOrdenRepository
    {
        Task Create(Orden orden);
        void Delete(OrdenItem item);
        void Uptade(Orden orden);
        Task AgregarItem(IEnumerable<OrdenItem> item);
        Task<bool> SaveChangeAsync();
        Task<Orden> ObtenerPorId(int ordenId)
    }
}
