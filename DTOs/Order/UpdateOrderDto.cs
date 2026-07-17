namespace practice_webAPI.DTOs.Order
{
    public class UpdateOrderDto
    {
        public DateTime OrderDate { get; set; }

        public string Status { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
