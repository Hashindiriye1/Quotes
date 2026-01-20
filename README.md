# Quotes App - Mood-based Quote Generator

En fullstack-applikation som genererar quotes baserat på användarens känsla/mood. Byggd med .NET API (backend) och React (frontend).

## 📋 Projektbeskrivning

Detta är en skoluppgift som demonstrerar:
- Konstruktion av programkomponenter i .NET
- Utveckling av testbar och strukturerad kod
- Databaskommunikation i SQL Server med EF Core
- Fullstack-applikation enligt modern branschpraxis
- Versionshantering och CI med GitHub Actions

Applikationen låter användare:
- Välja en mood (känsla) och få ett slumpmässigt quote som passar
- Bläddra bland alla quotes
- Skapa, uppdatera och radera quotes
- Filtrera quotes baserat på mood

## 🏗️ Arkitekturöversikt

Projektet följer **Clean-ish Architecture** med tydlig separation av ansvar:

```
QuotesApp/
├── QuotesApp.Domain/          # Domänmodeller (Quote, Mood, Category)
├── QuotesApp.Application/      # Business logic, Services, DTOs, Interfaces
├── QuotesApp.Infrastructure/   # Data access, Repositories, EF Core
├── QuotesApp.API/              # REST API Controllers
├── QuotesApp.Tests/            # Enhetstester
└── quotesapp-frontend/         # React frontend
```

### Teknisk Stack

**Backend:**
- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQL Server (LocalDB)
- xUnit för tester
- Moq för mocking

**Frontend:**
- React 19
- TypeScript
- Vite
- React Router DOM
- Axios
- React Hook Form + Zod (validering)

**CI/CD:**
- GitHub Actions

## 🗄️ Databasstruktur

### Entiteter och Relationer

- **Quote** (One-to-Many med Mood, Many-to-Many med Category)
  - Id, Text, Author, CreatedAt, MoodId
- **Mood** (One-to-Many med Quote)
  - Id, Name, Description
- **Category** (Many-to-Many med Quote via QuoteCategory)
  - Id, Name
- **QuoteCategory** (Join table)

## 🚀 Instruktioner för att starta

### Förutsättningar

- .NET 8.0 SDK
- SQL Server (LocalDB ingår i Visual Studio)
- Node.js 18+ och npm
- Git

### 1. Klona och öppna projektet

```bash
git clone <repository-url>
cd Quotes
```

### 2. Starta Backend (API)

```bash
# Uppdatera databasen (första gången)
dotnet ef database update --project QuotesApp.Infrastructure --startup-project QuotesApp.API

# Starta API:t
dotnet run --project QuotesApp.API
```

API:t körs på:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

### 3. Starta Frontend (React)

Öppna en ny terminal:

```bash
cd quotesapp-frontend
npm install
npm run dev
```

Frontend körs på `http://localhost:5173`

### 4. Öppna i webbläsare

Gå till `http://localhost:5173` för att använda applikationen.

## 📡 API Endpoints

### Quotes

| Metod | Endpoint | Beskrivning |
|-------|----------|-------------|
| GET | `/api/quotes` | Hämta alla quotes |
| GET | `/api/quotes/{id}` | Hämta en specifik quote |
| GET | `/api/quotes/mood/{moodId}` | Hämta quotes för en specifik mood |
| POST | `/api/quotes` | Skapa nytt quote |
| PUT | `/api/quotes/{id}` | Uppdatera befintligt quote |
| DELETE | `/api/quotes/{id}` | Radera quote |

### Moods

| Metod | Endpoint | Beskrivning |
|-------|----------|-------------|
| GET | `/api/moods` | Hämta alla moods |
| GET | `/api/moods/{id}` | Hämta en specifik mood |

### Categories

| Metod | Endpoint | Beskrivning |
|-------|----------|-------------|
| GET | `/api/categories` | Hämta alla kategorier |
| GET | `/api/categories/{id}` | Hämta en specifik kategori |

### Request/Response Exempel

**Skapa Quote:**
```json
POST /api/quotes
{
  "text": "The only way to do great work is to love what you do.",
  "author": "Steve Jobs",
  "moodId": 1,
  "categoryIds": [1, 2]
}
```

**Response:**
```json
{
  "id": 1,
  "text": "The only way to do great work is to love what you do.",
  "author": "Steve Jobs",
  "createdAt": "2024-01-20T10:00:00Z",
  "moodId": 1,
  "moodName": "Motiverad",
  "categories": ["Motivation", "Framgång"]
}
```

## 🧪 Tester

Projektet innehåller **10+ enhetstester** som täcker:
- Service-logik (QuoteService)
- Edge cases (saknade entiteter, ogiltiga ID:n)
- Validering (mood/category existence)

Kör testerna:
```bash
dotnet test
```

Tester körs automatiskt i GitHub Actions vid push/pull requests.

## 🔄 CI/CD

GitHub Actions workflow (`.github/workflows/ci.yml`) kör automatiskt:
- **Restore** - Återställer NuGet-paket
- **Build** - Bygger solution
- **Test** - Kör alla enhetstester

Workflow triggas vid:
- Push till `main`, `master`, eller `develop`
- Pull requests till dessa branches

## 📁 Projektstruktur

```
QuotesApp.Domain/
  └── Entities/          # Quote, Mood, Category, QuoteCategory

QuotesApp.Application/
  ├── DTOs/             # Data Transfer Objects
  ├── Interfaces/        # Repository och Service interfaces
  ├── Mappings/          # Entity-DTO mapping
  └── Services/          # Business logic

QuotesApp.Infrastructure/
  ├── Data/              # DbContext, DbSeeder
  ├── Migrations/        # EF Core migrations
  └── Repositories/      # Repository implementations

QuotesApp.API/
  ├── Controllers/       # REST API endpoints
  └── Program.cs         # Startup och konfiguration

QuotesApp.Tests/
  └── Services/          # Enhetstester

quotesapp-frontend/
  ├── src/
  │   ├── api/           # API client
  │   ├── pages/         # React sidor (Home, List, Detail, Create)
  │   ├── App.tsx         # Router och navigation
  │   └── main.tsx        # Entry point
  └── .env                # Miljövariabler (API URL)
```

## 🐛 Kända Buggar

Inga kända buggar för närvarande.

## 📝 Ytterligare Information

- **Seed Data**: Databasen seedas automatiskt med moods, kategorier och exempel-quotes vid första körning.
- **CORS**: Konfigurerad för `http://localhost:5173` och `http://localhost:3000`.
- **Logging**: Grundläggande logging implementerad med ILogger.
- **Validering**: Input-validering med Data Annotations i DTOs och Zod i frontend.

## 👨‍💻 Utvecklad av

Skoluppgift - Fullstack .NET + React
