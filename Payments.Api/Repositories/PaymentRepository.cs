using Payments.Api.Models;
using Payments.Api.Repositories.Interfaces;
using Payments.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Payments.Api.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentsDbContext _db;

        public PaymentRepository(PaymentsDbContext db)
        {
            _db = db;
        }

        public async Task<Payment?> GetByReferenceId(string referenceId)
        {
            return await _db.Payments.FirstOrDefaultAsync(p => p.ReferenceId == referenceId);
        }

        public async Task SaveAsync(Payment payment)
        {
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
        }
    }
}
