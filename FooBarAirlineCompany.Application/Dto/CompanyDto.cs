using System.ComponentModel.DataAnnotations;

namespace FooBarAirlineCompany.Application.Dto
{
    public class CompanyDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Id компании должен быть > 0")]
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}