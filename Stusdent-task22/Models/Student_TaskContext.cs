using Microsoft.EntityFrameworkCore;

namespace Stusdent_task22.Models
{
    public class Student_TaskContext : DbContext
    {
        public Student_TaskContext(DbContextOptions<Student_TaskContext> options)
           : base(options)
        { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Task> Tasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           

            modelBuilder.Entity<Task>()
               .HasMany(t => t.Student)      
               .WithOne(s => s.Task)         
               .HasForeignKey(s => s.TaskId)   
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Student>().HasData(
    new Student
    {
        StudentId = 7,
        Name = "Ahmad",
        Password = "123",
        IsAdmin = true,
        TaskId = 7
    },
    new Student
    {
        StudentId = 8,
        Name = "Sara",
        Password = "123",
        IsAdmin = false,
        TaskId = 8
    },
    new Student
    {
        StudentId = 9,
        Name = "Khaled",
        Password = "123",
        IsAdmin = false,
        TaskId = 9
    },
    new Student
    {
        StudentId = 10,
        Name = "Maya",
        Password = "123",
        IsAdmin = false,
        TaskId = 11
    }
);
            modelBuilder.Entity<Task>().HasData(
              new Task { TaskId = 7, title = "Math Homework", Description = "Solve equations" },
              new Task { TaskId = 8, title = "Science Report", Description = "Write about plants" },
              new Task { TaskId = 9, title = "English Reading", Description = "Read chapter 3" },
              new Task { TaskId = 10, title = "Computer", Description = "Simple C# program" },
              
                new Task { TaskId = 11, title = "study", Description = "quiz math" });



        }
    }
}

    

