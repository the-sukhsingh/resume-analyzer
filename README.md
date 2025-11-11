# Resume Analyzer

A modern ASP.NET Core MVC application that analyzes resumes against job descriptions using Google's Gemini AI with **real-time streaming responses** and beautiful markdown rendering.

## ? Features

- ?? **PDF Resume Upload**: Upload resume in PDF format with drag & drop support
- ?? **Text Extraction**: Automatically extracts text from PDF files using PdfPig
- ?? **AI-Powered Analysis**: Uses Google Gemini AI to analyze resume match
- ? **Real-Time Streaming**: Watch the AI analysis appear in real-time as it's generated
- ?? **Detailed Feedback**: Get match scores, strengths, gaps, and recommendations
- ?? **Modern UI**: Beautiful, responsive interface with smooth animations
- ?? **Markdown Support**: Analysis results rendered in rich markdown format
- ?? **Loading States**: Visual feedback with spinner and typing indicator

## ?? Key Features Highlight

### Real-Time Streaming
The AI analysis streams in real-time, providing instant feedback as the model generates insights. No more waiting for the entire response!

### Modern UI Design
- **Gradient backgrounds** with smooth animations
- **Card-based layout** for better organization
- **Interactive elements** with hover effects
- **Responsive design** works on all devices
- **Loading indicators** show progress during analysis

### Markdown Rendering
All analysis results are displayed in beautifully formatted markdown with:
- Headers and subheaders
- Bold and italic text
- Bullet points and numbered lists
- Code blocks (if applicable)

## ?? Prerequisites

- .NET 8 SDK
- Google Gemini API Key ([Get one here](https://ai.google.dev/))

## ?? Setup Instructions

### 1. Get Your Gemini API Key

1. Visit [Google AI Studio](https://ai.google.dev/)
2. Sign in with your Google account
3. Click "Get API Key"
4. Create a new API key or use an existing one

### 2. Configure the API Key

Open `appsettings.json` and replace `YOUR_GEMINI_API_KEY_HERE` with your actual API key:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "GeminiApiKey": "your-actual-api-key-here"
}
```

?? **Security Note**: Never commit your API key to version control. Consider using User Secrets for development:

```bash
dotnet user-secrets init
dotnet user-secrets set "GeminiApiKey" "your-actual-api-key-here"
```

### 3. Run the Application

```bash
dotnet run
```

The application will start at `http://localhost:5260` (or similar).

## ?? How to Use

1. **Upload Resume**: 
   - Click on the upload area or drag & drop your PDF resume
   - Only PDF files are accepted
   
2. **Enter Job Description**: 
   - Paste the complete job description in the text area
   - Include requirements, responsibilities, and qualifications
   
3. **Click "Analyze Resume"**: 
   - Button shows loading spinner
   - Typing indicator appears
   - Watch the analysis stream in real-time!
   
4. **Review Results**: 
   - **Match Score** (0-100%)
   - **Key Strengths** aligned with the job
   - **Missing Skills** or keywords
   - **Recommendations** for improvement
   - **Overall Assessment**

## ??? Technologies Used

- **ASP.NET Core 8.0**: Web framework
- **UglyToad.PdfPig**: PDF text extraction
- **Mscc.GenerativeAI**: Google Gemini API client with streaming support
- **Markdig**: Markdown parsing
- **Marked.js**: Client-side markdown rendering
- **Font Awesome**: Icons
- **Bootstrap 5**: Base styling
- **Custom CSS**: Modern gradient design with animations

## ?? Project Structure

```
Resume/
??? Controllers/
?   ??? HomeController.cs          # Upload & streaming endpoints
??? Models/
?   ??? ErrorViewModel.cs          # Error model
?   ??? ResumeAnalysisViewModel.cs # View model for resume analysis
??? Services/
?   ??? ResumeAnalyzerService.cs   # PDF extraction & AI analysis with streaming
??? Views/
?   ??? Home/
?       ??? Index.cshtml            # Modern UI with streaming support
??? Program.cs                      # Application entry point with session support
??? appsettings.json               # Configuration including API key
```

## ?? UI Features

### Visual Design
- **Purple gradient background** for modern look
- **Glassmorphism effects** on cards
- **Smooth animations** on load and interactions
- **Hover effects** for better UX
- **Responsive grid layout**

### Interactive Elements
- **Drag & drop file upload** with visual feedback
- **Real-time typing indicator** during AI generation
- **Animated button states** with spinner
- **Auto-scrolling** results as they stream
- **Smooth transitions** between states

## ?? Technical Implementation

### Streaming Architecture
```
Client ? Upload PDF ? Server Extracts Text ? 
Server Stores in Session ? Client Opens EventSource ? 
Server Streams Gemini Response ? Client Renders Markdown
```

### Key Features
- **Server-Sent Events (SSE)** for real-time streaming
- **Session storage** for extracted text
- **Async/await** patterns throughout
- **IAsyncEnumerable** for efficient streaming
- **Error handling** at every layer

## ?? Troubleshooting

### PDF Text Extraction Issues
- Ensure the PDF contains selectable text (not scanned images)
- Some PDFs may be encrypted or password-protected
- Try re-saving the PDF if extraction fails

### API Key Issues
- Verify your API key is correctly configured in `appsettings.json`
- Check that you have API quota remaining at https://ai.google.dev/
- Ensure your API key has access to the Gemini API
- Verify the model name "gemini-1.5-flash" is available for your key

### Streaming Issues
- Ensure your browser supports Server-Sent Events (all modern browsers do)
- Check browser console for JavaScript errors
- Verify session support is enabled in Program.cs
- Try refreshing the page if connection is lost

### Build Issues
```bash
dotnet restore
dotnet clean
dotnet build
```

## ?? Future Enhancements

- [ ] Support for multiple file formats (DOCX, TXT)
- [ ] Resume scoring history and comparison
- [ ] Multiple resume comparison side-by-side
- [ ] Export analysis results as PDF
- [ ] Resume optimization suggestions
- [ ] ATS (Applicant Tracking System) compatibility check
- [ ] Keyword density analysis
- [ ] Industry-specific analysis
- [ ] Save and track multiple job applications

## ?? License

This project is created for educational purposes.

## ?? Support

For issues or questions, please check the application logs in the Output window or create an issue in the repository.

## ?? Credits

Built with ?? using:
- Google Gemini AI
- ASP.NET Core
- Modern web technologies
