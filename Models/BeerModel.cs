namespace Models
{
    public class BeerModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? BrandId { get; set; }
        public decimal Alcohol { get; set; }
    }
}
