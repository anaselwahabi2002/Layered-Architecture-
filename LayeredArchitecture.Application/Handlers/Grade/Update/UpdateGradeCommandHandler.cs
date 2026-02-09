using LayeredArchitecture.Application.Commands.Update.Grade;
using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;

namespace LayeredArchitecture.Application.Handlers
{
    public class UpdateGradeCommandHandler
        : IRequestHandler<UpdateGradeCommand,GradeVM>
    {
        private readonly IGradeRepository _repository;

        public UpdateGradeCommandHandler(IGradeRepository repository)
        {
            _repository = repository;
        }

        public async Task<GradeVM> Handle(UpdateGradeCommand request, CancellationToken ct)
        {
            var grade = await _repository.GetByIdAsync(request.GradeId);

            if (grade == null)
                throw new KeyNotFoundException("Grade not found");

            grade.GradeName = request.GradeName;          

            await _repository.UpdateAsync(grade);

            return new GradeVM
            {
                GradeId = grade.GradeId,
                GradeName = grade.GradeName
            };
        }
    }
}