using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto.Passenger
{
    public class UpdatePassengerDocumentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id документов должен быть > 0")]
        public int Id { get; set; }
        
        // Самая простая валидация серии документа
        [RegularExpression(".+")]
        public required string Series { get; set; }
    }
}