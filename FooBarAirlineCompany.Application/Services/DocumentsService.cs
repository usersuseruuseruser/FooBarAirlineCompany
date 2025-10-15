using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto;
using FooBarAirlineCompany.Application.Dto.Document;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Application.Services.Abstractions;

namespace FooBarAirlineCompany.Application.Services
{
    public class DocumentsService(
        IDocumentsRepository documentsRepository
        ): IDocumentsService
    {
        public async Task<IEnumerable<DocumentDto>> GetDocumentsByPassengerIdAsync(int passengerId)
        {
            var documents = await documentsRepository.GetDocumentsByPassengerIdAsync(passengerId);
            
            // По-хорошему здесь использовать mapster/mapperly/automapper, но для простоты примера сделаем маппинг вручную
            return documents.Select(MapToDto);
        }

        public Task UpdateDocumentAsync(UpdateDocumentDto document)
        {
            // По-хорошему здесь использовать fluent validation, но для простоты примера сделаем простейшую валидацию
            if (document.Series == "12-12-2012")
            {
                throw new ValidationException("Серия документа не может быть 12-12-2012");
            }
            
            var domainDocument = MapToDomainUpdate(document);
            
            return documentsRepository.UpdateDocumentAsync(domainDocument);
        }

        public async Task DeleteDocumentAsync(int documentId)
        { 
            await documentsRepository.DeleteDocumentAsync(documentId);
        }
        
        private static DocumentDto MapToDto(Domain.Document document) => new DocumentDto
        {
            Id = document.Id,
            Series = document.Series,
            Type = new DocumentTypeDto
            {
                Id = document.Type.Id,
                Type = document.Type.Name
            }
        };
        
        private static Domain.Document MapToDomainUpdate(UpdateDocumentDto document) => new Domain.Document
        {
            Id = document.Id,
            Series = document.Series,
            Type = new Domain.DocumentTypeLookup
            {
                Id = document.Type.Id,
            }
        };
    }
}