using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeAutomation.Models
{
   
    [Table("Customers")]
    public class Customer
    {
      
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Customer_Id { get; set; }

        
        [Required(ErrorMessage = "Müşteri adı zorunludur.")]
        [MaxLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        public string Customer_Name { get; set; }

        
        [Required(ErrorMessage = "Müşteri soyadı zorunludur.")]
        [MaxLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        public string Customer_Surname { get; set; }

        
        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [MaxLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        public string Customer_Phone { get; set; }

        
        public virtual ICollection<Order> Orders { get; set; }

        public Customer()
        {
            Orders = new HashSet<Order>();
        }

        
        public override string ToString()
        {
            return $"{Customer_Name} {Customer_Surname}";
        }
    }
}
