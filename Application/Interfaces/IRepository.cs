using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBusiness.Interfaces
{
    public interface IRepository<T>
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task<bool> EditAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
