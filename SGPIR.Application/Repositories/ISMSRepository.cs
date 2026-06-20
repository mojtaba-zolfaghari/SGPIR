using SGPIR.Domain.Entities;
using System.Linq.Expressions;

namespace SGPIR.Application.Repositories
{
    public interface ISMSRepository
    {
        Task<bool> AnyAsync(Expression<Func<SMS, bool>> predicate);
        Task AddSMSToQueue(SMS product);
    }
}
