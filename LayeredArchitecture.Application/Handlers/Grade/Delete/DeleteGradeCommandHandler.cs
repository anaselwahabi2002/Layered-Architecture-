using LayeredArchitecture.Application.Commands;
using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Domain.Models;
using MediatR;

namespace LayeredArchitecture.Application.Handlers
{
    public class DeleteGradeCommandHandler
        : IRequestHandler<DeleteGradeCommand, bool>
    {
        private readonly IGradeRepository _repository;

        public DeleteGradeCommandHandler(IGradeRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteGradeCommand request, CancellationToken ct)
        {
            var grade = await _repository.GetByIdAsync(request.GradeId);

            if (grade == null)
                return false;

            await _repository.RemoveAsync(grade);
            return true;
        }
    }
}
