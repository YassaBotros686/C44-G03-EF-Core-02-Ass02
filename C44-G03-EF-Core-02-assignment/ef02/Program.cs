using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ITI_CodeFirstApp
{
    // ----------------- Models -----------------
    public class Student
    {        
        [Key]
        public int ID { get; set; }
        public string FName { get; set; } = string.Empty;
        public string LName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
    }

    public class Department
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime HiringDate { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }

    public class Course
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }

        public int TopicId { get; set; }
        public Topic Topic { get; set; } = null!;

        public ICollection<Stud_Course> Stud_Courses { get; set; } = new List<Stud_Course>();
        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
    }

    public class Topic
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

    public class Instructor
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public decimal Bouns { get; set; }
        public decimal HourRate { get; set; }
        public string Adress { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
    }

    public class Stud_Course
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public string Grade { get; set; } = string.Empty;
    }

    public class Course_Inst
    {
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public string Evaluate { get; set; } = string.Empty;
    }

    // ----------------- DbContext -----------------
    public class ITIDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Topic> Topics { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Instructor> Instructors { get; set; } = null!;
        public DbSet<Stud_Course> Stud_Courses { get; set; } = null!;
        public DbSet<Course_Inst> Course_Insts { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ITI_CodeFirstDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Many-to-Many keys
            modelBuilder.Entity<Stud_Course>().HasKey(sc => new { sc.StudentId, sc.CourseId });
            modelBuilder.Entity<Course_Inst>().HasKey(ci => new { ci.InstructorId, ci.CourseId });

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { ID = 1, Name = "IT", HiringDate = DateTime.Now },
                new Department { ID = 2, Name = "CS", HiringDate = DateTime.Now }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { ID = 1, FName = "Ahmed", LName = "Ali", Age = 22, Address = "Cairo", DepartmentId = 1 },
                new Student { ID = 2, FName = "Sara", LName = "Mohamed", Age = 21, Address = "Alex", DepartmentId = 2 }
            );

            modelBuilder.Entity<Topic>().HasData(
                new Topic { ID = 1, Name = "Programming" },
                new Topic { ID = 2, Name = "Databases" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Name = "C# Basics", Description = "Learn C# from scratch", Duration = 30, TopicId = 1 },
                new Course { ID = 2, Name = "SQL Server", Description = "Database basics", Duration = 20, TopicId = 2 }
            );

            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { ID = 1, Name = "Dr. Ali", Salary = 10000, Bouns = 1000, HourRate = 100, Adress = "Cairo", DepartmentId = 1 },
                new Instructor { ID = 2, Name = "Dr. Sara", Salary = 9000, Bouns = 800, HourRate = 90, Adress = "Alex", DepartmentId = 2 }
            );

            modelBuilder.Entity<Stud_Course>().HasData(
                new Stud_Course { StudentId = 1, CourseId = 1, Grade = "A" },
                new Stud_Course { StudentId = 2, CourseId = 2, Grade = "B" }
            );

            modelBuilder.Entity<Course_Inst>().HasData(
                new Course_Inst { InstructorId = 1, CourseId = 1, Evaluate = "Excellent" },
                new Course_Inst { InstructorId = 2, CourseId = 2, Evaluate = "Good" }
            );
        }
    }

    // ----------------- Program -----------------
    class Program
    {
        static void Main()
        {
            using var context = new ITIDbContext();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            Console.WriteLine("Students:");
            foreach (var s in context.Students.Include(st => st.Department))
                Console.WriteLine($"{s.ID}: {s.FName} {s.LName}, Dept: {s.Department.Name}, Age {s.Age}");

            Console.WriteLine("\nCourses:");
            foreach (var c in context.Courses.Include(c => c.Topic))
                Console.WriteLine($"{c.ID}: {c.Name} - {c.Description}, Topic: {c.Topic.Name}, Duration: {c.Duration} days");

            Console.WriteLine("\nInstructors:");
            foreach (var i in context.Instructors.Include(ins => ins.Department))
                Console.WriteLine($"{i.ID}: {i.Name}, Dept: {i.Department.Name}, Salary: {i.Salary}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
