using ApplicationBusiness.Interfaces;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationBusiness
{
    public class EditBeer(IBeerRepository repository)
    {
        private readonly IBeerRepository _repository = repository;

        public async Task ExecuteAsync(Beer beer)
        {
            if (string.IsNullOrWhiteSpace(beer.Name))
            {
                throw new ArgumentException("Beer name cannot be empty, it's mandatory.");
            }

            var normalizedName = beer.Name.Trim();

            if (await _repository.ExistsByNameAsync(normalizedName, beer.Id))
            {
                throw new InvalidOperationException(
                    $"The beer name '{normalizedName}' is already taken.");
            }

            beer.Name = normalizedName;
            if (!await _repository.EditAsync(beer))
            {
                throw new InvalidOperationException(
                    $"Beer identifier '{beer.Id}' does not exist.");
            }
        }
    }
}
