using System.ComponentModel.DataAnnotations;


namespace LayeredArchitecture.Application.ViewModels.Student.Create
{
    public class CreateStudentVM
    {
        [Required]
        [Length(5, 50)]
        public string Name { get; set; }

        public int GradeId { get; set; }
    }
}
