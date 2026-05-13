using CQRSWithMediatR.Application.Command;
using CQRSWithMediatR.Domain.Entities;
using CQRSWithMediatR.Infrastructure.Data;
using MediatR;

namespace CQRSWithMediatR.Application.Handler
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
    {
        private readonly AppDbContext _context;
        public CreateUserHandler(AppDbContext context) => _context = context;

        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new User { Username = request.Username, Email = request.Email };
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
    }
}
