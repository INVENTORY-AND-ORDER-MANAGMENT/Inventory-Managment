using Inventory.DataAccess.Data;
using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;

namespace Inventory.DataAccess.Repository
{
    /// <summary>
    /// Repository implementation for IssueOrder entity operations.
    /// </summary>
    public class IssueOrderRepository : Repository<IssueOrder>, IIssueOrderRepository
    {
        public IssueOrderRepository(AppDbContext db) : base(db)
        {
        }
    }
}
