using System.Data;
using Dapper;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.DataAccess.Repositories
{
    public class FlightTicketsRepositoryPostgresImpl(IDbConnection connection): IFlightTicketsRepository
    {
        public async Task<List<FlightTicket>> GetFlightTicketsAsync()
        {
            const string sql = @"
            SELECT
                t.ticket_id,                
                t.departure_date,
                t.arrival_date,
                t.purchase_date,

                dep.id   AS dep_marker,
                dep.id   AS id,
                dep.name AS name,

                arr.id   AS arr_marker,
                arr.id   AS id,
                arr.name AS name,

                ac.id    AS ac_marker,
                ac.id    AS id,
                ac.name  AS name
            FROM flight_tickets t
            JOIN airports dep ON dep.id = t.departure_airport_id
            JOIN airports arr ON arr.id = t.arrival_airport_id
            JOIN airline_companies ac ON ac.id = t.airline_company_id
            ORDER BY t.purchase_date DESC, t.departure_date DESC;";

            var items = await connection.QueryAsync<
                FlightTicket, AirportLookup, AirportLookup, AirlineCompanyLookup, FlightTicket
            >(
                sql,
                (t, dep, arr, ac) =>
                {
                    t.DepartureAirport = dep;
                    t.ArrivalAirport   = arr;
                    t.AirlineCompany   = ac;
                    return t;
                },
                splitOn: "dep_marker,arr_marker,ac_marker"
            );

            return items.ToList();
        }

        public async Task<FlightTicket> GetFullInfoAboutFlightTicketAsync(int flightTicketId)
        {
            const string sql = @"
            SELECT
                t.ticket_id,
                t.departure_date,
                t.arrival_date,
                t.purchase_date,

                dep.id   AS dep_marker,
                dep.id   AS id,
                dep.name AS name,

                arr.id   AS arr_marker,
                arr.id   AS id,
                arr.name AS name,

                ac.id    AS ac_marker,
                ac.id    AS id,
                ac.name  AS name,

                p.id         AS p_marker,
                p.id         AS id,
                p.first_name AS FirstName,
                p.surname    AS Surname,
                p.patronymic AS Patronymic,

                d.id     AS d_marker,
                d.id     AS id,
                d.series AS Series,

                dt.id    AS dt_marker,
                dt.id    AS id,
                dt.name  AS name
            FROM flight_tickets t
            JOIN airports dep             ON dep.id = t.departure_airport_id
            JOIN airports arr             ON arr.id = t.arrival_airport_id
            JOIN airline_companies ac     ON ac.id  = t.airline_company_id
            JOIN ticket_passenger tp      ON tp.ticket_id = t.ticket_id        
            JOIN passengers p             ON p.id = tp.passenger_id
            JOIN documents d              ON d.passenger_id = p.id
            JOIN document_types_lookup dt ON dt.id = d.type_id
            WHERE t.ticket_id = @TicketId
            ORDER BY p.id, d.id;";

            FlightTicket? ticket = null;
            var passengersById = new Dictionary<int, Passenger>();

            await connection.QueryAsync<
                FlightTicket,          
                AirportLookup,         
                AirportLookup,       
                AirlineCompanyLookup,  
                Passenger,            
                Document,             
                DocumentTypeLookup,   
                FlightTicket
            >(
                sql,
                (t, dep, arr, ac, p, d, dt) =>
                {
                    if (ticket is null)
                    {
                        ticket = t;
                        ticket.Passengers ??= new List<Passenger>();
                        ticket.DepartureAirport = dep;
                        ticket.ArrivalAirport   = arr;
                        ticket.AirlineCompany   = ac;
                    }

                    if (!passengersById.TryGetValue(p.Id, out var existingPassenger))
                    {
                        p.Documents ??= new List<Document>();
                        passengersById[p.Id] = p;
                        ticket!.Passengers.Add(p);
                        existingPassenger = p;
                    }

                    d.Type = dt;
                    if (!existingPassenger.Documents.Any(x => x.Id == d.Id))
                        existingPassenger.Documents.Add(d);

                    return t;
                },
                new { TicketId = flightTicketId },
                splitOn: "dep_marker,arr_marker,ac_marker,p_marker,d_marker,dt_marker"
            );

            if (ticket is null)
                throw new KeyNotFoundException($"Билет с TicketId={flightTicketId} не найден.");

            return ticket;
        }

        public async Task UpdateFlightTicketAsync(FlightTicket flightTicket)
        {
            // В тз не сказано, что можно менять пассажиров в билете, поэтому меняем только поля билета
            // Если бы сказано было, то тут делал бы транзакцию и в двух запросах изменял существующие записи и удалял лишние
            const string sql = @"
            UPDATE flight_tickets
            SET
                departure_airport_id = @DepartureAirportId,
                arrival_airport_id   = @ArrivalAirportId,
                airline_company_id   = @AirlineCompanyId,
                departure_date       = @DepartureDate,
                arrival_date         = @ArrivalDate,
                purchase_date        = @PurchaseDate
            WHERE ticket_id = @TicketId;";  

            var affected = await connection.ExecuteAsync(sql, new
            {
                TicketId = flightTicket.TicketId,
                DepartureAirportId = flightTicket.DepartureAirport.Id,
                ArrivalAirportId   = flightTicket.ArrivalAirport.Id,
                AirlineCompanyId   = flightTicket.AirlineCompany.Id,
                flightTicket.DepartureDate,
                flightTicket.ArrivalDate,
                flightTicket.PurchaseDate
            });

            if (affected == 0)
                throw new KeyNotFoundException($"Билет с TicketId={flightTicket.TicketId} не найден.");
        }

        public async Task DeleteFlightTicketAsync(int flightTicketId)
        {
            const string sql = @"DELETE FROM flight_tickets WHERE ticket_id = @TicketId;";
            var affected = await connection.ExecuteAsync(sql, new { TicketId = flightTicketId });

            if (affected == 0)
                throw new KeyNotFoundException($"Билет с TicketId={flightTicketId} не найден.");
        }
    }
}