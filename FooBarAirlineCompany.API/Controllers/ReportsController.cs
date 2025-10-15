using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FooBarAirlineCompany.API.Controllers
{
    [ApiController]
    public class ReportsController(IReportsService reportsService): ControllerBase
    {
        [SwaggerOperation(Summary = "Получение отчета по пассажиру за указанный период")]
        [HttpGet("api/reports/{passengerId}")]
        public async Task<IActionResult> GetReport(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int passengerId,
            [FromQuery] DateTime from,
            [FromQuery] DateTime to
            )
        {
            var report = await reportsService.GetReportAsync(passengerId, from, to);
            return Ok(report);
        }
    }
}