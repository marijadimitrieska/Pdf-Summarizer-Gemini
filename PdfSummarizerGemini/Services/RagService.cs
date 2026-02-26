using PdfSummarizerGemini.Models;
using System.Text;
using System.Text.RegularExpressions;

namespace PdfSummarizerGemini.Services
{
    public class RagService
    {
        private readonly IGeminiService _geminiService;
        private readonly IVectorStoreService _vectorStoreService;
        private readonly IPdfService _pdfService;

        public RagService(IGeminiService geminiService, IVectorStoreService vectorStoreService, IPdfService pdfService)
        {
            _geminiService = geminiService;
            _vectorStoreService = vectorStoreService;
            _pdfService = pdfService;
        }
        public async Task IndexPdfAsync(PdfDocument pdf)
        {
            var existingChunks = await _vectorStoreService.GetAllChunksAsync();
            bool alreadyIndexed = existingChunks.Any(c => c.FileName == pdf.FileName);
            if (alreadyIndexed)
            {
                Console.WriteLine($"PDF '{pdf.FileName}' is already indexed, skipping.");
                return;
            }
            var text = await _pdfService.ExtractTextFromPdfsAsync(pdf.FilePath);
            var chunks = Chunk(text);

            foreach(var chunk in chunks)
            {
                var embedding = await _geminiService.GetEmbeddingAsync(chunk);

                await _vectorStoreService.AddAsync(new VectorChunk
                {
                    FileName = pdf.FileName,
                    Text = chunk,
                    Embedding = embedding
                });
            }
        }

        public async Task<string> AnswerQuestionAsync(string fileName, string question)
        {
            var queryEmbedding = await _geminiService.GetEmbeddingAsync(question);

            var allChunks = await _vectorStoreService.SearchAsync(queryEmbedding, topK: 5);

            var contextChunks =allChunks
                .Where(c => c.FileName == fileName)
                .Select(c => c.Text)
                .ToList();

            if (!contextChunks.Any())
                {
                return "❌ Не можев да најдам релевантна информација во документот.";
            }

            var context = string.Join("\n\n", contextChunks);

            var prompt = $@"Ти си експертски асистент за анализа на документи на македонски јазик. Асистент ко одговара САМО врз основа на контекстот подолу.
                КОНТЕКСТ ОД ДОКУМЕНТОТ:
                {context}

                ПРАШАЊЕ:
                {question}

                ИНСТРУКЦИИ:
                1. Одговори САМО врз основа на информациите од контекстот погоре
                2. Биди јасен, краток и директен,
                3. Ако информацијата не постои во контекстот, кажи ""Оваа информација не е достапна во документот""
                4. Одговорот мора да биде на македонски јазик
                Одговор:";

            return await _geminiService.GenerateAsync(prompt);
        }

        public async Task<string> SummarizeAsync(string fileName)
        {
            var allChunks = (await _vectorStoreService.GetAllChunksAsync())
                .Where(c => c.FileName == fileName)
                .Select(c => c.Text)
                .ToList();

            if (!allChunks.Any())
            {
                return "❌ Документот не е индексиран. Ве молам прво индексирајте го документот.";
            }

            var fullText = string.Join("\n", allChunks);

            string contextForSummary;

            if(fullText.Length > 15000)
            {
                var beginning = string.Join("\n", allChunks.Take(3));
                var middle = string.Join("\n", allChunks.Skip(allChunks.Count / 2).Take(3));
                var end = string.Join("\n", allChunks.TakeLast(3));

                contextForSummary = $"[ПОЧЕТОК]\n{beginning}\n\n[СРЕДИНА]\n{middle}\n\n[КРАЈ]\n{end}";
            }
            else
            {
                contextForSummary = fullText;
            }
            var prompt = $@"Ти си експертски асистент за резимирање документи на македонски јазик.

                СОДРЖИНА НА ДОКУМЕНТОТ:
                {contextForSummary}

                ТВОЈА ЗАДАЧА:
                Направи детално резиме на документот следејќи ги овие принципи:

                **Структурирање:**
                Почни со краток вовед (1-2 реченици што е главната тема)
                Подели го резимето во логички теми/секции
                За секоја тема наведи ги клучните точки

                **Форматирање:**
                Биди конкретен - вклучи важни бројки, имиња, датуми ако постојат
                Избегнувај општи фрази - биди специфичен
                РЕЗИМЕ:";

            return await _geminiService.GenerateAsync(prompt);
        }
        private static List<string> Chunk(string text, int maxChunkSize = 300, int overlap = 50)
        {
            var chunks = new List<string>();

            text = Regex.Replace(text, @"\s+", " ").Trim();

            var paragraphs = text.Split(new[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            var currentChunk = new StringBuilder();

            foreach ( var paragraph in paragraphs)
            {
                var sentences = SplitIntoSentences(paragraph);

                foreach(var sentence in sentences)
                {
                    if(currentChunk.Length + sentence.Length > maxChunkSize && currentChunk.Length > 0)
                    {
                        chunks.Add(currentChunk.ToString().Trim());

                        var words = currentChunk.ToString().Split(' ');

                        var overlapWords = words.Length > 50 ? string.Join(" ", words.TakeLast(50)) : currentChunk.ToString();

                        currentChunk = new StringBuilder(overlapWords + " ");


                    }

                    currentChunk.Append(sentence + " ");
                }
            }
            if(currentChunk.Length > 0)
            {
                chunks.Add(currentChunk.ToString().Trim());
            }
            return chunks;
        }

        private static List<string> SplitIntoSentences(string text)
        {
            var sentences = Regex.Split(text, @"(?<=[\.!\?])\s+")
                .Where(s=>!string.IsNullOrWhiteSpace(s))
                .ToList();

            return sentences;
        }
    }
}
