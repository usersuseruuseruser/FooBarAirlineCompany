using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Document;

namespace FooBarAirlineCompany.Application.Services.Abstractions
{
    public interface IDocumentsService
    {
        public Task<IEnumerable<DocumentDto>> GetDocumentsByPassengerIdAsync(int passengerId);
        
        public Task UpdateDocumentAsync(UpdateDocumentDto document);
        
        public Task DeleteDocumentAsync(int documentId);
    }
}