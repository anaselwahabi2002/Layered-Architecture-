using LayeredArchitecture.Application.Commands.Update.Student;
using LayeredArchitecture.Application.Interfaces;
using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

namespace LayeredArchitecture.Application.Handlers.Students
{
    public class UpdateStudentCommandHandler
        : IRequestHandler<UpdateStudentCommand, StudentVM>
    {
        private readonly IStudentRepository _repository;

        public UpdateStudentCommandHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<StudentVM> Handle(UpdateStudentCommand request, CancellationToken ct)
        {
            var student = await _repository.GetByIdAsync(request.StudentId);

            if (student == null)
                throw new KeyNotFoundException("Student not found");

            student.StudentName = request.StudentName;
            student.GradeId = request.GradeId;

            await _repository.UpdateAsync(student);

            return new StudentVM
            {
                StudentId = student.StudentId,
                StudentName = student.StudentName,
                GradeId = student.GradeId
            };
        }
    }
}
