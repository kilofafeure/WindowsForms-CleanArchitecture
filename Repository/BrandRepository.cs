using ApplicationBusiness.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BrandRepository(AppDbContext context) : IBrandRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Brands
                .AnyAsync(b => b.Name == name);
        }

        public async Task AddAsync(Brand entity)
        {
            var brandModel = new Models.BrandModel
            {
                Name = entity.Name
            };

            await _context.AddAsync(brandModel);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Brand>> GetAllAsync()
            => await _context.Brands.Select(b => new Brand
            {
                Id = b.Id,
                Name = b.Name
            }).ToListAsync();

        public async Task<Brand?> GetByIdAsync(int id)
        {
            var brandModel = await _context.Brands.FindAsync(id);

            return brandModel is null
                ? null
                : new Brand
                {
                    Id = brandModel.Id,
                    Name = brandModel.Name
                };
        }
  
    }
}
