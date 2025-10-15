using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Document;
using FooBarAirlineCompany.Application.Dto.Passenger;
using FooBarAirlineCompany.Application.Dto.Ticket;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Application.Services.Abstractions;

namespace FooBarAirlineCompany.Application.Services
{
    public class FlightTicketsService(
        IFlightTicketsRepository flightTicketsRepository
        ): IFlightTicketsService
    {
        public async Task<IEnumerable<FlightTicketDto>> GetFlightTicketsAsync()
        {
            var flightTickets = await flightTicketsRepository.GetFlightTicketsAsync();
            
            // По-хорошему здесь использовать mapster/mapperly/automapper
            // (зависит от кодстайла, я бы выбрал что угодно но не automapper),
            // но для простоты примера сделаем маппинг вручную
            return flightTickets.Select(MapToDto);
        }

        public async Task<FlightTicketDto> GetFullInfoAboutFlightTicketAsync(int flightTicketId)
        {
            var flightTicket = await flightTicketsRepository.GetFullInfoAboutFlightTicketAsync(flightTicketId);
            
            return MapToDto(flightTicket);
        }

        public async Task UpdateFlightTicketAsync(UpdateFlightTicketDto flightTicket)
        {
            // По-хорошему здесь использовать fluent validation, но для простоты примера сделаем простейшую валидацию
            if (flightTicket.TicketId == 12345)
            {
                throw new ValidationException("Id билета не может быть 12345");
            }

            var domainFlightTicket = MapToDomain(flightTicket);
            
            await flightTicketsRepository.UpdateFlightTicketAsync(domainFlightTicket);
        }

        public async Task DeleteFlightTicketAsync(int flightTicketId)
        {
            await flightTicketsRepository.DeleteFlightTicketAsync(flightTicketId);
        }
        
        private static FlightTicketDto MapToDto(Domain.FlightTicket flightTicket) => new FlightTicketDto
        {
            PurchaseDate = flightTicket.PurchaseDate,
            DepartureDate = flightTicket.DepartureDate,
            TicketId = flightTicket.TicketId,
            ArrivalDate = flightTicket.ArrivalDate,
            AirlineCompany = new CompanyDto
            {
                Id = flightTicket.AirlineCompany.Id,
                Name = flightTicket.AirlineCompany.Name!
            },
            ArrivalAirport = new AirportDto()
            {
                Name = flightTicket.ArrivalAirport.Name!,
                Id = flightTicket.ArrivalAirport.Id
            },
            DepartureAirport = new AirportDto()
            {
                Name = flightTicket.DepartureAirport.Name!,
                Id = flightTicket.DepartureAirport.Id
            },
            Passengers = flightTicket.Passengers.Select(p => new PassengerDto()
            {
                Id = p.Id,
                Patronymic = p.Patronymic,
                Surname = p.Surname,
                FirstName = p.FirstName,
                Documents = p.Documents.Select(d => new DocumentDto()
                {
                    Id = d.Id,
                    Series = d.Series,
                    Type = new DocumentTypeDto()
                    {
                        Id = d.Type.Id,
                        Type = d.Type.Name!
                    }
                })
            })
        };
        
        private static Domain.FlightTicket MapToDomain(UpdateFlightTicketDto flightTicket) => new Domain.FlightTicket
        {
            TicketId = flightTicket.TicketId,
            PurchaseDate = flightTicket.PurchaseDate,
            DepartureDate = flightTicket.DepartureDate,
            ArrivalDate = flightTicket.ArrivalDate,
            AirlineCompany = new Domain.AirlineCompanyLookup()
            {
                Id = flightTicket.AirlineCompany.Id,
            },
            ArrivalAirport = new Domain.AirportLookup()
            {
                Id = flightTicket.ArrivalAirport.Id,
            },
            DepartureAirport = new Domain.AirportLookup
            {
                Id = flightTicket.DepartureAirport.Id,
            },
        };
    }
}