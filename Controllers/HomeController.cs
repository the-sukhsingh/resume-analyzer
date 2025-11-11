using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Resume.Models;
using Resume.Services;
using System.Text;

namespace Resume.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ResumeAnalyzerService _analyzerService;

        public HomeController(ILogger<HomeController> logger, ResumeAnalyzerService analyzerService)
        {
            _logger = logger;
            _analyzerService = analyzerService;
        }

        public IActionResult Index()
        {
            return View(new ResumeAnalysisViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AnalyzeResume(IFormFile resumeFile, string jobDescription)
        {
            var model = new ResumeAnalysisViewModel
            {
                JobDescription = jobDescription
            };

            try
            {
                // Validate inputs
                if (resumeFile == null || resumeFile.Length == 0)
                {
                    model.ErrorMessage = "Please upload a PDF file.";
                    return View("Index", model);
                }

                if (string.IsNullOrWhiteSpace(jobDescription))
                {
                    model.ErrorMessage = "Please provide a job description.";
                    return View("Index", model);
                }

                // Check file extension
                if (!resumeFile.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    model.ErrorMessage = "Please upload a PDF file only.";
                    return View("Index", model);
                }

                // Extract text from PDF
                using (var stream = resumeFile.OpenReadStream())
                {
                    model.ExtractedText = _analyzerService.ExtractTextFromPdf(stream);
                }

                // Check if text was extracted
                if (string.IsNullOrWhiteSpace(model.ExtractedText))
                {
                    model.ErrorMessage = "Could not extract text from the PDF. Please ensure the PDF contains selectable text.";
                    return View("Index", model);
                }

                // Store in session for streaming endpoint
                HttpContext.Session.SetString("ResumeText", model.ExtractedText);
                HttpContext.Session.SetString("JobDescription", jobDescription);
                
                // Return success - streaming will happen via JavaScript
                return Json(new { success = true, extractedText = model.ExtractedText });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing resume");
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public async Task AnalyzeResumeStream(CancellationToken cancellationToken)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.Add("Cache-Control", "no-cache");
            Response.Headers.Add("Connection", "keep-alive");

            try
            {
                var resumeText = HttpContext.Session.GetString("ResumeText");
                var jobDescription = HttpContext.Session.GetString("JobDescription");

                if (string.IsNullOrEmpty(resumeText) || string.IsNullOrEmpty(jobDescription))
                {
                    await Response.WriteAsync("data: {\"error\": \"Session expired. Please upload again.\"}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                    return;
                }

                await foreach (var chunk in _analyzerService.AnalyzeResumeWithGeminiStream(resumeText, jobDescription, cancellationToken))
                {
                    var jsonChunk = System.Text.Json.JsonSerializer.Serialize(new { text = chunk });
                    await Response.WriteAsync($"data: {jsonChunk}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }

                await Response.WriteAsync("data: {\"done\": true}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error streaming analysis");
                var errorJson = System.Text.Json.JsonSerializer.Serialize(new { error = ex.Message });
                await Response.WriteAsync($"data: {errorJson}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
