using CQRSWithMediatR.Domain.Entities;
using MediatR;

namespace CQRSWithMediatR.Application.Query
{
    public record GetUserByIdQuery(int Id) : IRequest<User?>;

}
