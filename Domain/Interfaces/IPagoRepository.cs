using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPagoRepository
    {
        Task Create(Pago pago);
        void Update(Pago pago);
        Task<bool> SaveChangeAsync();

        Task<Pago> ObtenerPorReferenecia(string paymentIntentId);
    }
}
