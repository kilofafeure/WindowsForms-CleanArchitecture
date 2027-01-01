using ApplicationBusiness.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class BeerRepository(AppDbContext context) : IBeerRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<bool> ExistsByNameAsync(string name, int? excludingBeerId = null)
        {
            return await _context.Beers
                .AnyAsync(beer => beer.Name == name
                    && (excludingBeerId == null || beer.Id != excludingBeerId));
        }

        public async Task<IEnumerable<Beer>> GetBeersByBrandIdAsync(int brandId)
            => await _context.Beers
                    .Where(beer => beer.BrandId == brandId)
                    .Select(beer => new Beer
                    {
                        Id = beer.Id,
                        Name = beer.Name,
                        Alcohol = beer.Alcohol,
                        BrandId = beer.BrandId
                    })
                    .ToListAsync();

        public async Task AddAsync(Beer entity)
        {
            var beerModel = new Models.BeerModel
            {
                Name = entity.Name,
                Alcohol = entity.Alcohol,
                BrandId = entity.BrandId
            };

            await _context.AddAsync(beerModel);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Beer>> GetAllAsync()
            => await _context.Beers.Select(b => new Beer
            {
                Id = b.Id,
                Name = b.Name,
                Alcohol = b.Alcohol,
                BrandId = b.BrandId
            }).ToListAsync();

        public async Task<Beer?> GetByIdAsync(int id)
        {
            var beerModel = await _context.Beers.FindAsync(id);

            return beerModel is null
                ? null
                : new Beer
                {
                    Id = beerModel.Id,
                    Name = beerModel.Name,
                    Alcohol = beerModel.Alcohol,
                    BrandId = beerModel.BrandId
                };
        }

        public async Task<bool> EditAsync(Beer entity)
        {
            var beerModel = await _context.Beers.FindAsync(entity.Id);

            if (beerModel is null)
                return false;

            beerModel.Name = entity.Name;
            beerModel.Alcohol = entity.Alcohol;
            beerModel.BrandId = entity.BrandId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var beerModel = await _context.Beers.FindAsync(id);
            if (beerModel is null)
                return false;

            _context.Beers.Remove(beerModel);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
