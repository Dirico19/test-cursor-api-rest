using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery(Guid CurrentUserId) : IRequest<Result<IReadOnlyList<UserDto>>>;

public sealed class GetUsersQueryHandler(
    IUserRepository userRepository) : IRequestHandler<GetUsersQuery, Result<IReadOnlyList<UserDto>>>
{
    public async Task<Result<IReadOnlyList<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllExceptAsync(request.CurrentUserId, cancellationToken);

        var userDtos = users.Select(user => new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Roles = user.UserRoles.Select(userRole => userRole.Role.Code).ToList()
        })
        .ToList();

        return Result.Success<IReadOnlyList<UserDto>>(userDtos);
    }
}
