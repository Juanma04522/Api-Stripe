using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class MetodoPago
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public string Tipo { get; set; }
        public string Marca { get; set; }
        public string UltimosCuatro { get; set; }
        public string Expiracion { get; set; }
        public string TokenProveedor { get; set; }
    }
}
