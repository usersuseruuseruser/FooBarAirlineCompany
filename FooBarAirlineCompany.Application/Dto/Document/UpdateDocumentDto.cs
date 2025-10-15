using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto.Document
{
    public class UpdateDocumentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id документов должен быть > 0")]
        public int Id { get; set; }
        
        public required UpdateDocumentTypeDto Type { get; set; }
        
        // Самая простая валидация серии документа
        [RegularExpression(".+")]
        public required string Series { get; set; }
    }
}