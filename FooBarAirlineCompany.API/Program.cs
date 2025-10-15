using System.Data;
using Dapper;
using FooBarAirlineCompany.API.DiExtensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.EnableAnnotations();
});
builder.Services.AddInfrastructure(builder);
builder.Services.AddApplication();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Типа накатываем миграции. Для тестов пойдет
await using (var scope = app.Services.CreateAsyncScope())
{
    var connection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
    
    var createTableQuery = @"
    -- Чистим на случай перезапуска
    DROP TABLE IF EXISTS ticket_passenger       CASCADE;
    DROP TABLE IF EXISTS documents              CASCADE;
    DROP TABLE IF EXISTS passengers             CASCADE;
    DROP TABLE IF EXISTS flight_tickets         CASCADE;
    DROP TABLE IF EXISTS airline_companies      CASCADE;
    DROP TABLE IF EXISTS airports               CASCADE;
    DROP TABLE IF EXISTS document_types_lookup  CASCADE;

    CREATE TABLE airports (
        id      INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        name    TEXT NOT NULL
    );

    CREATE TABLE airline_companies (
        id      INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        name    TEXT NOT NULL
    );

    CREATE TABLE document_types_lookup (
        id    INT PRIMARY KEY,  
        name  TEXT NOT NULL
    );

    CREATE TABLE passengers (
        id          INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        first_name  TEXT NOT NULL,
        surname     TEXT NOT NULL,
        patronymic  TEXT
    );

    CREATE TABLE flight_tickets (
        ticket_id            INT PRIMARY KEY,
        departure_airport_id INT NOT NULL REFERENCES airports(id),
        arrival_airport_id   INT NOT NULL REFERENCES airports(id),
        airline_company_id   INT NOT NULL REFERENCES airline_companies(id),
        departure_date       TIMESTAMPTZ NOT NULL,
        arrival_date         TIMESTAMPTZ,
        purchase_date        TIMESTAMPTZ NOT NULL
    );

    CREATE TABLE ticket_passenger (
        ticket_id    INT NOT NULL REFERENCES flight_tickets(ticket_id) ON DELETE CASCADE,
        passenger_id INT NOT NULL REFERENCES passengers(id) ON DELETE CASCADE,
        PRIMARY KEY (ticket_id, passenger_id)
    );

    CREATE TABLE documents (
        id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        passenger_id  INT  NOT NULL REFERENCES passengers(id) ON DELETE CASCADE,
        type_id       INT NOT NULL REFERENCES document_types_lookup(id),
        series        TEXT NOT NULL
    );

    -- Индексы под частые выборки
    CREATE INDEX ix_ticket_purchase_date ON flight_tickets(purchase_date);
    CREATE INDEX ix_ticket_departure_date ON flight_tickets(departure_date);
    CREATE INDEX ix_tp_passenger ON ticket_passenger(passenger_id);
    CREATE INDEX ix_docs_passenger ON documents(passenger_id);
    ";
    await connection.ExecuteAsync(createTableQuery);

    const string insertTestDataCommand = @"-- Справочники
    INSERT INTO airports(name) VALUES
      ('Moscow SVO'),    -- id 1
      ('Saint Petersburg LED'), -- id 2
      ('Sochi AER');     -- id 3

    INSERT INTO airline_companies(name) VALUES
      ('Aeroflot'),   -- id 1
      ('S7 Airlines');-- id 2

    INSERT INTO document_types_lookup(id, name) VALUES
      (1, 'Passport'),
      (2,   'National ID');

    INSERT INTO passengers(first_name, surname, patronymic) VALUES
      ('Ivan',  'Petrov', 'Sergeevich'), -- id 1
      ('Olga',  'Sidorova', NULL);       -- id 2

    INSERT INTO documents(passenger_id, type_id, series) VALUES
      (1, 1, '45 01 123456'),
      (1, 2, '46 01 123456'),
      (2, 2, '40 11 654321');

    INSERT INTO flight_tickets(ticket_id, departure_airport_id, arrival_airport_id, airline_company_id,
                               departure_date, arrival_date, purchase_date)
    VALUES
      (1001, 1, 2, 1,
       '2025-01-10 10:00+03', '2025-01-10 12:00+03', '2024-12-20 09:00+03'),

      (1002, 2, 3, 2,
       '2025-02-15 09:00+03', '2025-02-15 12:30+03', '2025-01-05 14:00+03'),

      (1003, 1, 3, 1,
       '2025-01-20 08:00+03', '2025-01-20 10:30+03', '2025-01-03 10:00+03'),

      (1004, 3, 1, 1,
       '2024-12-25 18:00+03', '2024-12-25 20:00+03', '2024-12-01 12:00+03');

    INSERT INTO ticket_passenger(ticket_id, passenger_id) VALUES
      (1001, 1), (1001, 2),  
      (1002, 1),             
      (1003, 2);             
    ";
    
    await connection.ExecuteAsync(insertTestDataCommand);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();