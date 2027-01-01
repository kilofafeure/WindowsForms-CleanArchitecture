using ApplicationBusiness.Interfaces;
using Entities;

namespace ApplicationBusiness
{
    public class AddBeer(IBeerRepository repository)
    {
        private readonly IBeerRepository _repository = repository;

        public async Task ExecuteAsync(Beer beer)
        {
            if (string.IsNullOrWhiteSpace(beer.Name))
            {
                throw new ArgumentException("Beer name is required.");
            }

            if (beer.Alcohol <= 0m || beer.Alcohol > 100m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(beer.Alcohol),
                    "Alcohol percentage must be greater than 0 and no more than 100.");
            }

            var normalizedName = beer.Name.Trim();

            if (await _repository.ExistsByNameAsync(normalizedName))
            {
                throw new InvalidOperationException(
                    $"The beer name '{normalizedName}' is already taken.");
            }

            beer.Name = normalizedName;
            await _repository.AddAsync(beer);
        }
    }
}
