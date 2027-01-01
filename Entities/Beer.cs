using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Beer
    {
        private const decimal StrongBeerAlcoholThreshold = 6.99m;
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? BrandId { get; set; }
        public decimal Alcohol { get; set; }
        public bool IsStrongBeer() => Alcohol > StrongBeerAlcoholThreshold;
    }
}
