using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Ticket;

namespace FooBarAirlineCompany.Application.Services.Abstractions
{
    public interface IFlightTicketsService
    {
        public Task<IEnumerable<FlightTicketDto>> GetFlightTicketsAsync();
        
        public Task<FlightTicketDto> GetFullInfoAboutFlightTicketAsync(int flightTicketId);
        
        public Task UpdateFlightTicketAsync(UpdateFlightTicketDto flightTicket);
        
        public Task DeleteFlightTicketAsync(int flightTicketId);
    }
}