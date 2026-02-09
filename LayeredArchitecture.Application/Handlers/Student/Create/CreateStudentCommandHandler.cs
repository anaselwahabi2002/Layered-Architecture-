using MediatR;
using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Application.Commands;
using LayeredArchitecture.Application.ViewModels.Student.Create;
using LayeredArchitecture.Domain.Models;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

namespace LayeredArchitecture.Application.Handlers
{
    public class CreateStudentCommandHandler
        : IRequestHandler<CreateStudentCommand,StudentVM>
    {
        private readonly IStudentRepository _studentRepository;

        public CreateStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentVM> Handle(CreateStudentCommand request, CancellationToken ct)
        {
            var student = new Student
            {
                StudentName = request.StudentName,
                GradeId = request.GradeId
            };

            await _studentRepository.AddAsync(student);
            return new StudentVM
            {
                StudentId = student.StudentId,
                StudentName = request.StudentName,
                GradeId = request.GradeId
            };
        }
    }
}
