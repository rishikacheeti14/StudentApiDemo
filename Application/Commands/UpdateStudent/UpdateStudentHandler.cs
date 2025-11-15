using MediatR;
using StudentApiDemo.Data;
using Microsoft.EntityFrameworkCore;


namespace StudentApiDemo.Application.Commands.UpdateStudent
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, bool>
    {
        private readonly AppDbContext _db;
        public UpdateStudentHandler(AppDbContext db) => _db = db;
        public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _db.Students.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (student == null) return false;
            student.Name = request.Name;
            student.Age = request.Age;
            student.Dept = request.Dept;
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
