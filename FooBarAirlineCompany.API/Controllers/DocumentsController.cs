using System.ComponentModel.DataAnnotations;
using FooBarAirlineCompany.Application.Dto.Document;
using FooBarAirlineCompany.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FooBarAirlineCompany.API.Controllers
{
    [ApiController]
    public class DocumentsController(IDocumentsService documentsService): ControllerBase
    {
        [SwaggerOperation(Summary = "Получение всех документов пассажира по его идентификатору")]
        [HttpGet("api/passengers/{passengerId}/documents")]
        public async Task<IActionResult> GetDocumentsByPassengerId(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int passengerId
            )
        {
            var documents = await documentsService.GetDocumentsByPassengerIdAsync(passengerId);
            return Ok(documents);
        }
        
        [SwaggerOperation(Summary = "Обновление информации о документе пассажира")]
        [HttpPut("api/documents")]
        public async Task<IActionResult> UpdateDocument(
            [FromBody] UpdateDocumentDto document
            )
        {
            await documentsService.UpdateDocumentAsync(document);
            return NoContent();
        }
        
        [SwaggerOperation(Summary = "Удаление документа пассажира по его идентификатору")]
        [HttpDelete("api/documents/{documentId}")]
        public async Task<IActionResult> DeleteDocument(
            [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Id должен быть > 0")] int documentId
            )
        {
            await documentsService.DeleteDocumentAsync(documentId);
            return NoContent();
        }
    }
}