using MediatR;
using StudentApiDemo.Data;
using StudentApiDemo.Models;
using Microsoft.EntityFrameworkCore;


namespace StudentApiDemo.Application.Queries.GetStudents
{
    public class GetStudentsHandler : IRequestHandler<GetStudentsQuery, IEnumerable<Student>>
    {
        private readonly AppDbContext _db;
        public GetStudentsHandler(AppDbContext db) => _db = db;
        public async Task<IEnumerable<Student>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _db.Students.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
