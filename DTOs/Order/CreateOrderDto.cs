namespace practice_webAPI.DTOs.Order
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; }
    }
}
