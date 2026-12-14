using Microsoft.AspNetCore.Mvc;
using BookWishlistMVC.Exceptions;
using BookWishlistMVC.Models;
using BookWishlistMVC.Services;

namespace BookWishlistMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookRepository _repository;

        public HomeController(BookRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Index(ReadingStatus? status, string? search)
        {
            // Remember last selected filter in Session (Syllabus Session 14-20)
            if (status.HasValue)
            {
                HttpContext.Session.SetString("LastFilter", status.Value.ToString());
            }

            var stats = _repository.GetStats();
            ViewBag.RecentActivity = _repository.GetRecentActivity(5);

            var viewModel = new BookDashboardViewModel
            {
                Books = _repository.GetBooks(status, search),
                NewBook = new Book(),
                ActiveStatusFilter = status,
                SearchQuery = search,
                TotalCount = stats.Total,
                WantToReadCount = stats.Want,
                ReadingCount = stats.Reading,
                CompletedCount = stats.Completed
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBook([Bind(Prefix = "NewBook")] Book newBook)
        {
            if (!ModelState.IsValid)
            {
                var stats = _repository.GetStats();
                ViewBag.RecentActivity = _repository.GetRecentActivity(5);
                var fallbackVm = new BookDashboardViewModel
                {
                    Books = _repository.GetBooks(),
                    NewBook = newBook,
                    TotalCount = stats.Total,
                    WantToReadCount = stats.Want,
                    ReadingCount = stats.Reading,
                    CompletedCount = stats.Completed
                };
                return View("Index", fallbackVm);
            }

            try
            {
                _repository.AddBook(newBook);
                TempData["Success"] = $"'{newBook.Title}' added to your reading list!";
            }
            catch (DuplicateBookException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateBook(int id, ReadingStatus status, int rating)
        {
            _repository.UpdateStatusAndRating(id, status, rating);
            TempData["Success"] = "Book status and rating updated!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteBook(int id)
        {
            _repository.DeleteBook(id);
            TempData["Success"] = "Book removed from wishlist.";
            return RedirectToAction("Index");
        }
    }
}
