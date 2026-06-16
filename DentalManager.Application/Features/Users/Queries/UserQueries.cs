using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Users.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Users.Queries;

public static class UserQueries
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetUserByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<UserDetailDto>> Handle(GetUserByIdQuery request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, ct);
            if (user == null || user.IsDeleted)
                return Result<UserDetailDto>.Failure("Utilisateur introuvable");

            var dto = new UserDetailDto(
                user.Id, user.Username, user.Email, user.FirstName, user.LastName,
                user.Role.ToString(), user.IsActive, user.LastLoginAt,
                user.CreatedAt, user.UpdatedAt
            );

            return Result<UserDetailDto>.Success(dto);
        }
    }

    public class GetUsersWithPaginationHandler : IRequestHandler<GetUsersWithPaginationQuery, PagedResult<UserDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetUsersWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<UserDto>> Handle(GetUsersWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.Users.Where(x => !x.IsDeleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Username.ToLower().Contains(search) ||
                    x.Email.ToLower().Contains(search) ||
                    x.FirstName.ToLower().Contains(search) ||
                    x.LastName.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Role))
                query = query.Where(x => x.Role.ToString() == request.Role);

            if (request.IsActive.HasValue)
                query = query.Where(x => x.IsActive == request.IsActive);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.Username)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new UserDto(
                x.Id, x.Username, x.Email, x.FirstName, x.LastName,
                $"{x.FirstName} {x.LastName}", x.Role.ToString(),
                x.IsActive, x.LastLoginAt, x.CreatedAt
            )).ToList();

            return new PagedResult<UserDto>(dtos, total, request.Page, request.PageSize);
        }
    }

    public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public GetCurrentUserHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { _currentUser.UserId }, ct);
            if (user == null || user.IsDeleted)
                return Result<UserDto>.Failure("Utilisateur introuvable");

            var dto = new UserDto(
                user.Id, user.Username, user.Email, user.FirstName, user.LastName,
                $"{user.FirstName} {user.LastName}", user.Role.ToString(),
                user.IsActive, user.LastLoginAt, user.CreatedAt
            );

            return Result<UserDto>.Success(dto);
        }
    }
}
