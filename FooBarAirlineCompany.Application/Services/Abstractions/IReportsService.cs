using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Report;

namespace FooBarAirlineCompany.Application.Services.Abstractions
{
    public interface IReportsService
    {
        Task<ReportDto> GetReportAsync(int passengerId, DateTime from, DateTime to);
    }
}