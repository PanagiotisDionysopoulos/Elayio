using Microsoft.AspNetCore.Mvc;
using Elayio.Entities;
using Elayio.DTOs;
using Elayio.Services;
using Elayio.DTOs.Validators;
using FluentValidation;
using System.Threading.Tasks;


namespace Elayio.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        // Constructor Injection
        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var bookings = _bookingService.GetBookings();
            return Ok(bookings);
        }
        [HttpPost]
        public async Task<IActionResult> CreateBooking(
            [FromBody] CreateBookingDto dto, 
            [FromServices] IValidator<CreateBookingDto> validator) 
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            throw new NotImplementedException();

            var booking = _bookingService.CreateBooking(dto);
            return Ok(booking);
        }

        [HttpPost("{id}/confirm")]
        public IActionResult ConfirmBooking(int id)
        {
            try
            {
                var confirmedBooking = _bookingService.ConfirmBooking(id);
                return Ok(confirmedBooking);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("{id}/cancel")]
        public IActionResult CancelBooking(int id)
        {
            try
            {
                var canceledBooking = _bookingService.CancelBooking(id);
                return Ok(canceledBooking);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("available")]
        public IActionResult GetAvailableApartments(
            [FromQuery] DateTime checkIn,
            [FromQuery] DateTime checkOut,
            [FromQuery] int guests = 1)
        {
            try
            {
                var result = _bookingService.GetAvailableApartments(checkIn, checkOut, guests);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}