API de Comercio Electrónico con .NET 8 

API robusta y escalable desarrollada para una plataforma de e-commerce, enfocada en la implementación de patrones de diseño profesionales y seguridad en transacciones.

## Stack Tecnológico
* **Backend:** .NET 8 (Web API)
* **Arquitectura:** Clean Architecture (Domain, Application, Infrastructure, API)
* **Persistencia:** Entity Framework Core & SQL Server
* **Pagos:** Stripe API Integration (PaymentIntents & Webhooks)
* **Patrones:** Repository Pattern, Unit of Work, DTOs

## Características Principales
* **Gestión de Carritos:** Lógica completa para sumar, restar y seleccionar productos.
* **Procesamiento de Pagos:** Integración real con Stripe para confirmación asíncrona mediante Webhooks.
* **Control de Inventario:** Sistema de reserva de stock y liberación automática en caso de pagos fallidos.
* **Respuestas Estandarizadas:** Uso de clases genéricas para contratos de API consistentes.
