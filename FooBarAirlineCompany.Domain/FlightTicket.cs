namespace FooBarAirlineCompany.Domain
{
    /// <summary>
    /// Авиабилет
    /// </summary>
    public class FlightTicket
    {
        // В тз сказано про OrderId, но думаю Order и Ticket - одинаковые сущности в данном случае (один заказ - один билет)
        public int TicketId { get; set; }
        
        // Здесь могло бы быть вместо OrderId FlightId, но в тз его нет
        
        public required AirportLookup DepartureAirport { get; set; }
        
        public required AirportLookup ArrivalAirport { get; set; }
        
        public required AirlineCompanyLookup AirlineCompany { get; set; }

        public List<Passenger> Passengers { get; set; } = new();
        
        public DateTime DepartureDate { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        
        public DateTime? ArrivalDate { get; set; }
    }
}