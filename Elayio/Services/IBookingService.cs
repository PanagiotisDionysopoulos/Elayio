using Elayio.Entities;
using Elayio.DTOs;

namespace Elayio.Services
{
    public interface IBookingService
    {
        List<Booking> GetBookings();
        Booking CreateBooking(CreateBookingDto dto);
        Booking ConfirmBooking(int bookingId);
        Booking CancelBooking(int bookingId);
        List<AvailableApartmentDto> GetAvailableApartments(DateTime checkIn, DateTime checkOut, int guests);
    }
}
