namespace FooBarAirlineCompany.Domain
{
    public class Passenger
    {
        public int Id { get; set; }
        
        public required string FirstName { get; set; }
        
        public required string Surname { get; set; }
        
        /// <summary>
        /// Надеюсь, отчество на английском переводится так...
        /// </summary>
        public string? Patronymic { get; set; }
        
        public required List<Document> Documents { get; set; }
    }
}