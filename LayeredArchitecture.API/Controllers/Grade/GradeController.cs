using LayeredArchitecture.Application.Commands;
using LayeredArchitecture.Application.Commands.Delete.Student;
using LayeredArchitecture.Application.Commands.Grade;
using LayeredArchitecture.Application.Commands.Update.Grade;
using LayeredArchitecture.Application.Queries.Grade;
using LayeredArchitecture.Application.ViewModels.Read;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LayeredArchitecture.API.Controllers.Grade
{
        [ApiController]
        [Route("api/grade")]
        public class GradeController : ControllerBase
        {
            private readonly IMediator _mediator;

            public GradeController(IMediator mediator)
            {
                _mediator = mediator;
            }

            [HttpPost]
            public async Task<IActionResult> Create(CreateGradeCommand command)
            {
                return Ok(await _mediator.Send(command));
            }


            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var result = await _mediator.Send(new DeleteGradeCommand
                {
                    GradeId = id
                });

                return NoContent();
            }


            [HttpPut("{id}")]
            public async Task<ActionResult<GradeVM>> Update(int id, UpdateGradeCommand command)
            {
                command.GradeId = id;   

                var result = await _mediator.Send(command);
                return Ok(result);
            }
            
            [HttpGet]
            public async Task<ActionResult<IEnumerable<GradeVM>>> GetAll()
            {
                var grades = await _mediator.Send(new GetAllGradesQuery());
                return Ok(grades);
            }
        }
}
