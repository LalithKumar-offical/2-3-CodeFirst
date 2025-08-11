using System.ComponentModel.DataAnnotations;

namespace _2_3_tables_codefirst.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        public string AuthorName { get; set; }

        // Navigation Property - One author can write many books
        public IList<Book> Books { get; set; }
    }
}
