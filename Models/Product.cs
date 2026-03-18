using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoVanBinh.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Range(0.01,100000, ErrorMessage = "Price must be greater than 1000000")]
        public decimal Price { get; set; }
        [ForeignKey("Category")]
        public decimal CategoryId { get; set; }
        //Navigation property
        public Category? Category { get; set; }
    }
}
