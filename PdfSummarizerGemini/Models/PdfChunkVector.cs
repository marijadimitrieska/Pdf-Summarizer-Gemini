using Microsoft.Extensions.VectorData;
using Qdrant.Client.Grpc;
namespace PdfSummarizerGemini.Models
{
    public class PdfChunkVector
    {
        [VectorStoreRecordKey]
        public Guid Id { get; set; }
        [VectorStoreRecordData]
        public string FileName { get; set; } = string.Empty;
        [VectorStoreRecordData]
        public string Text { get; set; } = string.Empty;
        [VectorStoreRecordVector(768, DistanceFunction=DistanceFunction.CosineSimilarity)]
        public ReadOnlyMemory<float> Vector { get; set; }
    }
}
