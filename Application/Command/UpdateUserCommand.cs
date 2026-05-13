using MediatR;

namespace CQRSWithMediatR.Application.Command
{
    public record UpdateUserCommand(int Id, string Username, string Email) : IRequest<bool>;

}