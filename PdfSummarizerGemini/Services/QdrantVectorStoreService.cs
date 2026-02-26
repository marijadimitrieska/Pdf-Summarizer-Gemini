using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.Qdrant;
using PdfSummarizerGemini.Models;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PdfSummarizerGemini.Services
{
    public class QdrantVectorStoreService : IVectorStoreService
    {
        private readonly IVectorStoreRecordCollection<Guid, PdfChunkVector> _collection;
        private readonly string _collectionName = "pdf_chunks";

        public QdrantVectorStoreService(string host = "localhost", int grpcPort = 6334)
        {
            var qdrantClient = new QdrantClient(host, grpcPort);
            var vectorStore = new QdrantVectorStore(qdrantClient);

            _collection = vectorStore.GetCollection<Guid, PdfChunkVector>(_collectionName);

            _collection.CreateCollectionIfNotExistsAsync().Wait();
        }

        public async Task AddAsync(VectorChunk chunk)
        {
            var vector = new PdfChunkVector
            {
                Id = Guid.NewGuid(),
                FileName = chunk.FileName,
                Text = chunk.Text,
                Vector = new ReadOnlyMemory<float>(chunk.Embedding),
        
            };

            await _collection.UpsertAsync(vector);
        }

        public async Task<List<VectorChunk>> GetAllChunksAsync()
        {
            var allVectors = new List<VectorChunk>();

            var dummyVector = new ReadOnlyMemory<float>(new float[768]);

             var searchResults = _collection.SearchEmbeddingAsync(
                 dummyVector,
                 top: 10000,
                 options: new VectorSearchOptions<PdfChunkVector>
                 {
                     VectorProperty = x => x.Vector,
                     IncludeVectors = true
                 });

            await foreach(var result in searchResults)
            {
                allVectors.Add(new VectorChunk
                {
                    FileName = result.Record.FileName,
                    Text = result.Record.Text,
                    Embedding = result.Record.Vector.ToArray()
                });
            }
            return allVectors;
        }

        public async Task<List<VectorChunk>> SearchAsync(float[] queryEmbedding, int topK = 3)
        {
            var queryVector = new ReadOnlyMemory<float>(queryEmbedding);

            var searchResults = _collection.SearchEmbeddingAsync(
                queryVector, 
                topK, 
                options : new VectorSearchOptions<PdfChunkVector>
                {
                    VectorProperty = x => x.Vector,
                    IncludeVectors = true
                });

            var chunks = new List<VectorChunk>();

           await foreach(var result in searchResults)
            {
                chunks.Add(new VectorChunk
                {
                    FileName = result.Record.FileName,
                    Text = result.Record.Text,
                    Embedding = result.Record.Vector.ToArray()
                });
            }
            return chunks;
        }
    }
}
