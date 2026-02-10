using Payments.Api.Models.Requests;

namespace Payments.Api.Infrastructure.Idempotency
{
    public class PaymentRequestValidator
    {
        public void Validate(PaymentRequest request)
        {
            if (request == null)
                throw new ArgumentException("Invalid request payload.");

            if (request.Amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(request.Currency))
                throw new ArgumentException("Currency is required.");

            if (string.IsNullOrWhiteSpace(request.ReferenceId))
                throw new ArgumentException("ReferenceId is required.");
        }
    }
}
