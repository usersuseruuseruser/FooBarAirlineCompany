using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto.Ticket;
using FooBarAirlineCompany.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FooBarAirlineCompany.API.Controllers
{
    [ApiController]
    public class FlightTicketsController(IFlightTicketsService flightTicketsService): ControllerBase
    {
        [SwaggerOperation(Summary = "Получение всех авиабилетов")]
        [HttpGet("api/tickets")]
        public async Task<IActionResult> GetFlightTickets()
        {
            var tickets = await flightTicketsService.GetFlightTicketsAsync();

            return Ok(tickets);
        }
        
        [SwaggerOperation(Summary = "Получение полной информации об авиабилете по его идентификатору")]
        [HttpGet("api/tickets/{flightTicketId}")]
        public async Task<IActionResult> GetFullInfoAboutFlightTicket(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int flightTicketId
            )
        {
            var ticket = await flightTicketsService.GetFullInfoAboutFlightTicketAsync(flightTicketId);

            return Ok(ticket);
        }
        
        [SwaggerOperation(Summary = "Обновление информации об авиабилете")]
        [HttpPut("api/tickets")]
        public async Task<IActionResult> UpdateFlightTicket(
            [FromBody] UpdateFlightTicketDto flightTicket
            )
        {
            await flightTicketsService.UpdateFlightTicketAsync(flightTicket);

            return NoContent();
        }
        
        [SwaggerOperation(Summary = "Удаление авиабилета по его идентификатору")]
        [HttpDelete("api/tickets/{flightTicketId}")]
        public async Task<IActionResult> DeleteFlightTicket(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int flightTicketId
            )
        {
            await flightTicketsService.DeleteFlightTicketAsync(flightTicketId);

            return NoContent();
        }
    }
}