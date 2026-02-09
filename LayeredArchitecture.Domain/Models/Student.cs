using System.ComponentModel.DataAnnotations;

namespace LayeredArchitecture.Domain.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int GradeId { get; set; }
        public Grade Grade { get; set; }
    }
}
