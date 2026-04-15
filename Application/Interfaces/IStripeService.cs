using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IStripeService
    {
        Task<StripeIntentDto> CrearIntentoPago(decimal monto, string moneda = "mxn");
        Task<MetodoPago> ObtenerDetallesMetodoPago(string paymentMethodId);
    }
}
