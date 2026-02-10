using Payments.Api.Models.Requests;
using Payments.Api.Models.Responses;

namespace Payments.Api.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponse> ProcessPayment(PaymentRequest request);

    }
}
