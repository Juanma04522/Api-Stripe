using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Inventario
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }
        public int CantidadDisponible { get; set; }
        public int CantidadReservada { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
