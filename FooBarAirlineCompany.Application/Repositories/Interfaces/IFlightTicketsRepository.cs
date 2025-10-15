using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.Application.Repositories.Interfaces
{
    public interface IFlightTicketsRepository
    {
        public Task<List<FlightTicket>> GetFlightTicketsAsync();
        
        public Task<FlightTicket> GetFullInfoAboutFlightTicketAsync(int flightTicketId);
        
        public Task UpdateFlightTicketAsync(FlightTicket flightTicket);
        
        public Task DeleteFlightTicketAsync(int flightTicketId);
    }
}