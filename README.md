# 📚 Book Wishlist & Reading Tracker

A simple and interactive Book Wishlist & Reading Tracker developed using **ASP.NET Core 9 MVC and C#** as my first MS.NET mini project during the CDAC PGCP-AC course.

The application helps users maintain a personal reading list, track reading progress, rate books and manage their wishlist.

## 🚀 Features

- Add new books with title, author, genre and notes.
- Track reading status:
  - Want to Read
  - Currently Reading
  - Completed
- Rate books from 0 to 5 stars.
- Search books by title or author.
- Filter books according to reading status.
- Dashboard displaying reading statistics.
- Recent activity tracking for book-related operations.
- Duplicate book detection.
- Form validation using Data Annotations.
- Persistent storage using JSON files.

## 🛠️ Technologies Used

- C#
- ASP.NET Core 9 MVC
- Razor Views
- HTML & CSS
- Bootstrap
- LINQ
- System.Text.Json
- .NET 9

## 📖 Concepts Implemented

This project helped me practically understand:

- MVC Architecture
- Models, Controllers and Views
- Partial Views
- Data Annotations and Model Validation
- LINQ Queries
- Extension Methods
- Delegates and Events
- Custom Exceptions
- File Handling and JSON Serialization
- Session and TempData
- Dependency Injection

## 📂 Project Structure

```text
BookWishlistMVC/
│
├── Controllers/
│   └── HomeController.cs
│
├── Models/
│   ├── Book.cs
│   ├── Enums.cs
│   └── ViewModels.cs
│
├── Services/
│   └── BookRepository.cs
│
├── Views/
│   ├── Home/
│   └── Shared/
│
├── Data/
│   └── books.json
│
├── Extensions/
├── Exceptions/
├── wwwroot/
│
├── Program.cs
└── BookWishlistMVC.csproj
```

## ⚙️ How to Run

1. Clone this repository.
2. Open the project folder in Visual Studio 2022 or VS Code.
3. Ensure that the .NET 9 SDK is installed.
4. Open the terminal in the project directory.
5. Execute:

```bash
dotnet restore
dotnet run
```

6. Open the localhost URL displayed in your terminal.

## 💡 Learning Outcome

Building this project helped me understand how different C# and ASP.NET Core concepts work together in a practical web application.

This is my first MS.NET project, and I look forward to building more applications while exploring backend development and database integration.

---

**Developed as part of my CDAC PGCP-AC learning journey.**
