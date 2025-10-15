using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Report;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Application.Services.Abstractions;

namespace FooBarAirlineCompany.Application.Services
{
    public class ReportsService(IReportsRepository reportsRepository): IReportsService
    {
        public async Task<ReportDto> GetReportAsync(int passengerId, DateTime from, DateTime to)
        {
            var report = await reportsRepository.GetReportAsync(passengerId, from, to);
            return new ReportDto
            {
                Entries = report.Entries.Select(e => new ReportEntryDto()
                {
                    ArrivalAirport = new AirportDto()
                    {
                        Id = e.ArrivalAirport.Id,
                        Name = e.ArrivalAirport.Name
                    },
                    DepartureAirport = new AirportDto()
                    {
                        Id = e.DepartureAirport.Id,
                        Name = e.DepartureAirport.Name
                    },
                    DepartureDate = e.DepartureDate,
                    PurchaseDate = e.PurchaseDate,
                    IsCompleted = e.IsCompleted,
                    TicketId = e.TicketId
                }).ToList()
            };
        }
    }
}