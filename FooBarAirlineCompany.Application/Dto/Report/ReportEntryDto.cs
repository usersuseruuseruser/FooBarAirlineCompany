namespace FooBarAirlineCompany.Application.Dto.Report
{
    public class ReportEntryDto
    {
        public int TicketId { get; set; }
        
        public DateTime PurchaseDate { get; set; }
        
        public DateTime DepartureDate { get; set; }
        
        public required AirportDto DepartureAirport { get; set; }
        
        public required AirportDto ArrivalAirport { get; set; }
        
        public bool IsCompleted { get; set; }
    }
}