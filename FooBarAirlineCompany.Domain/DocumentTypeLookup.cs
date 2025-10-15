namespace FooBarAirlineCompany.Domain
{
    /// <summary>
    /// Таблица-справочник с типами документов. Lookup таблицы это дополнительные джоины при получении данных, но
    /// они позволяют получать плюсы нормализации данных. Trade-offs, но пусть здесь они будут
    /// </summary>
    public class DocumentTypeLookup
    {
        public required int Id { get; set; }
        
        public string? Name { get; set; }
    }
}