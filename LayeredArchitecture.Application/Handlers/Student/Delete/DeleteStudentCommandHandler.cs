using LayeredArchitecture.Application.Commands.Delete.Student;
using LayeredArchitecture.Application.Interfaces;
using MediatR;

namespace LayeredArchitecture.Application.Handlers.Students
{
    public class DeleteStudentCommandHandler
        : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IStudentRepository _repository;

        public DeleteStudentCommandHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken ct)
        {
            var student = await _repository.GetByIdAsync(request.StudentId);

            if (student == null)
                return false;

            await _repository.RemoveAsync(student);
            return true;
        }
    }
}

