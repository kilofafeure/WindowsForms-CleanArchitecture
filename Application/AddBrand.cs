using ApplicationBusiness.Interfaces;
using Entities;

namespace ApplicationBusiness
{
    public class AddBrand(IBrandRepository repository)
    {
        private readonly IBrandRepository _repository = repository;

        public async Task ExecuteAsync(Brand brand)
        {
            if (string.IsNullOrWhiteSpace(brand.Name))
            {
                throw new ArgumentException("Brand name cannot be empty, it's mandatory.");
            }

            var normalizedName = brand.Name.Trim();

            if (await _repository.ExistsByNameAsync(normalizedName))
            {
                throw new InvalidOperationException(
                    $"The brand name '{normalizedName}' is already taken.");
            }

            brand.Name = normalizedName;
            await _repository.AddAsync(brand);
        }
    }
}
