using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Passenger;

namespace FooBarAirlineCompany.Application.Services.Abstractions
{
    public interface IPassengersService
    {
        public Task<IEnumerable<PassengerDto>> GetPassengersByTicketIdAsync(int ticketId);
        
        public Task UpdatePassengerAsync(UpdatePassengerDto passenger);
        
        public Task DeletePassenger(int passengerId);
    }
}