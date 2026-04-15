using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stripe;
using Microsoft.Extensions.Configuration;
using Application.DTOs;
using Domain.Entities;

namespace Infrastructure.Services
{
    public class StripeService : IStripeService
    {
        private readonly string _secretKey;

        public StripeService(IConfiguration config)
        {
            _secretKey = config["Stripe:SecretKey"];
            StripeConfiguration.ApiKey = _secretKey;
        }

        public async Task<StripeIntentDto> CrearIntentoPago(decimal monto, string moneda = "mxn")
        {
            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(monto * 100),
                Currency = moneda,
                PaymentMethodTypes = new List<string> { "card" }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            return new StripeIntentDto
            {
                Id = intent.Id,
                ClientSecret = intent.ClientSecret
            };
        }

        public async Task<MetodoPago> ObtenerDetallesMetodoPago(string paymentIntentId)
        {
            var services = new PaymentMethodService();
            var paymentMethod = await services.GetAsync(paymentIntentId);

            return new MetodoPago
            {
                Tipo = paymentMethod.Type,
                UltimosCuatro = paymentMethod.Card.Last4,
                Expiracion = $"{paymentMethod.Card.ExpMonth}/{paymentMethod.Card.ExpYear}",
                TokenProveedor = paymentMethod.Id
            };
        }

    }
}
