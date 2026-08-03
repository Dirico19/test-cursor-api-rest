using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Exceptions;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;

public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetWithRolesAsync(request.UserId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User was not found.");
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Roles = user.UserRoles
                .Select(userRole => userRole.Role.Code)
                .ToList()
        };
    }
}
