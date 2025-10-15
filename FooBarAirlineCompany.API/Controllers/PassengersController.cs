using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto.Passenger;
using FooBarAirlineCompany.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FooBarAirlineCompany.API.Controllers
{
    [ApiController]
    public class PassengersController(IPassengersService passengersService): ControllerBase
    {
        [SwaggerOperation(Summary = "Получение всех пассажиров по идентификатору авиабилета")]
        [HttpGet("api/tickets/{ticketId}/passengers")]
        public async Task<IActionResult> GetPassengersByTicketId(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int ticketId
            )
        {
            var passengers = await passengersService.GetPassengersByTicketIdAsync(ticketId);
            return Ok(passengers);
        }
        
        [SwaggerOperation(Summary = "Обновление информации о пассажире")]
        [HttpPut("api/passengers")]
        public async Task<IActionResult> UpdatePassenger(
            [FromBody] UpdatePassengerDto passenger
            )
        {
            await passengersService.UpdatePassengerAsync(passenger);
            return NoContent();
        }
        
        [SwaggerOperation(Summary = "Удаление пассажира по его идентификатору")]
        [HttpDelete("api/passengers/{passengerId}")]
        public async Task<IActionResult> DeletePassenger(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int passengerId
            )
        {
            await passengersService.DeletePassenger(passengerId);
            return NoContent();
        }
    }
}