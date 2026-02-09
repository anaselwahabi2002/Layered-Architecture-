using LayeredArchitecture.Application.Commands;
using LayeredArchitecture.Application.Commands.Delete.Student;
using LayeredArchitecture.Application.Commands.Update.Student;
using LayeredArchitecture.Application.Queries.Student;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

namespace LayeredArchitecture.API.Controllers.Student
{
    [ApiController]
    [Route("api/student")]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StudentVM>> Update(int id, UpdateStudentCommand command)
        {
            command.StudentId = id;   

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentVM>>> GetAll()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteStudentCommand { StudentId = id });

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
