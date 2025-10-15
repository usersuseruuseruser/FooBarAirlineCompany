using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto
{
    public class UpdateAirportDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id аэропорта должен быть > 0")]
        public int Id { get; set; }
    }
}