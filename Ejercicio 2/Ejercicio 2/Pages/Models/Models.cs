namespace Ejercicio_2.Pages.Models
{
    public class Student
    {
        public int ID { get; set; }
        public string LastName { get; set; }
        public string FirstMidName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        //https://learn.microsoft.com/es-es/ef/core/modeling/relationships
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
