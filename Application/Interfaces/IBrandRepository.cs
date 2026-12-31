using ApplicationBusiness.Interfaces;
using Entities;

namespace ApplicationBusiness.Interfaces
{
    public interface IBrandRepository : IRepository<Brand>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludingBrandId = null);
    }
}
