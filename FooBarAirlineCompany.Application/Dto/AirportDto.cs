using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto
{
    public class AirportDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id аэропорта должен быть > 0")]
        public int Id { get; set; }
        
        [RegularExpression(".+")]
        public string Name { get; set; } = null!;
    }
}