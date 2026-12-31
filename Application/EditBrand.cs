using ApplicationBusiness.Interfaces;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBusiness
{
    public class EditBrand(IBrandRepository repository)
    {
        private readonly IBrandRepository _repository = repository;

        public async Task ExecuteAsync(Brand brand)
        {
            if (string.IsNullOrWhiteSpace(brand.Name))
            {
                throw new ArgumentException("Brand name cannot be empty, it's mandatory.");
            }

            var normalizedName = brand.Name.Trim();

            if (await _repository.ExistsByNameAsync(normalizedName, brand.Id))
            {
                throw new InvalidOperationException(
                    $"The brand name '{normalizedName}' is already taken.");
            }

            brand.Name = normalizedName;
            if (!await _repository.EditAsync(brand))
            {
                throw new InvalidOperationException(
                    $"Brand identifier '{brand.Id}' does not exist.");
            }
        }
    }
}
