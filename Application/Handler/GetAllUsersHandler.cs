using CQRSWithMediatR.Application.Query;
using CQRSWithMediatR.Domain.Entities;
using CQRSWithMediatR.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRSWithMediatR.Application.Handler
{
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<User>>
    {
        private readonly AppDbContext _context;
        public GetAllUsersHandler(AppDbContext context) => _context = context;

        public async Task<List<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.ToListAsync(cancellationToken);
        }
    }
}
