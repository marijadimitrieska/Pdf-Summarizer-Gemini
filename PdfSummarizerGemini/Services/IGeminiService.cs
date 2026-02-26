namespace PdfSummarizerGemini.Services
{
    public interface IGeminiService
    {
        Task<float[]> GetEmbeddingAsync(string text);
        Task<string> GenerateAsync(string prompt);
    }
}
