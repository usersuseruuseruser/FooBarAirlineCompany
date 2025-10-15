
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.Application.Repositories.Interfaces
{
    public interface IDocumentsRepository
    {
        public Task<List<Document>> GetDocumentsByPassengerIdAsync(int passengerId);
        
        public Task UpdateDocumentAsync(Document document);
        
        public Task DeleteDocumentAsync(int documentId);
    }
}