namespace FooBarAirlineCompany.Domain
{
    public class Document
    {
        public int Id { get; set; }
        
        public DocumentTypeLookup? Type { get; set; }
        
        public string? Series { get; set; }
    }
}