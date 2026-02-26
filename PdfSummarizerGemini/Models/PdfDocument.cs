namespace PdfSummarizerGemini.Models
{
    public class PdfDocument
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadDate { get; set; }
        public string Summary { get; set; }
    }
}
