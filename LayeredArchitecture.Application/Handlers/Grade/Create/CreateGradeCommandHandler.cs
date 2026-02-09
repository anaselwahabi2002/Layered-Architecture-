using LayeredArchitecture.Application.Commands.Grade;
using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;


namespace LayeredArchitecture.Application.Handlers
{
    public class CreateGradeCommandHandler
        : IRequestHandler<CreateGradeCommand, GradeVM>
    {
        private readonly IGradeRepository _repository;

        public CreateGradeCommandHandler(IGradeRepository repository)
        {
            _repository = repository;
        }

        public async Task<GradeVM> Handle(CreateGradeCommand request, CancellationToken ct)
        {
            var grade = new LayeredArchitecture.Domain.Models.Grade
            {
                GradeName = request.GradeName
            };

            await _repository.AddAsync(grade);

            return new GradeVM
            {
                GradeId = grade.GradeId,
                GradeName = request.GradeName
            };
        }
    }
}
