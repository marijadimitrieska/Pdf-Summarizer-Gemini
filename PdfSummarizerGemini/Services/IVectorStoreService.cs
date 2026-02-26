using PdfSummarizerGemini.Models;

namespace PdfSummarizerGemini.Services
{
    public interface IVectorStoreService
    {
        Task AddAsync(VectorChunk chunk);
        Task<List<VectorChunk>> GetAllChunksAsync();
        Task<List<VectorChunk>> SearchAsync(float[] queryEmbedding, int topK = 3);
    }
}
