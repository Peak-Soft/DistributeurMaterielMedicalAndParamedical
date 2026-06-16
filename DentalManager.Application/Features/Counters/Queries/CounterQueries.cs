using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Counters.DTOs;
using DentalManager.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Counters.Queries;

public static class CounterQueries
{
    // ===== Get By Type =====
    public class GetCounterByTypeHandler : IRequestHandler<GetCounterByTypeQuery, Result<CounterDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetCounterByTypeHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<CounterDto>> Handle(GetCounterByTypeQuery request, CancellationToken ct)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(x => x.Type == request.Type, ct);

            if (counter == null)
                return Result<CounterDto>.Failure("Compteur introuvable");

            var formatted = $"{counter.Prefix}-{counter.Year}-{counter.CurrentValue.ToString().PadLeft(counter.Padding, '0')}";

            var dto = new CounterDto(
                counter.Id,
                counter.Type,
                counter.Prefix,
                counter.CurrentValue,
                counter.Padding,
                counter.ResetAnnually,
                counter.Year,
                formatted,
                counter.LastUsedAt
            );

            return Result<CounterDto>.Success(dto);
        }
    }

    // ===== Get All =====
    public class GetAllCountersHandler : IRequestHandler<GetAllCountersQuery, IReadOnlyList<CounterDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllCountersHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<CounterDto>> Handle(GetAllCountersQuery request, CancellationToken ct)
        {
            var counters = await _context.Counters.ToListAsync(ct);

            return counters.Select(c => new CounterDto(
                c.Id,
                c.Type,
                c.Prefix,
                c.CurrentValue,
                c.Padding,
                c.ResetAnnually,
                c.Year,
                $"{c.Prefix}-{c.Year}-{c.CurrentValue.ToString().PadLeft(c.Padding, '0')}",
                c.LastUsedAt
            )).ToList();
        }
    }

    // ===== Get Next Number =====
    public class GetNextNumberHandler : IRequestHandler<GetNextNumberQuery, Result<string>>
    {
        private readonly IApplicationDbContext _context;

        public GetNextNumberHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<string>> Handle(GetNextNumberQuery request, CancellationToken ct)
        {
            var counter = await _context.Counters
                .FirstOrDefaultAsync(x => x.Type == request.Type, ct);

            if (counter == null)
            {
                // Auto-create counter
                counter = new Counter
                {
                    Type = request.Type,
                    Prefix = request.Type.ToUpper().Substring(0, Math.Min(3, request.Type.Length)),
                    CurrentValue = 1,
                    Padding = 5,
                    ResetAnnually = false,
                    Year = DateTime.Now.Year,
                    LastUsedAt = DateTime.Now
                };
                _context.Counters.Add(counter);
                await _context.SaveChangesAsync(ct);

                var formatted = $"{counter.Prefix}-{counter.Year}-{counter.CurrentValue.ToString().PadLeft(counter.Padding, '0')}";
                return Result<string>.Success(formatted);
            }

            // Check annual reset
            if (counter.ResetAnnually && counter.Year < DateTime.Now.Year)
            {
                counter.CurrentValue = 1;
                counter.Year = DateTime.Now.Year;
            }
            else
            {
                counter.CurrentValue++;
            }

            counter.LastUsedAt = DateTime.Now;
            await _context.SaveChangesAsync(ct);

            var number = $"{counter.Prefix}-{counter.Year}-{counter.CurrentValue.ToString().PadLeft(counter.Padding, '0')}";
            return Result<string>.Success(number);
        }
    }
}
