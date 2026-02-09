using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Application.Queries.Grade;
using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;

namespace LayeredArchitecture.Application.Handlers.Grade
{
    public class GetAllGradesQueryHandler
        : IRequestHandler<GetAllGradesQuery, IEnumerable<GradeVM>>
    {
        private readonly IGradeRepository _repository;

        public GetAllGradesQueryHandler(IGradeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<GradeVM>> Handle(GetAllGradesQuery request, CancellationToken ct)
        {
            var grades = await _repository.GetAllAsync();

            return grades.Select(g => new GradeVM
            {
                GradeId = g.GradeId,
                GradeName = g.GradeName
            });
        }
    }
}
