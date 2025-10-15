using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto.Document;

namespace FooBarAirlineCompany.Application.Dto.Passenger
{
    public class UpdatePassengerDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id пассажира должен быть > 0")]
        public int Id { get; set; }
        
        [RegularExpression(".+")]
        public required string FirstName { get; set; }
        
        [RegularExpression(".+")]
        public required string Surname { get; set; }
        
        /// <summary>
        /// Надеюсь, отчество на английском переводится так...
        /// </summary>
        [RegularExpression(".+")]
        public string? Patronymic { get; set; }
        
        public required IEnumerable<UpdatePassengerDocumentDto> Documents { get; set; }
    }
}