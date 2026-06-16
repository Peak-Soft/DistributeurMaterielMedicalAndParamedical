using MediatR;
using DentalManager.Application.Common.Models;

namespace DentalManager.Application.Features.Counters.DTOs;

public record CounterDto(
    Guid Id,
    string Type,
    string Prefix,
    int CurrentValue,
    int Padding,
    bool ResetAnnually,
    int Year,
    string FormattedNumber,
    DateTime? LastUsedAt
);

// Commands
public record CreateOrUpdateCounterCommand(
    string Type,
    string Prefix,
    int Padding,
    bool ResetAnnually
) : IRequest<Result<Guid>>;

public record IncrementCounterCommand(string Type) : IRequest<Result<int>>;

public record ResetCounterCommand(string Type, int Year) : IRequest<Result<bool>>;

// Queries
public record GetCounterByTypeQuery(string Type) : IRequest<Result<CounterDto>>;

public record GetAllCountersQuery : IRequest<IReadOnlyList<CounterDto>>;

public record GetNextNumberQuery(string Type) : IRequest<Result<string>>;
