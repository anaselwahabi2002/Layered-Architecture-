using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

namespace LayeredArchitecture.Application.Commands.Update.Student
{
    public class UpdateStudentCommand : IRequest<StudentVM>
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int GradeId { get; set; }
    }
}
