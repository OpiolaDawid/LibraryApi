using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Models
{
    public class Author
    {
        public int id { get; set; }

        [Required]
        public string first_name { get; set; }

        [Required]
        public string last_name { get; set; }

        [JsonIgnore]
        public List<Book> Books { get; set; } = new List<Book>();
    }

    public class Book
    {
        public long id { get; set; }

        [Required]
        public string title { get; set; }

        [Range(0, int.MaxValue)]
        public int year { get; set; }

        public int authorId { get; set; }

        public Author author { get; set; }

        [JsonIgnore]
        public List<Copy> Copies { get; set; } = new List<Copy>();
    }

    public class Copy
    {
        public int id { get; set; }

        public long bookId { get; set; }

        [JsonIgnore]
        public Book Book { get; set; }

        public string inventory_number { get; set; }
    }

    public class BookDto
    {
        [Required]
        public string title { get; set; }

        [Range(0, int.MaxValue)]
        public int year { get; set; }

        [Required]
        public int authorId { get; set; }
    }

    public class CopyDto
    {
        [Required]
        public long bookId { get; set; } 
        public string inventory_number { get; set; }
    }
}
