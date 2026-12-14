using System.ComponentModel.DataAnnotations;

namespace BookWishlistMVC.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(60, MinimumLength = 2)]
        public string Author { get; set; } = string.Empty;

        [Required]
        public BookGenre Genre { get; set; }

        [Required]
        [Display(Name = "Reading Status")]
        public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5 stars.")]
        public int Rating { get; set; } = 0;

        [StringLength(250)]
        public string? Notes { get; set; }

        public DateTime AddedOn { get; set; } = DateTime.Now;
    }
}
