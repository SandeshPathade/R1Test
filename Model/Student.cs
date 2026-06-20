using System.ComponentModel.DataAnnotations;

namespace R1Test.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Address {  get; set; }
       
        public string? CreatedBy { get; set; }
        
        public string? UpdatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; }
       
        public DateTime UpdatedAt { get; set; }
    }
}
