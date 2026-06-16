# Collaborative Note-Taking API

A robust, collaborative note-taking REST API built with .NET 10 and C#. This application supports rich text/markdown notes, file attachments, inline images, note sharing between users, and email forwarding.

## 🚀 Tech Stack
* **Framework:** .NET 10 (C#)
* **Architecture:** RESTful Web API
* **Authentication:** JWT Bearer Token

## 📐 Coding & Casing Conventions

To maintain consistency across the collaboration, please adhere to the following casing rules:

* **API Payloads (JSON):** `camelCase`
  * All JSON requests and responses are strictly configured to use `camelCase` (e.g., `categoryId`, `createdAt`, `passwordHash`).
* **C# Backend Code:** `PascalCase` and `camelCase`
  * **Classes, Records, Interfaces, Methods, Properties:** `PascalCase` (e.g., `NoteShare`, `GetNotesAsync()`).
  * **Local Variables & Method Parameters:** `camelCase` (e.g., `userId`, `searchQuery`).
* **Database Tables/Columns:** Pluralized table names, `PascalCase` columns (Entity Framework default)

## 🗄️ Data Models

* **User:** `Id`, `Email` (unique), `PasswordHash`, `PhoneNumber`, `CreatedAt`
* **Category:** `Id`, `Name`, `Description`, `OwnerId` (FK)
* **Note:** `Id`, `Title`, `Content`, `ContentType` (PlainText/Markdown), `IsPinned`, `OwnerId` (FK), `CategoryId` (FK - nullable), `CreatedAt`, `UpdatedAt`
* **NoteShare:** `Id`, `NoteId` (FK), `TargetUserId` (FK), `TargetUserEmail`, `SharedAt` *(Unique constraint on NoteId + TargetUserId)*
* **NoteAttachment:** `Id`, `NoteId` (FK), `FileName`, `FileType` (pdf, txt, jpg, jpeg, png), `UploadedAt`
* **NoteImage:** `Id`, `NoteId` (FK), `FileName`, `StoredFileName`, `Url`, `UploadedAt`

## 🔌 API Endpoints

### Authentication & Users
* **`POST /api/auth/login`** — *WIP*
* **`POST /api/auth/register`** — *WIP*
* **`GET /api/users/search`** — Search for users to share notes with *(WIP)*

### Notes (Authenticated, Owner Only)
* **`GET /api/notes`** — List own notes. Supports filtering: `?search=keyword` (filters title & content).
* **`POST /api/notes`** — Create a note. (`categoryId` is optional).
* **`GET /api/notes/{id}`** — Get a single note, including its attachments and images.
* **`PUT /api/notes/{id}`** — Full update of a note.
* **`PATCH /api/notes/{id}`** — Partial update of a note.
* **`DELETE /api/notes/{id}`** — Delete a note.

### Categories (Authenticated, Owner Only)
* **`GET /api/categories`** — List categories belonging to the logged-in user.
* **`POST /api/categories`** — Create a category.
* **`GET /api/categories/{id}`** — Get a single category.
* **`PUT /api/categories/{id}`** — Update a category.
* **`DELETE /api/categories/{id}`** — Delete a category.

### File & Image Uploads (Owner Only)
* **`GET /api/notes/{id}/attachments`** — List attachments for a note.
* **`POST /api/notes/{id}/attachments`** — Upload a file (pdf, txt, jpg, png).
* **`DELETE /api/notes/{id}/attachments/{attachmentId}`** — Remove an attachment.
* **`GET /api/notes/{id}/images`** — List inline images for a note.
* **`POST /api/notes/{id}/images`** — Upload an inline image to embed in content.

### Note Sharing
* **`POST /api/notes/{id}/share`** — Share note with another user (via `target_user_id`).
* **`DELETE /api/notes/{id}/share/{targetUserId}`** — Revoke access for a specific user.
* **`GET /api/notes/shared-with-me`** — List notes shared with the logged-in user (Read-only).
* **`GET /api/notes/my-shared`** — List notes the logged-in user has shared out.

### Email Integration
* **`POST /api/notes/{id}/send-email`** — Send note content (and optional attachments) to any email address via SMTP.

## 🛠️ Getting Started

1. Clone the repository.
2. Ensure you have the [.NET 10 SDK](https://dotnet.microsoft.com/) installed.
3. Update the `appsettings.Development.json` with your local database connection string and SMTP credentials.
4. Run Entity Framework migrations to set up your local database:
   ```bash
   dotnet ef database update
