using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeAutomation.Models
{
   
    [Table("Orders")]
    public class Order
    {
       
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Order_Id { get; set; }

       
        [Required]
        [ForeignKey("Customer")]
        public int Customer_Id { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int Product_Id { get; set; }

       
        [Required]
        public DateTime Order_Date { get; set; }

        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        public int Order_Quantity { get; set; }

       
        public virtual Customer Customer { get; set; }

       
        public virtual Product Product { get; set; }
    }
}
