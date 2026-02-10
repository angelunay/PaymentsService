using Microsoft.AspNetCore.Mvc;
using Payments.Api.Models;
using Payments.Api.Models.Responses;

namespace Payments.Api.Middleware
{
    public class PaymentResponseMapper
    {
        public IActionResult Map(PaymentResponse response)
        {
            return response.Status switch
            {
                PaymentStatus.Success => new OkObjectResult(response),
                PaymentStatus.InProgress => new ObjectResult(response) { StatusCode = 202 },
                PaymentStatus.Rejected => new UnprocessableEntityObjectResult(response),
                _ => new StatusCodeResult(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
