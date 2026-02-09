using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;


namespace LayeredArchitecture.Application.Queries.Student
{
    public class GetAllStudentsQuery : IRequest<IEnumerable<StudentVM>>
    {
    }
}
