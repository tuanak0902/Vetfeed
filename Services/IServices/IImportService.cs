using Vetfeed.Models;
using Vetfeed.DTOs;

namespace Vetfeed.Services.IServices;

public interface IImportService
{
    Task<ImportReceiptDto> CreateImportAsync(ImportReceiptCreateDto dto);
    Task<PaginatedList<ImportReceiptDto>> GetImportsAsync(ImportFilterDto filter);
    Task<ImportReceiptDto?> GetImportByIdAsync(Guid id);
    Task<ImportReceiptDto> UpdateImportAsync(Guid id, ImportReceiptUpdateDto dto);
    Task<ImportReceiptDto> ApproveImportAsync(Guid id);
}
