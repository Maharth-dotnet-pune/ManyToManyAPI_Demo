using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo.Models
{
    public class BookOrder
    {
        [Key]
        public int Id { get; set; }

        // Foreign keys
        public int BookId { get; set; }
        public int OrderId { get; set; }

        // Navigation properties
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        public int Quantity { get; set; }
    }
}
