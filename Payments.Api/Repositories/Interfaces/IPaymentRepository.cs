using Payments.Api.Models;
using System.Threading.Tasks;

namespace Payments.Api.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetByReferenceId(string referenceId);
        Task SaveAsync(Payment payment);

    }
}
