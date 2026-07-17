namespace practice_webAPI.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Title { get; set; }

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        public string Description { get; set; }

        public string Thumbnail { get; set; }
    }
}
