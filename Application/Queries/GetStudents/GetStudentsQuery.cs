using MediatR;
using StudentApiDemo.Models;

namespace StudentApiDemo.Application.Queries.GetStudents
{
    public record GetStudentsQuery() : IRequest<IEnumerable<Student>>;
}
