using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ConsumeApiProject.Models
{
    public class ShowProduct
    {
       
        public int Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public int Quantity     { get; set; }
        [RegularExpression(@"^(?:\+9627|9627|07)\d{8}$", ErrorMessage = "Phone number must be a valid Jordanian number.")]
        public string PhoneNumber { get; set; }
    }
}
