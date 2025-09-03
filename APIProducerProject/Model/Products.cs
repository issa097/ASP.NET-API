using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace APIProducerProject.Model
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int Quantity { get; set; }

        [RegularExpression(@"^(?:\+9627|9627|07)\d{8}$", ErrorMessage = "Phone number must be a valid Jordanian number.")]
        public string PhoneNumber { get; set; }




    }
}
