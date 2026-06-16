using System.Security.Cryptography;
using System.Text;
using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Users.DTOs;
using DentalManager.Domain.Entities;
using DentalManager.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Users.Commands;

public static class UserCommands
{
    // ===== Validators =====
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Le nom d'utilisateur est obligatoire")
                .MinimumLength(3).WithMessage("Minimum 3 caractères")
                .MaximumLength(50);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("L'email est obligatoire")
                .EmailAddress().WithMessage("Email invalide");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Le mot de passe est obligatoire")
                .MinimumLength(8).WithMessage("Minimum 8 caractères")
                .Matches("[A-Z]").WithMessage("Au moins une majuscule")
                .Matches("[a-z]").WithMessage("Au moins une minuscule")
                .Matches("[0-9]").WithMessage("Au moins un chiffre");

            RuleFor(x => x.Role).IsInEnum().WithMessage("Rôle invalide");
        }
    }

    public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Le nouveau mot de passe est obligatoire")
                .MinimumLength(8).WithMessage("Minimum 8 caractères");
        }
    }

    // ===== Create Handler =====
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CreateUserHandler(IApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken ct)
        {
            var existsUsername = await _context.Users.AnyAsync(x => x.Username == request.Username, ct);
            if (existsUsername) return Result<Guid>.Failure("Nom d'utilisateur déjà utilisé");

            var existsEmail = await _context.Users.AnyAsync(x => x.Email == request.Email, ct);
            if (existsEmail) return Result<Guid>.Failure("Email déjà utilisé");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = (UserRole)Enum.Parse(typeof(UserRole), request.Role),
                IsActive = true,
                TenantId = _currentUser.TenantId ?? Guid.Empty
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(_currentUser.UserId.ToString(), ct);

            return Result<Guid>.Success(user.Id);
        }
    }

    // ===== Update Handler =====
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public UpdateUserHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, ct);
            if (user == null) return Result<Guid>.Failure("Utilisateur introuvable");

            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Role = (UserRole)Enum.Parse(typeof(UserRole), request.Role);
            user.IsActive = request.IsActive;

            await _context.SaveChangesAsync(ct);
            return Result<Guid>.Success(user.Id);
        }
    }

    // ===== Change Password Handler =====
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public ChangePasswordHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(ChangePasswordCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, ct);
            if (user == null) return Result<bool>.Failure("Utilisateur introuvable");

            if (!VerifyPassword(request.CurrentPassword, user.PasswordHash))
                return Result<bool>.Failure("Mot de passe actuel incorrect");

            user.PasswordHash = HashPassword(request.NewPassword);

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
    }

    // ===== Reset Password Handler =====
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public ResetPasswordHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(ResetPasswordCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, ct);
            if (user == null) return Result<bool>.Failure("Utilisateur introuvable");

            user.PasswordHash = HashPassword(request.NewPassword);

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
    }

    // ===== Delete Handler =====
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public DeleteUserHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(DeleteUserCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(new object[] { request.Id }, ct);
            if (user == null) return Result<bool>.Failure("Utilisateur introuvable");

            user.IsDeleted = true;
            user.IsActive = false;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
    }

    // Helper methods
    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}
