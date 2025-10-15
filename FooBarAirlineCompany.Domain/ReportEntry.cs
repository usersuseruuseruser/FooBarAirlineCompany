namespace FooBarAirlineCompany.Domain
{
    /// <summary>
    /// Этой сущности нет в бд, она формируется на основе других сущностей
    /// </summary>
    public class ReportEntry
    {
        public int TicketId { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        
        public DateTime DepartureDate { get; set; }
        
        public required AirportLookup DepartureAirport { get; set; }
        
        public required AirportLookup ArrivalAirport { get; set; }
        
        public bool IsCompleted { get; set; }
    }
}