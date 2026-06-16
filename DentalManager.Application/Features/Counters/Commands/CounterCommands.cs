using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Counters.DTOs;
using DentalManager.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Counters.Commands;

public static class CounterCommands
{
    // ===== Validators =====
    public class CreateOrUpdateCounterValidator : AbstractValidator<CreateOrUpdateCounterCommand>
    {
        public CreateOrUpdateCounterValidator()
        {
            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Le type est obligatoire")
                .MaximumLength(20).WithMessage("Le type ne peut pas dépasser 20 caractères");

            RuleFor(x => x.Prefix)
                .NotEmpty().WithMessage("Le préfixe est obligatoire")
                .MaximumLength(10).WithMessage("Le préfixe ne peut pas dépasser 10 caractères");

            RuleFor(x => x.Padding)
                .InclusiveBetween(1, 10).WithMessage("Le padding doit être entre 1 et 10");
        }
    }

    // ===== Create/Update Handler =====
    public class CreateOrUpdateCounterHandler : IRequestHandler<CreateOrUpdateCounterCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public CreateOrUpdateCounterHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<Guid>> Handle(CreateOrUpdateCounterCommand request, CancellationToken ct)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(x => x.Type == request.Type, ct);

            if (counter == null)
            {
                counter = new Counter
                {
                    Type = request.Type,
                    Prefix = request.Prefix,
                    CurrentValue = 0,
                    Padding = request.Padding,
                    ResetAnnually = request.ResetAnnually,
                    Year = DateTime.Now.Year
                };
                _context.Counters.Add(counter);
            }
            else
            {
                counter.Prefix = request.Prefix;
                counter.Padding = request.Padding;
                counter.ResetAnnually = request.ResetAnnually;
            }

            await _context.SaveChangesAsync(ct);

            return Result<Guid>.Success(counter.Id);
        }
    }

    // ===== Increment Handler =====
    public class IncrementCounterHandler : IRequestHandler<IncrementCounterCommand, Result<int>>
    {
        private readonly IApplicationDbContext _context;

        public IncrementCounterHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<int>> Handle(IncrementCounterCommand request, CancellationToken ct)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(x => x.Type == request.Type, ct);

            if (counter == null)
            {
                // Create default counter
                counter = new Counter
                {
                    Type = request.Type,
                    Prefix = request.Type.ToUpper().Substring(0, Math.Min(3, request.Type.Length)),
                    CurrentValue = 1,
                    Padding = 5,
                    ResetAnnually = false,
                    Year = DateTime.Now.Year
                };
                _context.Counters.Add(counter);
            }
            else
            {
                // Check if annual reset needed
                if (counter.ResetAnnually && counter.Year < DateTime.Now.Year)
                {
                    counter.CurrentValue = 1;
                    counter.Year = DateTime.Now.Year;
                }
                else
                {
                    counter.CurrentValue++;
                }
            }

            counter.LastUsedAt = DateTime.Now;
            await _context.SaveChangesAsync(ct);

            return Result<int>.Success(counter.CurrentValue);
        }
    }

    // ===== Reset Handler =====
    public class ResetCounterHandler : IRequestHandler<ResetCounterCommand, Result<bool>>
    {
        private readonly IApplicationDbContext _context;

        public ResetCounterHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(ResetCounterCommand request, CancellationToken ct)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(x => x.Type == request.Type, ct);

            if (counter == null)
                return Result<bool>.Failure("Compteur introuvable");

            counter.CurrentValue = 0;
            counter.Year = request.Year;

            await _context.SaveChangesAsync(ct);

            return Result<bool>.Success(true);
        }
    }
}
