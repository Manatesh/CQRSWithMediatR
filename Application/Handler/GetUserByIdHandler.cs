using CQRSWithMediatR.Application.Query;
using CQRSWithMediatR.Domain.Entities;
using CQRSWithMediatR.Infrastructure.Data;
using MediatR;

namespace CQRSWithMediatR.Application.Handler
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, User?>
    {
        private readonly AppDbContext _context;
        public GetUserByIdHandler(AppDbContext context) => _context = context;

        public async Task<User?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
        }
    }
}
