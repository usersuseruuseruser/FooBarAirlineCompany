using System.ComponentModel.DataAnnotations;
using System.Data;
using Dapper;
using FooBarAirlineCompany.Application.Repositories.Interfaces;
using FooBarAirlineCompany.Domain;

namespace FooBarAirlineCompany.DataAccess.Repositories
{
    public class DocumentsRepositoryPostgresImpl(IDbConnection connection): IDocumentsRepository
    {
        public async Task<List<Document>> GetDocumentsByPassengerIdAsync(int passengerId)
        {
            const string sql = @"
            SELECT
                d.id,
                d.series,

                dt.id   AS dt_id,
                dt.id   AS id,
                dt.name AS name
            FROM documents d
            JOIN document_types_lookup dt ON d.type_id = dt.id
            WHERE d.passenger_id = @PassengerId;"
                ;

            var documents = await connection.QueryAsync<Document, DocumentTypeLookup, Document>(
                sql,
                (doc, docType) =>
                {
                    doc.Type = docType;  
                    return doc;
                },
                new { PassengerId = passengerId },
                splitOn: "dt_id"         
            );
            
            return documents.ToList();
        }

        public async Task UpdateDocumentAsync(Document document)
        {
            const string sql = @"
            UPDATE documents
            SET
                type_id = @TypeId,
                series  = @Series
            WHERE id = @Id;
            ";

            var affected = await connection.ExecuteAsync(sql, new
            {
                Id = document.Id,
                TypeId = document.Type.Id,   
                Series = document.Series
            });

            if (affected == 0)
                throw new KeyNotFoundException($"Документ с id {document.Id} не найден.");
        }

        public async Task DeleteDocumentAsync(int documentId)
        {
            connection.Open();
            using var tx = connection.BeginTransaction();

            // 1) Найдём документ и к какому пассажиру он относится
            var docId = await connection.QuerySingleOrDefaultAsync<int>(
                "SELECT passenger_id AS PassengerId FROM documents WHERE id = @Id;",
                new { Id = documentId }, tx);

            if (docId == default)
            {
                tx.Rollback();
                throw new KeyNotFoundException($"Документ с id {documentId} не найден.");
            }

            // 2) Сколько документов у пассажира сейчас
            var docsCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM documents WHERE passenger_id = @PassengerId;",
                new { PassengerId = docId }, tx);

            // Мне кажется у пассажира должен быть хотя бы один документ в системе
            // Чтобы его можно было опознать... поэтому не даем удалить последний
            if (docsCount <= 1)
            {
                tx.Rollback();
                throw new ValidationException(
                    $"Нельзя удалить последний документ пассажира (Id={docId}).");
            }

            // 3) Удаляем документ
            var affected = await connection.ExecuteAsync(
                "DELETE FROM documents WHERE id = @Id;",
                new { Id = documentId }, tx);

            if (affected == 0)
            {
                tx.Rollback();
                throw new KeyNotFoundException($"Документ с id {documentId} не найден.");
            }

            tx.Commit();
        }
    }
}