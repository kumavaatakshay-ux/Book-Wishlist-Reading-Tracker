using BookWishlistMVC.Models;

namespace BookWishlistMVC.Extensions
{
    public static class BookExtensions
    {
        public static string ToStarDisplay(this int rating)
        {
            if (rating <= 0) return "Not Rated";
            int clamped = Math.Clamp(rating, 1, 5);
            return new string('★', clamped) + new string('☆', 5 - clamped);
        }

        public static string ToBadgeColor(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "bg-warning text-dark",
                ReadingStatus.CurrentlyReading => "bg-info text-dark",
                ReadingStatus.Completed => "bg-success",
                _ => "bg-secondary"
            };
        }

        public static string ToFriendlyLabel(this ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "Want to Read",
                ReadingStatus.CurrentlyReading => "Currently Reading",
                ReadingStatus.Completed => "Completed",
                _ => status.ToString()
            };
        }
    }
}
