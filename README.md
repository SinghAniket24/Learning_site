# EduStream
 
EduStream is an ASP.NET Core web application that turns YouTube content into structured, day-wise study plans. Users choose a topic, the number of days and their daily study time, and EduStream builds a schedule, saves it to their account and tracks their progress. It also includes an AI study chatbot and topic-wise quizzes.
 
## How It Works
 
1. A signed-in user enters a topic, an optional YouTube channel, the number of days and the daily study time.
2. EduStream finds a matching playlist through the YouTube Data API. If none exists, it searches for videos and filters out very short and irrelevant ones.
3. The videos are split across the days to fit the daily time budget. A video that does not fit in the remaining time is divided into parts.
4. The plan is saved to the user's account in Supabase (PostgreSQL), where they can mark videos as complete and follow their progress.
 
## Features
 
- **Authentication:** Auth0 login (OpenID Connect) with cookie sessions
- **Plan generation:** day-wise schedules built from YouTube playlists or searched videos
- **Per-user plans:** each user can only open their own plans
- **Progress tracking:** mark videos complete or undo, with progress shown for every plan
- **AI chatbot:** study questions answered by the Gemini API, with related YouTube videos
- **Quizzes:** topic-wise multiple-choice questions with server-side scoring
- **Recommended plans** and an embedded video player
 
## Tech Stack
 
| Layer | Technologies |
| --- | --- |
| Frontend | Razor Pages, HTML, CSS, JavaScript, Bootstrap |
| Backend | C#, ASP.NET Core 8 |
| Database | Supabase (PostgreSQL) |
| Authentication | Auth0 |
| APIs | YouTube Data API v3, Gemini API |
 
## Project Structure
 
- `Pages/`: Razor Pages for plans, quizzes, chatbot, video player and account
- `Services/`: plan storage (`PlanRepository`) and the Supabase client
- `Models/Entities/`: Supabase table models
- `wwwroot/`: static assets, quiz questions and recommended plans
 
## Getting Started
 
**Prerequisite:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). API keys and the Supabase and Auth0 settings are read from environment variables (see `.env.example`).
 
```bash
dotnet run
```
 