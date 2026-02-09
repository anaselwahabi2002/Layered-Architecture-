using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;


namespace LayeredArchitecture.Application.Commands
{
    public class CreateStudentCommand : IRequest<StudentVM>
    {
        public string StudentName { get; set; }
        public int GradeId { get; set; }
    }
}
