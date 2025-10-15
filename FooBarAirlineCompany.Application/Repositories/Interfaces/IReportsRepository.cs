using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.Application.Repositories.Interfaces
{
    public interface IReportsRepository
    {
        Task<Report> GetReportAsync(int passengerId, DateTime from, DateTime to);
    }
}