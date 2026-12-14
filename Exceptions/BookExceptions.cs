namespace BookWishlistMVC.Exceptions
{
    public class DuplicateBookException : Exception
    {
        public DuplicateBookException(string title)
            : base($"The book '{title}' is already in your wishlist!") { }
    }
}
