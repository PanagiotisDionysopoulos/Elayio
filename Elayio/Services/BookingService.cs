using Elayio.Data;
using Elayio.DTOs;
using Elayio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Elayio.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        // Constructor Injection: Η ASP.NET Core μας δίνει έτοιμο το AppDbContext
        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public List<Booking> GetBookings()
        {
            // Διαβάζουμε τις κρατήσεις και χρησιμοποιούμε .Include() 
            // για να φέρουμε και τα συνδεδεμένα αντικείμενα (Apartment & Customer)
            return _context.Bookings
                .Include(b => b.Apartment)
                .Include(b => b.Customer)
                .ToList();
        }

        public Booking CreateBooking(CreateBookingDto dto)
        {
            // 1. Βρίσκουμε το διαμέρισμα και τον πελάτη στη βάση βάσει των IDs
            var apartment = _context.Apartments.Find(dto.ApartmentId);
            //var customer = _context.Customers.Find(dto.CustomerId);

            if (apartment == null )
            {
                throw new Exception("Apartment not found");
            }

            // --- ΕΛΕΓΧΟΣ ΔΙΑΘΕΣΙΜΟΤΗΤΑΣ ---
            if (!IsApartmentAvailable(dto.ApartmentId, dto.CheckIn, dto.CheckOut))
            {
                throw new Exception("Το διαμέρισμα δεν είναι διαθέσιμο για τις επιλεγμένες ημερομηνίες.");
            }

            var customer = _context.Customers.FirstOrDefault(c => c.Email == dto.Email);
            if (customer == null)
            {
                customer = new Customer
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email
                };
                _context.Customers.Add(customer);
            }

            // 2. Δημιουργούμε την οντότητα Booking (το ID = 0 σημαίνει ότι η βάση θα δώσει νέο ID)
            var booking = new Booking(
                id: 0,
                apartment: apartment,
                customer: customer,
                checkIn: dto.CheckIn,
                checkOut: dto.CheckOut,
                status: BookingStatus.Pending
            );

            // 3. Ενημερώνουμε το EF Core και εκτελούμε το SQL INSERT
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return booking;
        }

        public List<AvailableApartmentDto> GetAvailableApartments(DateTime checkIn, DateTime checkOut, int guests)
        {
            int nights = (checkOut - checkIn).Days;
            if (nights <= 0)
            {
                throw new Exception("Η ημερομηνία Check-out πρέπει να είναι μετά την ημερομηνία Check-in.");
            }

            // Φιλτράρουμε αρχικά βάσει χωρητικότητας
            var candidateApartments = _context.Apartments
                .Where(a => a.Capacity >= guests)
                .ToList();

            var availableApartments = new List<AvailableApartmentDto>();

            // Ελέγχουμε τη διαθεσιμότητα για καθένα από τα υποψήφια διαμερίσματα
            foreach (var apartment in candidateApartments)
            {
                if (IsApartmentAvailable(apartment.Id, checkIn, checkOut))
                {
                    availableApartments.Add(new AvailableApartmentDto
                    {
                        ApartmentId = apartment.Id,
                        Name = apartment.Name,
                        Capacity = apartment.Capacity,
                        PricePerNight = apartment.PricePerNight,
                        TotalNights = nights,
                        TotalPrice = nights * apartment.PricePerNight
                    });
                }
            }

            return availableApartments;
        }

        public Booking ConfirmBooking(int bookingId)
        {
            // 1. Αναζήτηση της κράτησης βάσει Id
            var booking = _context.Bookings.Find(bookingId);
            if (booking == null)
            {
                throw new Exception("Booking not found");
            }

            // 2. Έλεγχος αν η κράτηση είναι ήδη ακυρωμένη
            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new Exception("Δεν μπορείτε να επιβεβαιώσετε μια ακυρωμένη κράτηση.");
            }

            // 3. Αλλαγή του status σε Confirmed
            booking.Status = BookingStatus.Confirmed;

            // 4. Αποθήκευση της αλλαγής στη βάση
            _context.SaveChanges();

            return booking;
        }
        private bool IsApartmentAvailable(int apartmentId, DateTime checkIn, DateTime checkOut)
        {
            // Επιστρέφει true αν ΔΕΝ υπάρχει καμία ενεργή κράτηση που να επικαλύπτεται
            return !_context.Bookings.Any(b =>
                b.ApartmentId == apartmentId &&
                b.Status != BookingStatus.Cancelled && // Αγνοούμε τις ακυρωμένες
                b.CheckIn < checkOut &&
                checkIn < b.CheckOut
            );
        }

        public Booking CancelBooking(int bookingId)
        {
            var booking = _context.Bookings.Find(bookingId);
            if (booking == null)
            {
                throw new Exception("Booking not found");
            }
            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new Exception("Δεν μπορείτε να ακυρώσετε μια ακυρωμένη κράτηση.");
            }

            // 3. Αλλαγή του status σε Cancelled
            booking.Status = BookingStatus.Cancelled;

            // 4. Αποθήκευση της αλλαγής στη βάση
            _context.SaveChanges();

            return booking;
        }
    }
}