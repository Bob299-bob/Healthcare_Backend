# Healthcare Management System

A full-stack Healthcare Management System designed to simplify hospital operations, patient management, appointment scheduling, and clinical workflows.

The application provides separate role-based dashboards for Administrators, Healthcare Providers, Clinical Staff, and Patients. It also integrates an AI-powered document assistant using Retrieval-Augmented Generation (RAG) to extract and retrieve information from PDF documents.

## Key Features

- **Role-Based Authentication:** Secure JWT authentication for Admin, Provider, Clinical Staff, and Patient.
- **Patient Management:** Register, manage, and maintain patient records.
- **Provider Management:** Manage healthcare providers and their specializations.
- **Appointment Management:** Schedule, track, and manage patient appointments.
- **Provider Availability:** Manage provider schedules and time-off periods.
- **Clinical Encounters:** Maintain patient encounter records.
- **Dashboard Analytics:** Role-based dashboards with healthcare statistics.
- **Notifications:** Manage appointment-related notifications.
- **Audit Tracking:** Maintain appointment activity history.
- **AI-Powered Document Assistant:** Upload PDF documents and ask questions using RAG-based retrieval.

## Technology Stack

### Backend
- ASP.NET Core 10 Web API
- C#
- Entity Framework Core
- PostgreSQL
- Clean Architecture
- CQRS
- Repository Pattern
- JWT Authentication
- Swagger / OpenAPI

### Frontend
- Angular 20
- TypeScript
- HTML5
- CSS3
- Angular Reactive Forms
- Angular HttpClient

### AI / RAG Service
- Python
- FastAPI
- LangChain Text Splitters
- FAISS
- Scikit-learn / TF-IDF
- Groq API

## User Roles

| Role | Responsibilities |
|---|---|
| Admin | Manage providers, clinical staff, users, and system operations |
| Provider | Manage availability, appointments, and clinical encounters |
| Clinical Staff | Register patients and manage appointments |
| Patient | Access profile, book appointments, and view appointment history |

## Architecture

The backend follows Clean Architecture to maintain separation of concerns.

```text
HealthcareManagement/
│
├── Healthcare.API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── Healthcare.Application/
│   ├── Features/
│   ├── Interfaces/
│   └── DependencyInjection.cs
│
├── Healthcare.Domain/
│   ├── Entities/
│   └── Enums/
│
├── Healthcare.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   └── DependencyInjection.cs
│
└── Healthcare.AI/
    ├── api.py
    ├── extractor.py
    ├── chunking.py
    ├── model.py
    └── rag.py
```

*The AI service is maintained as a separate Python project/repository.*

## AI-Powered PDF Assistant

The integrated DocBrain service provides document-based question answering.

Workflow:

1. Upload a PDF document.
2. Extract text from the PDF.
3. Split extracted text into smaller chunks.
4. Generate searchable representations of the chunks.
5. Store and retrieve relevant chunks using FAISS.
6. Send retrieved context and the user's question to the Groq LLM.
7. Generate a context-based response.

## Security

- JWT-based authentication.
- Role-based authorization.
- Password hashing.
- Protected API endpoints.
- Secure configuration using environment variables.

## Getting Started

### Backend Requirements

- .NET 10 SDK
- PostgreSQL
- Visual Studio or VS Code

### Run Backend

```bash
git clone <YOUR_BACKEND_REPOSITORY_URL>
cd HealthcareManagement

dotnet restore
dotnet build

dotnet run --project Healthcare.API
```

Open Swagger using the local URL printed by the application.

### AI Service Requirements

- Python 3.11+
- Groq API Key

```bash
git clone <YOUR_AI_REPOSITORY_URL>
cd Healthcare.AI

python -m venv venv
```

Activate the virtual environment:

**Windows:**
```bash
venv\Scripts\activate
```

Install dependencies:

```bash
pip install -r requirements.txt
```

Create a `.env` file:

```env
GROQ_API_KEY=your_groq_api_key
```

Run the service:

```bash
uvicorn api:app --reload
```

## Configuration

Configure the following settings using local user secrets or environment variables:

- PostgreSQL connection string
- JWT signing key
- JWT issuer and audience
- DocBrain service URL
- Groq API key

Never commit passwords, API keys, database credentials, or other secrets to GitHub.

## Deployment

The backend and AI service can be deployed independently.

- Backend: Render (Docker Web Service)
- Database: PostgreSQL (Neon)
- AI Service: Render (Python Web Service)
- Frontend: Angular deployment on a supported static hosting platform.

## Future Enhancements

- Email and appointment reminders.
- Advanced reporting and analytics.
- Patient medical document management.
- Improved AI document retrieval.
- Online consultation support.

## Author

**Boby Gupta**

AI/ML Engineer (Aspiring) | .NET Developer | Angular Developer

## License

This project is developed for learning and demonstration purposes.
