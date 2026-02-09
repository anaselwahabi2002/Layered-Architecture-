using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;

namespace LayeredArchitecture.Application.Queries.Grade
{
    public class GetAllGradesQuery : IRequest<IEnumerable<GradeVM>>
    {
    }
}
