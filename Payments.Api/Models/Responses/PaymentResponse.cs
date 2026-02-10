namespace Payments.Api.Models.Responses
{
    public class PaymentResponse
    {
        public string PaymentId { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
