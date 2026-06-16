using DentalManager.Application.Common.Interfaces;
using DentalManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Infrastructure.Services;

public class CounterService : ICounterService
{
    private readonly IApplicationDbContext _context;

    public CounterService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetNextNumberAsync(string counterType, CancellationToken ct = default)
    {
        var counter = await _context.Counters
            .FirstOrDefaultAsync(x => x.Type == counterType, ct);

        if (counter == null)
        {
            // Create default counter with auto-generated prefix
            var prefix = counterType.ToUpper().Length >= 3
                ? counterType.ToUpper().Substring(0, 3)
                : counterType.ToUpper().PadRight(3, '-');

            counter = new Counter
            {
                Type = counterType,
                Prefix = prefix,
                CurrentValue = 1,
                Padding = 5,
                ResetAnnually = false,
                Year = DateTime.Now.Year
            };
            _context.Counters.Add(counter);
        }
        else
        {
            // Check if annual reset is needed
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

        return counter.Prefix + "-" + counter.CurrentValue.ToString().PadLeft(counter.Padding, '0');
    }

    public Task<string> GetFormattedNumberAsync(string counterType, string prefix, int currentValue, int padding = 5)
    {
        var formatted = prefix + "-" + currentValue.ToString().PadLeft(padding, '0');
        return Task.FromResult(formatted);
    }
}
