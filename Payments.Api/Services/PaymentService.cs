using Payments.Api.Models;
using Payments.Api.Models.Requests;
using Payments.Api.Models.Responses;
using Payments.Api.Repositories.Interfaces;
using Payments.Api.Services.Interfaces;
using System.Threading.Tasks;

namespace Payments.Api.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(IPaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaymentResponse> ProcessPayment(PaymentRequest request)
        {
            var existing = await _repository.GetByReferenceId(request.ReferenceId);
            if (existing != null)
            {
                return MapResponse(existing, "Duplicate request detected.");
            }

            Payment payment;

            if (request.Amount > 10_000)
            {
                payment = new Payment
                {
                    ReferenceId = request.ReferenceId,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Status = PaymentStatus.Rejected,
                    RejectionReason = "Amount exceeds allowed limit."
                };
            }
            else if (request.Amount > 5_000)
            {
                payment = new Payment
                {
                    ReferenceId = request.ReferenceId,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Status = PaymentStatus.InProgress
                };
            }
            else
            {
                payment = new Payment
                {
                    ReferenceId = request.ReferenceId,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Status = PaymentStatus.Success
                };
            }

            await _repository.SaveAsync(payment);
            return MapResponse(payment, "Payment processed");

        }

        private static PaymentResponse MapResponse(Payment payment, string message)
        {
            return new PaymentResponse
            {
                PaymentId = payment.ReferenceId,
                Status = payment.Status,
                Message = payment.RejectionReason ?? message
            };
        }

    }
}
