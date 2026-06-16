using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Users.DTOs;

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt
);

public record UserDetailDto(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateUserCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role
) : IRequest<Result<Guid>>;

public record UpdateUserCommand(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    bool IsActive
) : IRequest<Result<Guid>>;

public record ChangePasswordCommand(
    Guid Id,
    string CurrentPassword,
    string NewPassword
) : IRequest<Result<bool>>;

public record ResetPasswordCommand(
    Guid Id,
    string NewPassword
) : IRequest<Result<bool>>;

public record DeleteUserCommand(Guid Id) : IRequest<Result<bool>>;

public record LoginCommand(
    string Username,
    string Password
) : IRequest<Result<LoginResultDto>>;

public record LoginResultDto(
    string Token,
    UserDto User,
    DateTime ExpiresAt
);

// Queries
public record GetUserByIdQuery(Guid Id) : IRequest<Result<UserDetailDto>>;
public record GetUsersWithPaginationQuery(string? SearchTerm, string? Role, bool? IsActive, int Page, int PageSize) : IRequest<PagedResult<UserDto>>;
public record GetCurrentUserQuery : IRequest<Result<UserDto>>;
