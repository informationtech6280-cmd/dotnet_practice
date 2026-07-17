namespace practice_webAPI.DTOs.Product
{
    public class CreateProductDto
    {
        public string Title { get; set; }

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        public string Description { get; set; }

        public string Thumbnail { get; set; }

        public int Stock { get; set; }   // Add this

        public decimal Rating { get; set; } // Optional
    }
}
