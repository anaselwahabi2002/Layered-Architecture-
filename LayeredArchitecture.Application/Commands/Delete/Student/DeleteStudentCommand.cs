using MediatR;


namespace LayeredArchitecture.Application.Commands.Delete.Student
{
    public class DeleteStudentCommand : IRequest<bool>
    {
        public int StudentId { get; set; }
    }
}
