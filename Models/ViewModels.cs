namespace BookWishlistMVC.Models
{
    public class BookDashboardViewModel
    {
        public List<Book> Books { get; set; } = new();
        public Book NewBook { get; set; } = new();
        public ReadingStatus? ActiveStatusFilter { get; set; }
        public string? SearchQuery { get; set; }

        public int TotalCount { get; set; }
        public int WantToReadCount { get; set; }
        public int ReadingCount { get; set; }
        public int CompletedCount { get; set; }
    }
}
