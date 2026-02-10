using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.Api.Infrastructure.Idempotency;
using Payments.Api.Models.Requests;
using Payments.Api.Services.Interfaces;
using Payments.Api.Middleware;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly PaymentRequestValidator _validator;
        private readonly PaymentResponseMapper _mapper;

        public PaymentsController(
            IPaymentService paymentService,
            PaymentRequestValidator validator,
            PaymentResponseMapper mapper)
        {
            _paymentService = paymentService;
            _validator = validator;
            _mapper = mapper;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
        {
            try
            {
                _validator.Validate(request);
                var response = await _paymentService.ProcessPayment(request);

                return _mapper.Map(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
