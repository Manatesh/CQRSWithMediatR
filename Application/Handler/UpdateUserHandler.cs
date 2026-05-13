using CQRSWithMediatR.Application.Command;
using CQRSWithMediatR.Infrastructure.Data;
using MediatR;

namespace CQRSWithMediatR.Application.Handler
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly AppDbContext _context;
        public UpdateUserHandler(AppDbContext context) => _context = context;

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, cancellationToken);
            if (user == null) return false;

            user.Username = request.Username;
            user.Email = request.Email;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
