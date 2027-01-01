using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBusiness.Interfaces
{
    public interface IBeerRepository: IRepository<Beer>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludingBeerId = null);
        Task<IEnumerable<Beer>> GetBeersByBrandIdAsync(int brandId);
    }
}
