using UglyToad.PdfPig;
using Mscc.GenerativeAI;
using System.Text;
using System.Runtime.CompilerServices;

namespace Resume.Services
{
    public class ResumeAnalyzerService
    {
        private readonly string _geminiApiKey;
        private readonly ILogger<ResumeAnalyzerService> _logger;

        public ResumeAnalyzerService(IConfiguration configuration, ILogger<ResumeAnalyzerService> logger)
        {
            _geminiApiKey = configuration["GeminiApiKey"] ?? throw new InvalidOperationException("Gemini API Key not configured");
            _logger = logger;
        }

        public string ExtractTextFromPdf(Stream pdfStream)
        {
            try
            {
                using var document = PdfDocument.Open(pdfStream);
                var text = new StringBuilder();

                foreach (var page in document.GetPages())
                {
                    text.AppendLine(page.Text);
                }

                return text.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting text from PDF");
                throw new Exception("Failed to extract text from PDF. Please ensure the file is a valid PDF.", ex);
            }
        }

        public async Task<string> AnalyzeResumeWithGemini(string resumeText, string jobDescription)
        {
            try
            {
                var googleAi = new GoogleAI(apiKey: _geminiApiKey);
                var model = googleAi.GenerativeModel(model: "gemini-2.5-flash");
                
                var prompt = $@"You are an expert resume analyzer. Please analyze the following resume against the job description and provide detailed feedback.

Resume:
{resumeText}

Job Description:
{jobDescription}

Please provide:
1. Match Score (0-100%)
2. Key Strengths that align with the job
3. Missing Skills or Keywords
4. Recommendations for improvement
5. Overall Assessment

Format your response in a clear, structured manner using markdown. Give response under 300 words only.";

                var response = await model.GenerateContent(prompt);
                return response.Text ?? "No response generated";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Gemini API");
                throw new Exception("Failed to analyze resume with Gemini API. Please check your API key.", ex);
            }
        }

        public async IAsyncEnumerable<string> AnalyzeResumeWithGeminiStream(string resumeText, string jobDescription, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var googleAi = new GoogleAI(apiKey: _geminiApiKey);
            var model = googleAi.GenerativeModel(model: "gemini-2.5-flash");
            
            var prompt = $@"You are an expert resume analyzer. Please analyze the following resume against the job description and provide detailed feedback.

Resume:
{resumeText}

Job Description:
{jobDescription}

Please provide:
1. **Match Score** (0-100%)
2. **Key Strengths** that align with the job
3. **Missing Skills or Keywords**
4. **Recommendations** for improvement
5. **Overall Assessment**

Format your response in a clear, structured manner using markdown. Give response under 300 words only.";

            await foreach (var chunk in model.GenerateContentStream(prompt))
            {
                if (cancellationToken.IsCancellationRequested)
                    yield break;
                    
                if (!string.IsNullOrEmpty(chunk.Text))
                {
                    yield return chunk.Text;
                }
            }
        }
    }
}
