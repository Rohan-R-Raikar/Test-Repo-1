# SampleNo – Social Media Web Application

Built with ASP.NET Core MVC (.NET 8)

## 🚀 Project Overview

SampleNo is a full-featured social media web application built using ASP.NET Core MVC (.NET 8).

It includes:

- User Authentication & Authorization
- Post & Story Management
- Real-Time Chat (SignalR)
- Follow & Like System
- Background Job Processing (Hangfire)
- RESTful APIs
- Repository & Service Pattern Architecture
- Entity Framework Core (Code First)
- Clean Layered Structure

This project demonstrates enterprise-level architecture and scalable design principles.

## 🏗 Architecture Overview

The application follows a layered architecture with separation of concerns:
Presentation Layer (MVC + API) ↓ Service Layer (Business Logic) ↓ Repository Layer (Data Access) ↓ Entity Layer (Domain Models) ↓ Database (EF Core)


Copy code

### Key Architectural Patterns Used

- Repository Pattern
- Service Layer Pattern
- Dependency Injection
- Entity Framework Core (Code First)
- Identity Authentication
- Real-Time Communication (SignalR)
- Background Processing (Hangfire)

## 📂 Project Structure

### 🔹 Solution Level
Test-Repo-1 ├── SampleNoSolution.sln └── SampleNo (Main Web Application)


Copy code

### 🔹 Core Project Structure

#### 📁 Controllers
Handles HTTP requests.
Controllers ├── DashboardController ├── HomeController ├── ProfileController └── ApiControllers ├── AuthApiController ├── DashboardApiController └── ProfileApiController


Copy code

✔ Hybrid architecture (MVC + REST APIs)

#### 📁 Entity (Domain Models)
Entity ├── ApplicationUser ├── Post ├── Story ├── Message ├── Follow ├── Like └── Content


Copy code

Represents the database models for:

- Users
- Posts
- Stories
- Messages
- Followers
- Likes

#### 📁 Data
Data └── ApplicationDbContext.cs


Copy code

- Configures Entity Framework Core
- Manages database sets
- Integrates ASP.NET Identity

#### 📁 Repositories
Repositories IRepositories


Copy code

Implements repository pattern for:

- User
- Post
- Story
- Message
- Follow
- Like

Each repository has:

- Interface (IRepository)
- Concrete Implementation

#### 📁 Services
Services IServices


Copy code

Contains business logic separated from controllers.

This ensures:

- Clean code
- Testability
- Maintainability

#### 📁 Models (DTOs & ViewModels)
Models ├── DTOs ├── ViewModels


Copy code

Used for:

- API data transfer
- UI rendering
- Preventing overexposure of entities

#### 📁 Identity
Areas/Identity


Copy code

Provides:

- Login
- Register
- Logout
- Authentication system

Built using ASP.NET Core Identity.

#### 📁 Real-Time Communication
Hubs └── ChatHub.cs


Copy code

Implements SignalR for real-time chat functionality.

#### 📁 Background Jobs
Jobs └── ContentStatusScheduler.cs


Copy code

Uses Hangfire for background processing.

#### 📁 Migrations
Migrations


Copy code

Entity Framework Core migrations for:

- Initial schema
- Content updates
- Profile image additions

#### 📁 Static Files
wwwroot ├── css ├── js ├── Images ├── uploads ├── posts ├── profile └── stories


Copy code

Stores:

- Uploaded media
- Stylesheets
- JavaScript
- Bootstrap & jQuery libraries

## 🔐 Authentication & Security

- ASP.NET Core Identity
- JWT Authentication (for APIs)
- Role-based Authorization
- Secure password hashing
- Protected API endpoints

## 🗄 Database

- Entity Framework Core (Code First)
- SQL Server / SQLite Support
- Migration-based schema updates

## ⚙ Technologies Used
Technology

Purpose

.NET 8

Backend Framework

ASP.NET Core MVC

Web Framework

Entity Framework Core

ORM

SQL Server / SQLite

Database

ASP.NET Identity

Authentication

JWT

API Security

SignalR

Real-Time Chat

Hangfire

Background Jobs

AutoMapper

Object Mapping

Bootstrap

UI Styling

jQuery

Frontend Scripting

🌟 Features
👤 User Features
Register / Login / Logout
Update profile
Upload profile image
Search users
📝 Post Features
Create post
Upload image/video
View posts
Like posts
📖 Story Features
Upload story
View stories
Media support
💬 Chat System
Real-time messaging
SignalR integration
👥 Social Interaction
Follow users
Like content
⚙ Background Processing
Automated content status scheduling
🧪 How to Run the Project
Clone Repository


Copy code
git clone <repository-url>
Navigate to Project


Copy code
cd SampleNo
Update Connection String
Edit appsettings.json:

json

Copy code
"ConnectionStrings": {
  "DefaultConnection": "Your_SQL_Server_Connection_String"
}
Apply Migrations


Copy code
dotnet ef database update
Run Application


Copy code
dotnet run
Open in browser:
https://localhost:5001

🧱 Design Principles Followed
Separation of Concerns
SOLID Principles
Dependency Injection
Clean Architecture Structure
Maintainable & Scalable Design
📌 Important Notes
bin/ and obj/ folders should not be pushed to Git.
Ensure .gitignore includes build artifacts.
Uploaded media stored in wwwroot/uploads.
📈 Future Improvements
Add Unit Testing
Add Role-Based Admin Panel
Implement Caching (Redis)
Dockerize Application
CI/CD Pipeline Integration
Pagination & Performance Optimization
🎯 Project Type
This is a production-style enterprise social media web application suitable for:

Portfolio showcase
Interview demonstration
Learning enterprise architecture
Real-world scalable application development
👨‍💻 Author
Developed as part of advanced ASP.NET Core learning and architecture implementation.