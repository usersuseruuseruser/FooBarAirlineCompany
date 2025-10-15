using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto.Document
{
    public class UpdateDocumentTypeDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id типа документов должен быть > 0")]
        public int Id { get; set; }
    }
}