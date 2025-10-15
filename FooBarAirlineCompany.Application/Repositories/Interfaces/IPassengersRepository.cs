using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.Application.Repositories.Interfaces
{
    public interface IPassengersRepository
    {
        public Task<List<Passenger>> GetPassengersByTicketIdAsync(int ticketId);
        
        public Task UpdatePassengerAsync(Passenger passenger);
        
        public Task DeletePassengerAsync(int passengerId);
    }
}