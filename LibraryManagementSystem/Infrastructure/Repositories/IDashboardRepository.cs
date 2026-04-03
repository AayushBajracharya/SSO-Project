using Domain.Entities.Modles;

namespace Infrastructure.Repositories
{
    public interface IDashboardRepository
    {
        Task<Dashboard> GetDashboardDataAsync();

        Task<IEnumerable<OverdueBorrower>> GetOverdueBorrowersAsync();
    }
}
