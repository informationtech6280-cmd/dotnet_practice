namespace practice_webAPI.DTOs.Customer
{
    public class CustomerDto
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public bool IsActive { get; set; }
    }
}
