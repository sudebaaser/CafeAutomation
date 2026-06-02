using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeAutomation.Models
{
    
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Product_Id { get; set; }

        
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
        public string Product_Name { get; set; }

        
        [Required(ErrorMessage = "Ürün fiyatı zorunludur.")]
        public decimal Product_Price { get; set; }

        
        [Required]
        [ForeignKey("Category")]
        public int Category_Id { get; set; }

        
        public virtual Category Category { get; set; }

        
        public virtual ICollection<Order> Orders { get; set; }

        public Product()
        {
            Orders = new HashSet<Order>();
        }

        
        public override string ToString()
        {
            return $"{Product_Name} - {Product_Price:C2}";
        }
    }
}
