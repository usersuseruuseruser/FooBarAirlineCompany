using System.ComponentModel.DataAnnotations;
using System.Data;
using Dapper;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.DataAccess.Repositories
{
    public class PassengersRepositoryPostgresImpl(IDbConnection connection): IPassengersRepository
    {
        public async Task<List<Passenger>> GetPassengersByTicketIdAsync(int ticketId)
        {
            const string sql = @"
            SELECT
                p.id,
                p.first_name AS FirstName,
                p.surname    AS Surname,
                p.patronymic AS Patronymic,

                d.id     AS d_marker,
                d.id     AS id,
                d.series AS Series,

                dt.id    AS dt_marker,
                dt.id    AS id,
                dt.name  AS name
            FROM ticket_passenger tp
            JOIN passengers p             ON p.id = tp.passenger_id
            JOIN documents d              ON d.passenger_id = p.id
            JOIN document_types_lookup dt ON dt.id = d.type_id
            WHERE tp.ticket_id = @TicketId
            ORDER BY p.id, d.id;";

            var passengersById = new Dictionary<int, Passenger>();

            await connection.QueryAsync<
                Passenger,         
                Document,            
                DocumentTypeLookup, 
                Passenger
            >(
                sql,
                (p, d, dt) =>
                {
                    if (!passengersById.TryGetValue(p.Id, out var existing))
                    {
                        p.Documents ??= new List<Document>();
                        passengersById[p.Id] = p;
                        existing = p;
                    }

                    d.Type = dt;

                    if (!existing.Documents.Any(x => x.Id == d.Id))
                        existing.Documents.Add(d);

                    return p;
                },
                new { TicketId = ticketId },
                splitOn: "d_marker,dt_marker"
            );

            return passengersById.Values.ToList();
        }

        public async Task UpdatePassengerAsync(Passenger passenger)
        {
            // Обновляем только поля пассажира, не трогаем документы
            // Потому что логика обновления документов - трекиинг update, insert, deletet и чтобы это не шло через
            // n+1 - не такое уж и малое дело, а в задании не было требований по этому поводу
            
            const string sql = @"
            UPDATE passengers
            SET
                first_name = @FirstName,
                surname    = @Surname,
                patronymic = @Patronymic
            WHERE id = @Id;";

            var affected = await connection.ExecuteAsync(sql, new
            {
                passenger.Id,
                passenger.FirstName,
                passenger.Surname,
                passenger.Patronymic
            });

            if (affected == 0)
                throw new KeyNotFoundException($"Пассажир с Id={passenger.Id} не найден.");
        }

        public async Task DeletePassengerAsync(int passengerId)
        {
            var affected = await connection.ExecuteAsync(
                "DELETE FROM passengers WHERE id = @Id;",
                new { Id = passengerId });

            if (affected == 0)
            {
                throw new KeyNotFoundException($"Пассажир с Id={passengerId} не найден.");
            }
        }
    }
}