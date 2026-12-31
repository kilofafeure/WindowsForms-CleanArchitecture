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
                throw new ArgumentException("Beer name cannot be empty, it's mandatory.");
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
