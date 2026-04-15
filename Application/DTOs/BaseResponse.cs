using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class BaseResponse<T>
    {
        public int Id { get; set; }
        public string RespCode { get; set; }
        public int CodeResponse { get; set; }
        public string Message { get; set; }
        public string Warning { get; set; }
        public T Object { get; set; }
        public List<T> List { get; set; }
        public string TimeStamp { get; set; }
        public decimal Total { get; set; }
        public int Resultado { get; set; }
    }
}
