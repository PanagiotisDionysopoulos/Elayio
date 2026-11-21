namespace Elayio.DTOs
{
    public class AvailableApartmentDto
    {
        public int ApartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public int TotalNights { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
