using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class OrdenResumenDto
    {
        public int OrdenId { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }
        public List<OrdenItemDTO> Items {  get; set; }
        public string ClientSecret { get; set; }
    }
}
