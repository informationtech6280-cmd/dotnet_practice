namespace practice_webAPI.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public string BrandName { get; set; }

        public string CategoryName { get; set; }

        public string Thumbnail { get; set; }
    }
}
