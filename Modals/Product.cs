using System.ComponentModel.DataAnnotations;

namespace practice_webAPI.Modals
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name ="Category")]      
        public int CategoryID { get; set; } 
        public Category Categories { get; set; }
        [Required]
        [Display(Name = "Brand")]
        public int BrandID { get; set; }
        public Brand Brands { get; set; }


        [Required]
        [Range(1, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 100000)]
        public int Stock { get; set; }

        public decimal Rating { get; set; } = 0;

        [Required]
        public string Thumbnail { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }
    }
}
