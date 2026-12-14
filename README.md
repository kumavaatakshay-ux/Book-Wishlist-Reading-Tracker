# CDAC PGCP-AC .NET 9 Mini Project: Book Wishlist & Reading Tracker

## Overview
An easy, clean **ASP.NET Core 9.0 MVC** Book Wishlist & Reading Tracker built strictly using concepts covered up to **Partial Views** in the CDAC PGCP-AC syllabus (Sessions 1–17), without using a database.

## Syllabus Concepts Covered
- **Models & Data Annotations:** `Book` model with `[Required]`, `[StringLength]`, and `[Range]` validations, plus `BookGenre` and `ReadingStatus` enums.
- **Partial Views:**
  - `Views/Shared/_BookCard.cshtml`: Displays each book card with status badge, star rating, quick update dropdowns, and delete button.
  - `Views/Shared/_AddBookForm.cshtml`: Strongly typed form to add new books.
  - `Views/Shared/_ValidationScriptsPartial.cshtml`: Included in `Views/Shared/` so client-side validation works immediately.
- **LINQ & Extension Methods:** `Where`, `OrderByDescending`, `Count`, `FirstOrDefault` queries, plus `ToStarDisplay()`, `ToBadgeColor()`, and `ToFriendlyLabel()` extension methods.
- **Delegates, Events & Custom Exceptions:** `BookActivityEventHandler` delegate and `OnBookActivity` event logging every add/update/delete action to `Data/activity.log`, plus `DuplicateBookException`.
- **File I/O & JSON Persistence:** `System.Text.Json` reading/writing `Data/books.json` with thread-safe `lock` synchronization.
- **MVC State Management:** `Session`, `TempData`, and `ViewBag`.

## How to Run
1. Extract `BookWishlistMVC_DotNet9.zip`.
2. Open a terminal inside the `BookWishlistMVC` folder (where `BookWishlistMVC.csproj` is located) or open `BookWishlistMVC.csproj` in Visual Studio 2022.
3. Run:
   ```bash
   dotnet run
   ```
4. Open the displayed `http://localhost:xxxx` URL in your browser.
