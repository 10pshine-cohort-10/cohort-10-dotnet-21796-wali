# Task Management Tool

## Project overview
A web-based system to organize and track tasks, with authentication, roles, logging, exception handling, unit tests and a SQL database.

## Technology stack
ASP.NET Core (.NET 10), React, Entity Framework Core, SQL Server, Serilog, xUnit, SonarQube, Git, Swagger.

## Key features
- Registration and login (JWT). The first account registered is the Admin; later ones are Users.
- Admins see all tasks and assign them; users see tasks they created or were assigned.
- Task create, read, update, delete, with priority, category and due date
- Search and filter
- Serilog logs to the console and `logs/`
- Global exception handling

## Application screens
Sign up / Log in, Dashboard (with links to tasks and profile), Task list, Task detail, New / edit task, User profile.

## Project structure
```
backend/
  TaskManagement.sln
  TaskApi/        Controllers, Services, Models, Data, Infrastructure, Program.cs
  TaskApi.Tests/  Tests.cs
frontend/src/     App, Auth, Screens, TaskForm, api
sonar.ps1
```

## Setup
Needs Visual Studio 2026 (ASP.NET workload, SQL Server Express LocalDB), Node.js 22.12+.

1. Open `backend/TaskManagement.sln`, set TaskApi as startup project, press F5. The database is created from code on first run.
2. In `frontend`: `npm install`, then `npm run dev`. Open http://localhost:5173.

To use another SQL Server, edit the connection string in `appsettings.json`.
After changing models, delete the database so it can be created again.

## Testing with Swagger
Open http://localhost:5080/swagger. Call `POST /api/auth/register`, copy the `token`, click **Authorize**, paste it, then try the other APIs.

## Unit tests
Visual Studio: **Test > Run All Tests**.

## SonarQube
Start SonarQube locally, create a token, run `dotnet tool install --global dotnet-sonarscanner`, then `./sonar.ps1 -Token <token>`.
Rules for C# and JavaScript are chosen in SonarQube under **Quality Profiles**.

## Branching
`main` stays stable. Work on `feature/<name>` branches and merge through pull requests.

## GitHub, pull request and CodeRabbit
1. Create an empty GitHub repository (no README).
2. Sign in at coderabbit.ai with GitHub and give it access to the repository.
3. Run in the project root. `main` gets only `.gitignore`, so the PR contains the whole project and CodeRabbit can review all of it:
```
git init -b main
git add .gitignore
git commit -m "Initial commit"
git remote add origin https://github.com/<username>/<repo>.git
git push -u origin main
git checkout -b feature/task-management
git add .
git commit -m "Add Task Management Tool"
git push -u origin feature/task-management
```
4. On GitHub choose "Compare & pull request" (base `main`) and create it.
5. Wait for CodeRabbit's review. To ask again, comment `@coderabbitai full review`.
6. Fix the comments, commit, push, then merge.
