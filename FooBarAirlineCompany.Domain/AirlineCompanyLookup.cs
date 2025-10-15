namespace FooBarAirlineCompany.Domain
{
    /// <summary>
    /// Таблица-справочник с компаниями-перевозчиками. Lookup таблицы это дополнительные джоины при получении данных, но
    /// они позволяют получать плюсы нормализации данных. Trade-offs, но пусть здесь они будут
    /// </summary>
    public class AirlineCompanyLookup
    {
        public int Id { get; set; }
        
        public string? Name { get; set; }
    }
}