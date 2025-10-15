using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto.Passenger;

namespace FooBarAirlineCompany.Application.Dto.Ticket
{
    public class FlightTicketDto
    {
        // В тз сказано про OrderId, но думаю Order и Ticket - одинаковые сущности в данном случае (один заказ - один билет)
        [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")]
        public int TicketId { get; set; }
        
        // Здесь могло бы быть вместо OrderId FlightId, но в тз его нет
        
        public required AirportDto DepartureAirport { get; set; }
        
        public required AirportDto ArrivalAirport { get; set; }
        
        public required CompanyDto AirlineCompany { get; set; }

        public required IEnumerable<PassengerDto> Passengers { get; set; }
        
        public DateTime DepartureDate { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        
        public DateTime? ArrivalDate { get; set; }
    }
}