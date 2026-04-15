using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Carrito
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public List<CarritoItem> Items { get; set; } = new List<CarritoItem>();
        public DateTime FechaCreacion { get; set; }
    }
}
