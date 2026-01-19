
using Stusdent_task22.Models;
using System.ComponentModel.DataAnnotations;

namespace Stusdent_task22.Models
{
    public class Task
    {
        public int TaskId { get; set; }
        [Required(ErrorMessage = "enter title of task please")]
        public string title { get; set; }
        public string? Description { get; set; }

        public ICollection<Student> Student { get; set; } = new List<Student>();
    }
}
