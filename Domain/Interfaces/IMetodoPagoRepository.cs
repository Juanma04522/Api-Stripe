using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IMetodoPagoRepository
    {
        Task Create(MetodoPago metodoPago);
        Task<bool> SaveChangeAsync();
        Task<List<MetodoPago>> ObtenerPorUsuario(int usuarioId);
    }
}
