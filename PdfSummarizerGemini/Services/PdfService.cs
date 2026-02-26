using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using PdfSummarizerGemini.Models;
using System.Text;
using ITextPdfDocument = iText.Kernel.Pdf.PdfDocument;
using PdfDocument = PdfSummarizerGemini.Models.PdfDocument;

namespace PdfSummarizerGemini.Services
{
    public class PdfService : IPdfService
    {
        private readonly string _pdfDirectory;

        public PdfService(IConfiguration configuration)
        {
            _pdfDirectory = configuration["PdfDirectory"] ?? Path.Combine(Directory.GetCurrentDirectory(), "pdfDocuments");

            if (!Directory.Exists(_pdfDirectory))
            {
                Directory.CreateDirectory(_pdfDirectory);
               
            }

        }
        public async Task<string> ExtractTextFromPdfsAsync(string text)
        {
            try
            {
                using (PdfReader reader = new PdfReader(text))
                using (ITextPdfDocument pdfDoc = new ITextPdfDocument(reader))
                {
                    var Text = new StringBuilder();

                    for (var page = 1; page <= pdfDoc.GetNumberOfPages(); page++)
                    {
                        var pageText = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(page));
                        Text.Append(pageText);

                    }
                    return Text.ToString();
                }
            }
            catch (Exception ex)
            {
                return $"Грешка: {ex.Message}";
            }
        }

        public async Task<List<PdfDocument>> GetAllPdfsAsync()
        {
            var pdfFiles = Directory.GetFiles(_pdfDirectory, "*.pdf");

            var documents = pdfFiles.Select(file => new PdfDocument
            {
                FileName = Path.GetFileName(file),
                FilePath = file,
                UploadDate = File.GetCreationTime(file)
            }).OrderByDescending(d => d.UploadDate).ToList();

            return documents;
        }

        public async Task<PdfDocument> GetPdfByFileName(string fileName)
        {
            var filePath = Path.Combine(_pdfDirectory, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"PDF file '{fileName}' not found in {_pdfDirectory}");
            }

            return new PdfDocument
            {
                FileName = fileName,
                FilePath = filePath,
                UploadDate = File.GetCreationTime(filePath)
            };
        }

        public string GetPdfDirecotry()
        {
            return _pdfDirectory;
        }
    }
}
