using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public enum EstadoOrden
    {
        Creada = 1,
        PendientePago = 2, 
        Pagada = 3,
        Enviada = 4,
        Entregada = 5,
        Cancelada = 6,
        Expirada = 7
    }
}
