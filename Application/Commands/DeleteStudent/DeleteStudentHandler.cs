using MediatR;
using StudentApiDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace StudentApiDemo.Application.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly AppDbContext _db;
        public DeleteStudentHandler(AppDbContext db) => _db = db;
        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _db.Students.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (student == null) return false;
            _db.Students.Remove(student);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
