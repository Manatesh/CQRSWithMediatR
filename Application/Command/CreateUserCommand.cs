using MediatR;

namespace CQRSWithMediatR.Application.Command
{
    public record CreateUserCommand(string Username, string Email) : IRequest<int>;
}
