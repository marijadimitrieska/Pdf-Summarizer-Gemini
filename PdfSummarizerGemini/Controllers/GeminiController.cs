using Microsoft.AspNetCore.Mvc;
using PdfSummarizerGemini.Models;
using PdfSummarizerGemini.Services;

namespace PdfSummarizerGemini.Controllers
{
    public class GeminiController : Controller
    {
        private readonly RagService _ragService;
        private readonly IGeminiService _geminiService;
        private readonly IPdfService _pdfService;

        public GeminiController(RagService ragService, IGeminiService geminiService, IPdfService pdfService)
        {
            _ragService = ragService;
            _geminiService = geminiService;
            _pdfService = pdfService;
        }
        public async Task<IActionResult> Index()
        {
            var pdfs = await _pdfService.GetAllPdfsAsync();

            foreach (var pdf in pdfs)
            {
                await _ragService.IndexPdfAsync(pdf);
            }
            return View(pdfs);
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var pdfDirectory = _pdfService.GetPdfDirecotry();
            var filePath = Path.Combine(pdfDirectory, file.FileName);

            using(var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var pdfDocument = new PdfDocument
            {
                FileName = file.FileName,
                FilePath = filePath,
                UploadDate = DateTime.Now
            };

            await _ragService.IndexPdfAsync(pdfDocument);

            return RedirectToAction("Index");

        }
        [HttpPost]
        public async Task<IActionResult> Summarize(string fileName)
        {
            var summary = await _ragService.SummarizeAsync(fileName);

            return Json(new {success = true, summary});
        }

        [HttpPost]
        public async Task<IActionResult> AnswerQuestion([FromBody] QuestionRequest request)
        {
            var answer = await _ragService.AnswerQuestionAsync(
                request.FileName,
                request.Question
            );

            return Json(new { success = true, answer });
        }
    }
}
