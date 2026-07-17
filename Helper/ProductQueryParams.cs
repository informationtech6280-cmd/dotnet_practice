namespace practice_webAPI.Helper
{
    public class ProductQueryParams
    {
        // Searching
        public string? Search { get; set; }

        // Filtering
        public int? CategoryId { get; set; }

        public int? BrandId { get; set; }

        // Sorting
        public string? SortBy { get; set; }

        // Pagination
        private const int MaxPageSize = 20;

        public int PageNumber { get; set; } = 1;

        private int pageSize = 5;

        public int PageSize
        {
            get => pageSize;

            set => pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
    }
}
