# 🎓 EduStream

## 📘 Overview
EduStream is a learning website that helps users create structured study plans using YouTube content.  
It combines video learning, quizzes, and AI chatbot support to make studying more organized and interactive.

---

## 🌐 Main Features
- Login & Authentication (Auth0)  
- Dashboard with personalized view  
- Create & Save Study Plans using YouTube API  
- My Plans & Progress Tracking  
- AI Chatbot (Gemini API) for study chat  
- Quiz Section for self-assessment  
- Video Player 

---

## 🧩 Technologies Used
- **Frontend:** HTML, CSS, JavaScript, Bootstrap  
- **Backend:** ASP.NET Core Razor Pages  
- **Database:** Supabase (PostgreSQL)  
- **APIs:** YouTube Data API, Gemini API, Auth0

---

## ⚙️ Setup
1. Copy `.env.example` to `.env`:
   ```bash
   cp .env.example .env
   ```
2. Fill in the required values in `.env` (`Auth0__ClientSecret`, `YouTube__ApiKey`, `Gemini__ApiKey`, `Supabase__Url`, and `Supabase__Key`).
3. Run the application:
   ```bash
   dotnet run
   ```

