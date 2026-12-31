using ApplicationBusiness.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BrandRepository(AppDbContext context) : IBrandRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> ExistsByNameAsync(string name, int? excludingBrandId = null)
        {
            return await _context.Brands
                .AnyAsync(brand => brand.Name == name
                    && (excludingBrandId == null || brand.Id != excludingBrandId));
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

        public async Task<bool> EditAsync(Brand entity)
        {
            var brandModel = await _context.Brands.FindAsync(entity.Id);

            if (brandModel is null)
                return false;

            brandModel.Name = entity.Name;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var brandModel = await _context.Brands.FindAsync(id);
            if (brandModel is null)
                return false;

            _context.Brands.Remove(brandModel);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
