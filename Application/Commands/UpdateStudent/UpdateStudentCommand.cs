using MediatR;

namespace StudentApiDemo.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id, string Name, int Age, string Dept) : IRequest<bool>;
}
