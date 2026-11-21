using System.Diagnostics.CodeAnalysis;

namespace Elayio.Entities
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Booking
    {
        public int Id { get; set; }
        // Foreign Key & Navigation Property για το Apartment
        public int ApartmentId { get; set; }
        public Apartment Apartment { get; set; } = null!;
        // Foreign Key & Navigation Property για τον Customer
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; }

        public Booking() {}

        public Booking(int id, Apartment apartment, Customer customer, DateTime checkIn, DateTime checkOut, BookingStatus status)
        {
            Id = id;
            ApartmentId = apartment.Id;
            Apartment = apartment;
            CustomerId = customer.Id;
            Customer = customer;
            CheckIn = checkIn;
            CheckOut = checkOut;
            Status = status;

            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            if (Apartment != null)
            {
                int nights = (CheckOut - CheckIn).Days;
                TotalPrice = nights * Apartment.PricePerNight;
            }
        }
    }
}
