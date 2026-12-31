using ApplicationBusiness.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BeerRepository(AppDbContext context) : IBeerRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> ExistsByNameAsync(string name, int? excludingBrandId = null)
        {
            return await _context.Brands
                .AnyAsync(beer => beer.Name == name
                    && (excludingBrandId == null || beer.Id != excludingBrandId));
        }

        public async Task AddAsync(Beer entity)
        {
            var beerModel = new Models.BeerModel
            {
                Name = entity.Name
            };

            await _context.AddAsync(beerModel);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Beer>> GetAllAsync()
            => await _context.Brands.Select(b => new Beer
            {
                Id = b.Id,
                Name = b.Name
            }).ToListAsync();

        public async Task<Beer?> GetByIdAsync(int id)
        {
            var beerModel = await _context.Brands.FindAsync(id);

            return beerModel is null
                ? null
                : new Beer
                {
                    Id = beerModel.Id,
                    Name = beerModel.Name
                };
        }

        public async Task<bool> EditAsync(Beer entity)
        {
            var beerModel = await _context.Brands.FindAsync(entity.Id);

            if (beerModel is null)
                return false;

            beerModel.Name = entity.Name;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var beerModel = await _context.Brands.FindAsync(id);
            if (beerModel is null)
                return false;

            _context.Brands.Remove(beerModel);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
