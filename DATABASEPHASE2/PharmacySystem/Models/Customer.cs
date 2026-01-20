using System.ComponentModel.DataAnnotations;

namespace PharmacySystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        [Required]
        public string FName { get; set; } // First Name

        [Required]
        public string LName { get; set; } // Last Name

        public string Phone { get; set; }

        [Required]
        public string Email { get; set; }
    }
}