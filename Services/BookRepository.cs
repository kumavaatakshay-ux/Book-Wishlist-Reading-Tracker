using System.Text.Json;
using BookWishlistMVC.Exceptions;
using BookWishlistMVC.Models;

namespace BookWishlistMVC.Services
{
    // Delegate & Event declaration (Syllabus Session 8 & 9)
    public delegate void BookActivityEventHandler(string actionMessage);

    public class BookRepository
    {
        private readonly string _booksFilePath;
        private readonly string _activityLogPath;
        private List<Book> _books;
        private readonly object _fileLock = new();

        public event BookActivityEventHandler? OnBookActivity;

        public BookRepository(IWebHostEnvironment env)
        {
            string dataDir = Path.Combine(env.ContentRootPath, "Data");
            Directory.CreateDirectory(dataDir);

            _booksFilePath = Path.Combine(dataDir, "books.json");
            _activityLogPath = Path.Combine(dataDir, "activity.log");

            _books = LoadBooksFromFile();

            // Subscribe event handler to append reading history to activity.log
            OnBookActivity += LogActivityToFile;
        }

        private List<Book> LoadBooksFromFile()
        {
            if (!File.Exists(_booksFilePath))
                return new List<Book>();

            string json = File.ReadAllText(_booksFilePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<Book>>(json, options) ?? new List<Book>();
        }

        private void SaveBooksToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_booksFilePath, JsonSerializer.Serialize(_books, options));
        }

        public List<Book> GetBooks(ReadingStatus? statusFilter = null, string? search = null)
        {
            IEnumerable<Book> query = _books;

            if (statusFilter.HasValue)
            {
                query = query.Where(b => b.Status == statusFilter.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(b =>
                    b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderByDescending(b => b.Id).ToList();
        }

        public (int Total, int Want, int Reading, int Completed) GetStats()
        {
            return (
                _books.Count,
                _books.Count(b => b.Status == ReadingStatus.WantToRead),
                _books.Count(b => b.Status == ReadingStatus.CurrentlyReading),
                _books.Count(b => b.Status == ReadingStatus.Completed)
            );
        }

        public void AddBook(Book book)
        {
            lock (_fileLock)
            {
                bool exists = _books.Any(b =>
                    b.Title.Equals(book.Title.Trim(), StringComparison.OrdinalIgnoreCase));

                if (exists)
                {
                    throw new DuplicateBookException(book.Title);
                }

                book.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
                book.AddedOn = DateTime.Now;
                _books.Add(book);
                SaveBooksToFile();

                OnBookActivity?.Invoke($"Added '{book.Title}' by {book.Author} [{book.Status}]");
            }
        }

        public void UpdateStatusAndRating(int id, ReadingStatus newStatus, int rating)
        {
            lock (_fileLock)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    book.Status = newStatus;
                    book.Rating = Math.Clamp(rating, 0, 5);
                    SaveBooksToFile();

                    OnBookActivity?.Invoke($"Updated '{book.Title}' -> Status: {newStatus}, Rating: {book.Rating}/5");
                }
            }
        }

        public void DeleteBook(int id)
        {
            lock (_fileLock)
            {
                var book = _books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    _books.Remove(book);
                    SaveBooksToFile();

                    OnBookActivity?.Invoke($"Removed '{book.Title}' from wishlist");
                }
            }
        }

        private void LogActivityToFile(string message)
        {
            lock (_fileLock)
            {
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {message}{Environment.NewLine}";
                File.AppendAllText(_activityLogPath, line);
            }
        }

        public List<string> GetRecentActivity(int count = 5)
        {
            if (!File.Exists(_activityLogPath))
                return new List<string>();

            return File.ReadAllLines(_activityLogPath)
                .Reverse()
                .Take(count)
                .ToList();
        }
    }
}
