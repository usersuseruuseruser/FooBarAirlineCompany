namespace FooBarAirlineCompany.Domain
{
    /// <summary>
    /// Этой сущности нет в бд, она формируется на основе других сущностей
    /// </summary>
    public class Report
    {
        public List<ReportEntry> Entries { get; set; } = new();
    }
}