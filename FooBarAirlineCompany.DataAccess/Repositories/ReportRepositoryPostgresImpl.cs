using System.Data;
using Dapper;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.DataAccess.Repositories
{
    public class ReportRepositoryPostgresImpl(IDbConnection dbConnection): IReportsRepository
    {
        public async Task<Report> GetReportAsync(int passengerId, DateTime from, DateTime to)
        {
            const string sql = @"
            SELECT
                t.ticket_id                 AS TicketId,
                t.purchase_date             AS PurchaseDate,
                t.departure_date            AS DepartureDate,

                dep.id   AS dep_marker,
                dep.id   AS Id,
                dep.name AS Name,

                arr.id   AS arr_marker,
                arr.id   AS Id,
                arr.name AS Name,

                CASE
                    WHEN t.arrival_date IS NOT NULL AND t.arrival_date <= NOW() THEN TRUE
                    WHEN t.arrival_date IS NULL AND t.departure_date <= NOW() THEN TRUE
                    ELSE FALSE
                END AS IsCompleted
            FROM flight_tickets t
            JOIN ticket_passenger tp ON tp.ticket_id = t.ticket_id
            JOIN airports dep ON dep.id = t.departure_airport_id
            JOIN airports arr ON arr.id = t.arrival_airport_id
            WHERE tp.passenger_id = @PassengerId
              AND (
                    (t.arrival_date BETWEEN @From AND @To)
                 OR (t.purchase_date BETWEEN @From AND @To)
              )
            ORDER BY t.departure_date NULLS LAST, t.purchase_date;";

            var rows = await dbConnection.QueryAsync<
                ReportEntry,
                AirportLookup,
                AirportLookup,
                ReportEntry
            >(
                sql,
                (e, dep, arr) =>
                {
                    e.DepartureAirport = dep;
                    e.ArrivalAirport   = arr;
                    return e;
                },
                new { PassengerId = passengerId, From = from, To = to },
                splitOn: "dep_marker,arr_marker"
            );

            return new Report { Entries = rows.ToList() };
        }
    }
}