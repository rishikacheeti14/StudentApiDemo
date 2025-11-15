using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentApiDemo.Application.Commands.AddStudent;
using StudentApiDemo.Application.Commands.DeleteStudent;
using StudentApiDemo.Application.Commands.UpdateStudent;
using StudentApiDemo.Application.Queries.GetStudents;

namespace StudentApiDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Add(AddStudentCommand cmd)
        {
            var id = await _mediator.Send(cmd);
            return Ok(new { StudentId = id });
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateStudentCommand cmd)
        {
            var ok = await _mediator.Send(cmd);
            if (!ok) return NotFound();
            return Ok("Updated");
        }
       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _mediator.Send(new DeleteStudentCommand(id));
            if (!ok) return NotFound();
            return Ok("Deleted");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _mediator.Send(new GetStudentsQuery());
            return Ok(list);
        }
    }
}
