using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto.Ticket
{
    public class UpdateFlightTicketDto
    {
        // В тз сказано про OrderId, но думаю Order и Ticket - одинаковые сущности в данном случае (один заказ - один билет)
        [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")]
        public int TicketId { get; set; }
        
        // Здесь могло бы быть вместо OrderId FlightId, но в тз его нет
        
        public required UpdateAirportDto DepartureAirport { get; set; }
        
        public required UpdateAirportDto ArrivalAirport { get; set; }
        
        public required UpdateCompanyDto AirlineCompany { get; set; }

        public DateTime DepartureDate { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        
        public DateTime? ArrivalDate { get; set; }
    }
}