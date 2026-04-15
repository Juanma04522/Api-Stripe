using Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Orden
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public decimal Total { get; set; }
        public List<OrdenItem> Items { get; set; } = new List<OrdenItem>();
        public EstadoOrden Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
