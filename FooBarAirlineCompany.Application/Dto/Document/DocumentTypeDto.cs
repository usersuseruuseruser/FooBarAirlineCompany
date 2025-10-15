using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto.Document
{
    public class DocumentTypeDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id типа документов должен быть > 0")]
        public int Id { get; set; }
        
        [RegularExpression(".+")]
        public required string Type { get; set; }
    }
}