# TicketResolver

A bilingual IT support ticket management system built with ASP.NET Core 10 and Blazor Server.

## Features

- **Bilingual UI** — full English/French language switching without page reload
- **Role-based access** — Admin sees all tickets; Users see only their own
- **Ticket lifecycle** — Open → In Progress → Complete with resolution notes
- **Auto language detection** — detects whether a ticket was submitted in English or French
- **Side-by-side translation** — ticket detail shows original and translated version together
- **Authentication** — cookie-based login/signup, secure password hashing (SHA-256)
- **Admin dashboard** — stats by status, priority, and submission language

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 10 |
| UI | Blazor Server (Interactive Server Mode) |
| ORM | Entity Framework Core 10 |
| Database | SQLite |
| Auth | Cookie Authentication + Claims-based RBAC |
| Localization | Custom in-memory LanguageService (EN/FR) |

## Default Admin Account
```
Email:    admin@admin.com
Password: 123456
```

## Getting Started
```bash
dotnet restore
dotnet run --environment Development
```

Open http://localhost:5000

## Project Structure
```
Components/
├── Layout/MainLayout.razor     # App shell with EN/FR toggle and nav
├── Pages/
│   ├── Home.razor              # Dashboard with ticket stats
│   └── Tickets/
│       ├── Index.razor         # Ticket list with status filter
│       ├── New.razor           # Submit new ticket
│       └── Detail.razor        # Bilingual side-by-side view + status update
Pages/Account/
│   ├── Login.cshtml            # Login page
│   ├── Signup.cshtml           # Registration page
│   └── Logout.cshtml           # Logout handler
Services/
├── TicketService.cs            # Ticket CRUD and stats
├── UserService.cs              # Auth, password hashing, admin seed
├── TranslationService.cs       # Language detection + translation
└── LanguageService.cs          # Reactive bilingual state (scoped per circuit)
```
