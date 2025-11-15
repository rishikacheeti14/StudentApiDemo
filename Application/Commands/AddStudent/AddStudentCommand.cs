using MediatR;

namespace StudentApiDemo.Application.Commands.AddStudent
{
    public record AddStudentCommand(string Name, int Age, string Dept) : IRequest<int>;
}
