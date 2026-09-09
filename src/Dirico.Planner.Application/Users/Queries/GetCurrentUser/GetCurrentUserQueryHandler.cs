using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<Result<UserDto>>;

public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetWithRolesAsync(request.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure<UserDto>(ResultCodes.NotFound, "User was not found.");
        }

        return Result.Success(new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Roles = user.UserRoles
                .Select(userRole => userRole.Role.Code)
                .ToList()
        });
    }
}
