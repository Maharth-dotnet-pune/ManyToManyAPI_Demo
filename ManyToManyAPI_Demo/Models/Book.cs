using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        public decimal Price { get; set; }

        // Navigation Property (Many-to-Many)
        public ICollection<BookOrder> Orders { get; set; }
    }
}
