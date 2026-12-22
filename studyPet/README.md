
# StudyPet — SPA

StudyPet is a gamified learning platform designed to
encourage student engagement through interactive quizzes,
virtual pets, daily quests, achievements and a reward system.

Students complete learning modules, earn coins, grow their
virtual pets and track their academic progress.

Developed by a team of four IT students at OsloMet for the
Web Applications course (ITPE3200), autumn 2026.

This repository contains the Single Page Application (SPA)
implementation, using React and TypeScript for the frontend
and ASP.NET Core Web API for the backend.

## Live demo

[Try StudyPet SPA](https://studypet-api.runasp.net/ )

### Demo account

Student access:

- Email: user@gmail.com
- Password: User@123

Administrator access is available upon request.

## Screenshots

### Dashboard

![Dashboard](screenshots/dashboard.webp)

### Application overview

| Login | Virtual pet |
| --- | --- |
| ![Login](screenshots/login.webp) | ![Virtual pet](screenshots/pets.webp) |

| Study modules | Interactive quizzes |
| --- | --- |
| ![Modules](screenshots/modules.webp) | ![Quizzes](screenshots/quizzes.webp) |

| Achievements | Leaderboard |
| --- | --- |
| ![Achievements](screenshots/achievements.webp) | ![Leaderboard](screenshots/leaderboard.webp) |

| Student profile | Admin interface |
| --- | --- |
| ![Profile](screenshots/profile.webp) | ![Admin](screenshots/adminview.webp) |

## Features

### Student functionality

- Interactive learning modules with multiple-choice quizzes
- Answer validation and feedback
- Virtual pet creation, feeding and growth
- Coin-based reward system
- Daily quests and rewards
- Study streak tracking
- Unlockable achievements with search and filtering
- Paginated leaderboard based on pet weight
- Student profiles and progress tracking
- Personalised dashboard

### Administration

- Module creation, editing and deletion
- Quiz question management
- Role-based access control
- Separate student and administrator interfaces

### Technical features

- RESTful API architecture
- Single Page Application with client-side navigation
- User authentication and authorization
- CRUD operations
- Relational data modelling
- Client-side and server-side validation
- Asynchronous communication between frontend and backend
- Responsive user interface
- Automated backend testing

## My contributions

Contributed to both frontend and backend development
as part of a four-person development team, including
adapting functionality from the MVC implementation
to a separate frontend and backend architecture.

### Backend development

- Development of REST API endpoints using C# and
  ASP.NET Core Web API.
- Development of entity models and data transfer objects
  (DTOs).
- Integration of gamification features, including daily
  quests, coin rewards and virtual pet functionality.
- Integration of dashboard data, player statistics
  and study progress.
- Server-side validation and error handling.
- Debugging and resolving backend and API integration issues.

### Frontend development

- Development of reusable React components using TypeScript.
- Integration of frontend components with REST API endpoints.
- Implementation of the application's fantasy-inspired
  visual identity.
- Development of shared layouts, sidebar navigation
  and dashboard components.
- Responsive design and mobile navigation.
- Client-side validation and dynamic content rendering.
- Accessibility and usability improvements.
- Debugging frontend state, styling and API communication.

### Testing, deployment and collaboration

- Collaborative development and version control using
  Git and GitHub.
- Deployment and configuration of the frontend and API.
- Testing of the publicly accessible application demo.

## Technology stack

| Layer | Technologies |
| --- | --- |
| Frontend | React, TypeScript, Vite |
| Backend | ASP.NET Core Web API, .NET 10 |
| Languages | C#, TypeScript, JavaScript |
| Styling | HTML, CSS |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| API | REST, JSON |
| Testing | xUnit |
| Architecture | Single Page Application |
| Version control | Git, GitHub |

## Architecture

The application follows a decoupled architecture,
separating the presentation layer from backend
functionality through a REST API.

```mermaid
flowchart TD
    A[Browser] --> B[React SPA]
    B <-->|HTTP / JSON| C[ASP.NET Core Web API]
    C --> D[Controllers and Application Logic]
    D --> E[Entity Framework Core]
    E --> F[(Database)]
```

### Frontend

The React application is responsible for:

- Rendering the user interface
- Client-side navigation
- Component-based UI development
- Application state management
- Client-side validation
- Communication with the backend API

### Backend

The ASP.NET Core Web API is responsible for:

- Processing HTTP requests
- Business logic
- Authentication and authorization
- Server-side validation
- Database operations
- Returning structured JSON responses

This separation allows the frontend and backend to be
developed and deployed independently.

## Data modelling

Entity Framework Core is used to manage database access
and relationships between application entities.

The application demonstrates:

- Relational database modelling
- One-to-many and many-to-many relationships
- CRUD operations
- Data transfer objects (DTOs)
- Data validation
- Database integration through REST API endpoints

## Authentication and authorization

The application includes user authentication and
role-based authorization to distinguish between
students and administrators.

Protected API endpoints restrict access according
to the authenticated user's permissions.

Administrative functionality is separated from
regular student functionality.

## Automated testing

The backend includes 12 automated unit tests
implemented using xUnit.

Automated testing is used to verify backend
functionality and improve application reliability.

Run the tests with:

```bash
dotnet test
```

## Getting started

### Prerequisites

- .NET 10 SDK
- Node.js
- npm
- A configured database connection

### Clone the repository

```bash
git clone https://github.com/Mal-wina/StudyPet.git
```

### Run the backend

Navigate to the backend project directory and
configure the database connection.

```bash
dotnet restore
dotnet run
```

### Run the frontend

Open a separate terminal and navigate to the
React application directory.

```bash
npm ci
npm run dev
```

Ensure that the frontend is configured to communicate
with the correct backend API URL.

Open the local frontend URL displayed in the terminal.

## MVC implementation

StudyPet was also implemented using a traditional
server-side Model-View-Controller architecture
with ASP.NET Core MVC and Razor views.

[View the MVC implementation](https://github.com/Mal-wina/BasicStudyPet)

Developing both implementations provided practical
experience with two different web application
architectures, including server-side rendering and
client-side rendering through a separate REST API.

## Project context

- Institution: OsloMet
- Course: ITPE3200 - Web Applications
- Semester: Autumn 2026
- Team size: 4

The project provided practical experience with full-stack
development, component-based frontend development,
REST API design, relational data modelling, authentication,
automated testing, deployment and collaborative software
development.
