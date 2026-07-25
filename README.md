# QuizMaster — Trivia Quiz Platform (ASP.NET Core MVC + Flutter)

A full-stack trivia quiz platform with an ASP.NET Core MVC website and JSON API, paired with a Flutter mobile/web quiz app.

## Features

- Browse quizzes by category with emoji, difficulty, and question count
- Play quizzes one question at a time with progress tracking
- Submit answers, get scored instantly, and see a leaderboard
- Review answers after completing a quiz (correct vs incorrect)
- MVC website for managing quizzes and questions (CRUD)
- JSON API for the Flutter app to consume

## Tech Stack

- **Backend:** ASP.NET Core MVC (.NET 10) + Entity Framework Core (SQLite)
- **Frontend:** Flutter (Material 3, Dart)
- **Database:** SQLite (auto-seeded on first run)

## Project Structure

```
aspnet_flutter_quiz_master/
├── server/
│   └── QuizMaster.Mvc/          # ASP.NET Core MVC + API
│       ├── Controllers/          # MVC controllers
│       │   └── Api/              # JSON API controller
│       ├── Models/               # Entity models
│       ├── Data/                 # DbContext + seed data
│       └── Views/                # Razor views
├── client/
│   └── quiz_master_app/          # Flutter app
│       └── lib/
│           ├── models/           # Dart data models
│           ├── services/         # API service
│           └── screens/          # UI screens
├── README.md
└── .gitignore
```

## Getting Started

### Backend (ASP.NET Core MVC)

```bash
cd server\QuizMaster.Mvc
dotnet run
```

The server starts at **http://localhost:5005**.
- Website: http://localhost:5005/
- API: http://localhost:5005/api/quizzes

The database is auto-created and seeded with 3 quizzes and sample results on first run.

### Flutter App

```bash
cd client\quiz_master_app
flutter pub get
flutter run -d chrome
```

> **Note for Android emulator:** Change `baseUrl` in `lib/services/api_service.dart` to `http://10.0.2.2:5005`.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/quizzes` | List all quiz summaries |
| GET | `/api/quizzes/{id}/play` | Get quiz with questions (no answers revealed) |
| POST | `/api/quizzes/{id}/submit` | Submit answers, get score + leaderboard |
| GET | `/api/quizzes/{id}/leaderboard` | Top 10 results for a quiz |

## MVC Routes

| Controller | Action | Route |
|------------|--------|-------|
| Quizzes | Index | `/Quizzes` |
| Quizzes | Details | `/Quizzes/Details/{id}` |
| Quizzes | Create | `/Quizzes/Create` |
| Quizzes | Edit | `/Quizzes/Edit/{id}` |
| Quizzes | Delete | `/Quizzes/Delete/{id}` |
| Questions | Index | `/Questions?quizId={id}` |
| Questions | Create | `/Questions/Create?quizId={id}` |
| Questions | Delete | `/Questions/Delete/{id}` |

The MVC site manages quizzes and questions. The Flutter app and API handle the quiz-playing experience and leaderboards.
