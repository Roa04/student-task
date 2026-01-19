using System.ComponentModel.DataAnnotations;

namespace Stusdent_task22.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Enter student name please")]
        public string Name { get; set; }


        public Task? Task { get; set; }
        public int? TaskId { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
    }
}
