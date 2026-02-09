using LayeredArchitecture.Application.Interfaces;
using LayeredArchitecture.Application.Queries.Student;
using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

namespace LayeredArchitecture.Application.Handlers.Students
{
    public class GetAllStudentsQueryHandler
        : IRequestHandler<GetAllStudentsQuery, IEnumerable<StudentVM>>
    {
        private readonly IStudentRepository _repository;
        private readonly IGradeRepository _gradeRepository;

        public GetAllStudentsQueryHandler(IStudentRepository repository, IGradeRepository gradeRepository)
        {
            _repository = repository;
            _gradeRepository = gradeRepository;
        }

        public async Task<IEnumerable<StudentVM>> Handle(GetAllStudentsQuery request, CancellationToken ct)
        {
            var students = await _repository.GetAllAsync();
            var grades = await _gradeRepository.GetAllAsync();

            return students.Select(s => new StudentVM
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                GradeId = s.GradeId
            });
        }
    }
}
