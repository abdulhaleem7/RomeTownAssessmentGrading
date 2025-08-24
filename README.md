# RomeTownAssessmentGrading

## Overview
RomeTownAssessmentGrading is a .NET 8 Web API for managing and grading Big Five Personality Assessments. It supports candidate submissions, automated scoring, email notifications, admin dashboard, CSV export, and more.

## How to Run

1. **Clone the repository**
2. **Configure SMTP and Organizer Email in `appsettings.json`** (see below)
3. **Build and run the solution**
   - Using Visual Studio: Press F5 or select 'Start Debugging'.
   - Using CLI:
     ```bash
     dotnet build
     dotnet run --project RomeTownAssessmentGrading.WebApi
     ```
4. **Access Swagger UI** at `https://localhost:{port}/swagger` for API documentation and testing.

## appsettings.json Example
```json
{
  "AppSettings": {
    "EmailSettings": {
      "SmtpHost": "smtp.example.com",
      "SmtpPort": "587",
      "SmtpUser": "your_smtp_user",
      "SmtpPass": "your_smtp_password",
      "From": "noreply@example.com"
    },
    "OrganizerEmail": "organizer@example.com"
  }
}
```

## How the Application Works
- **Seeding**: On startup, the database is seeded with questions and trait summaries if empty.
- **Submission**: Candidates submit responses to 20 questions. The system calculates trait scores, classifies results, and sends emails to both the candidate and the IT organizer.
- **Admin**: Admins can view submissions, questions, dashboard metrics, and export filtered submissions as CSV.

## API Endpoints & Input/Output

### AdminController
- **GET /api/Admin/GetCandidateSubmissions**
  - **Input**: `PaginationRequestDto` (query params: `pageNumber`, `pageSize`, `search`)
  - **Output**: `PaginationResponseDto<CandidateSubmissionDto>` (paginated, searchable list of submissions)

- **GET /api/Admin/GetQuestions**
  - **Input**: None
  - **Output**: `List<QuestionDto>` (all assessment questions)

- **GET /api/Admin/GetAdminDashboard**
  - **Input**: None
  - **Output**: `AdminDashboardDto` (summary metrics: total submissions, candidates, questions, last submission date)

- **GET /api/Admin/ExportCandidateSubmissionsCsv**
  - **Input**: `PaginationRequestDto` (query params: `pageNumber`, `pageSize`, `search`)
  - **Output**: CSV file of filtered candidate submissions

### ScoringAssessmentController
- **POST /api/ScoringAssessment/calculate-score**
  - **Input**: `AssessmentRequestDto` (candidate name, email, responses dictionary)
  - **Output**: `ApiResponse<string>` (success/failure message)
  - **Side Effects**: Sends result emails to candidate and IT organizer

## Data Models
- **Question**: Id, QuestionNumber, Text, TraitCategory
- **CandidateSubmissionDto**: CandidateId, FullName, Email, SubmittedAt, Responses, TraitScores
- **TraitScore**: TraitName, Score, Classification, Interpretation
- **Response**: QuestionNumber, QuestionText, LikertValue

## Email
- **SMTP**: Configured via `appsettings.json`.
- **Candidate**: Receives a formatted HTML summary of their results.
- **IT Organizer**: Receives a detailed report for each submission.

## Notes
- All endpoints return structured JSON responses except for CSV export.
- Use Swagger UI for interactive API exploration and testing.
- Ensure SMTP credentials are valid for email features.

---
For further details, see the XML comments in each controller or explore the Swagger UI.

Note: While running the project an you encounter an xml error
How to fix : Go to property in the WebApi Project and enable Documentation File
