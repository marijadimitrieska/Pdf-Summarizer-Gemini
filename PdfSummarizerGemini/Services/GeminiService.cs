using GenerativeAI;


namespace PdfSummarizerGemini.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly GenerativeModel _llm;
        private readonly EmbeddingModel _embedding;

        public GeminiService(IConfiguration configuration)
        {
            var apiKey = configuration["Gemini:ApiKey"];

            _llm = new GenerativeModel(
                model: configuration["Gemini:LanguageModel"],
                apiKey: apiKey
                );

            _embedding = new EmbeddingModel(
                model: configuration["Gemini:EmbeddingModel"],
                apiKey: apiKey
                );
        }
        public async Task<string> GenerateAsync(string prompt)
        {
            var response = await _llm.GenerateContentAsync(prompt);
            return response.Text;
        }

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var result = await _embedding.EmbedContentAsync(text);
            return result.Embedding.Values.ToArray();
        }
    }
}
