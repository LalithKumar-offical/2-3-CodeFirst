using System.ComponentModel.DataAnnotations;

namespace _2_3_tables_codefirst.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        public string BookName { get; set; }

        // Foreign Key to Author
        public int AuthorId { get; set; }

        // Navigation Property
        public Author Author { get; set; }
    }
}
