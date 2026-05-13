using CQRSWithMediatR.Domain.Entities;
using MediatR;

namespace CQRSWithMediatR.Application.Query
{
    public record GetAllUsersQuery() : IRequest<List<User>>;

}
