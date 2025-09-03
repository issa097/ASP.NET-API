using System.ComponentModel.DataAnnotations;

namespace APIProducerProject.Model
{
    public class Citizens
    {
        [Key]
        public int Nat_id {  get; set; }
        [Required (ErrorMessage = "Required Field")]
        public string FName { get; set; }
        [Required]
        public string LName {  get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Phone { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public bool IsMarrid { get; set; }
    }
}
