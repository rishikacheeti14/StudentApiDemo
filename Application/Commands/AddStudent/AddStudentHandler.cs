using MediatR;
using StudentApiDemo.Data;
using StudentApiDemo.Models;

namespace StudentApiDemo.Application.Commands.AddStudent
{
    public class AddStudentHandler : IRequestHandler<AddStudentCommand, int>
    {
        private readonly AppDbContext _db;
        public AddStudentHandler(AppDbContext db) => _db = db;
        public async Task<int> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Name = request.Name,
                Age = request.Age,
                Dept = request.Dept
            };
            _db.Students.Add(student);
            await _db.SaveChangesAsync(cancellationToken);
            return student.Id;
        }
    }
}
