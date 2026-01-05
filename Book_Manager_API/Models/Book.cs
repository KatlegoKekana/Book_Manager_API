using System.ComponentModel.DataAnnotations;

namespace Book_Manager_API.Models
{
    //Book Model
    public class Book
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Year Published is required.")]
        [Range(1, 9999, ErrorMessage = "Please enter a valid year.")]
        public int YearPublished { get; set; }
        public string? Genre { get; set; }
    }
}
