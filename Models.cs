using System.ComponentModel.DataAnnotations;

namespace BizSmart.Api
{
    public class Vendor
    {
        public int Id { get; set; }
        [Required] public string? Name { get; set; }
        public string? Service { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        [Required] public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class Booking
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public DateTime When { get; set; }
        public string? Notes { get; set; }
    }
}
