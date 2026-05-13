using MediatR;

namespace CQRSWithMediatR.Application.Command
{
    public record DeleteUserCommand(int Id) : IRequest<bool>;

}
