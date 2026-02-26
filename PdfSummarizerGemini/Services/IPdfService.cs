using PdfSummarizerGemini.Models;

namespace PdfSummarizerGemini.Services
{
    public interface IPdfService
    {
        Task<List<PdfDocument>> GetAllPdfsAsync();
        Task<string> ExtractTextFromPdfsAsync(string text);
        Task<PdfDocument> GetPdfByFileName(string fileName);
        string GetPdfDirecotry();
    }
}
