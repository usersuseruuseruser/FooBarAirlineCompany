using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Document;
using FooBarAirlineCompany.Application.Dto.Passenger;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Application.Services.Abstractions;
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.Application.Services
{
    public class PassengersService(IPassengersRepository passengersRepository): IPassengersService
    {
        public async Task<IEnumerable<PassengerDto>> GetPassengersByTicketIdAsync(int ticketId)
        {
            var passengers = await passengersRepository.GetPassengersByTicketIdAsync(ticketId);
            
            // По-хорошему здесь использовать mapster/mapperly/automapper
            // (зависит от кодстайла, я бы выбрал что угодно но не automapper),
            // но для простоты примера сделаем маппинг вручную
            return passengers.Select(MapPassengerToDto);
        }

        public async Task UpdatePassengerAsync(UpdatePassengerDto passenger)
        {
            var domainPassenger = MapPassengerToDomain(passenger);
            
            await passengersRepository.UpdatePassengerAsync(domainPassenger);
        }

        public async Task DeletePassenger(int passengerId)
        {
            await passengersRepository.DeletePassengerAsync(passengerId);
        }
        
        private static PassengerDto MapPassengerToDto(Passenger passenger)
        {
            return new PassengerDto()
            {
                Id = passenger.Id,
                Patronymic = passenger.Patronymic,
                Surname = passenger.Surname,
                FirstName = passenger.FirstName,
                Documents = passenger.Documents.Select(d => new DocumentDto()
                {
                    Id = d.Id,
                    Series = d.Series!,
                    Type = new DocumentTypeDto()
                    {
                        Id = d.Type!.Id,
                        Type = d.Type.Name!
                    }
                })
            };
        }
        
        private static Passenger MapPassengerToDomain(UpdatePassengerDto passenger)
        {
            return new Passenger()
            {
                Id = passenger.Id,
                Patronymic = passenger.Patronymic,
                Surname = passenger.Surname,
                FirstName = passenger.FirstName,
                Documents = passenger.Documents.Select(d => new Document()
                {
                    Id = d.Id,
                    Series = d.Series
                }).ToList()
            };
        }
    }
}