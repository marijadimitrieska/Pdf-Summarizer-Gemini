namespace PdfSummarizerGemini.Models
{
    public class VectorChunk
    {
        public string FileName { get; set; }
        public string Text { get; set; }
        public float[] Embedding { get; set; }
    }
}
