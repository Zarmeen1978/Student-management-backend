namespace StudentManagement.API.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }

        // Relationships
        public List<CourseAssignment>? CourseAssignments { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }

        public List<CourseAssignment>? CourseAssignments { get; set; }
    }

    public class CourseAssignment
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public string Grade { get; set; } = string.Empty;
    }
}
