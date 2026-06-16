using DentalManager.Application.Common.Interfaces;
using DentalManager.Application.Common.Models;
using DentalManager.Application.Features.Treasury.Movements.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DentalManager.Application.Features.Treasury.Movements.Queries;

public static class TreasuryQueries
{
    // ===== Get By Id =====
    public class GetCashMovementByIdHandler : IRequestHandler<GetCashMovementByIdQuery, Result<CashMovementDetailDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetCashMovementByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<CashMovementDetailDto>> Handle(GetCashMovementByIdQuery request, CancellationToken ct)
        {
            var movement = await _context.CashMovements
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

            if (movement == null)
                return Result<CashMovementDetailDto>.Failure("Mouvement introuvable");

            var dto = new CashMovementDetailDto(
                movement.Id,
                movement.MovementNumber,
                movement.Date,
                movement.MovementType.ToString(),
                movement.Category,
                movement.Amount,
                movement.PaymentMethod.ToString(),
                movement.Reference,
                movement.Description,
                movement.IsReconciled,
                movement.ReconciledAt,
                null, // BankStatementLineId - not implemented yet
                movement.CreatedAt,
                movement.CreatedBy.ToString()
            );

            return Result<CashMovementDetailDto>.Success(dto);
        }
    }

    // ===== Get With Pagination =====
    public class GetCashMovementsWithPaginationHandler : IRequestHandler<GetCashMovementsWithPaginationQuery, PagedResult<CashMovementDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetCashMovementsWithPaginationHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<CashMovementDto>> Handle(GetCashMovementsWithPaginationQuery request, CancellationToken ct)
        {
            var query = _context.CashMovements
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Type))
                query = query.Where(x => x.MovementType.ToString() == request.Type);

            if (!string.IsNullOrWhiteSpace(request.Category))
                query = query.Where(x => x.Category == request.Category);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.Date >= request.FromDate);

            if (request.ToDate.HasValue)
                query = query.Where(x => x.Date <= request.ToDate);

            if (request.IsReconciled.HasValue)
                query = query.Where(x => x.IsReconciled == request.IsReconciled);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var dtos = items.Select(x => new CashMovementDto(
                x.Id,
                x.MovementNumber,
                x.Date,
                x.MovementType.ToString(),
                x.Category,
                x.Amount,
                x.PaymentMethod.ToString(),
                x.Reference,
                x.Description,
                x.IsReconciled,
                x.ReconciledAt,
                x.PaymentId,
                x.Payment?.PaymentNumber,
                x.CreatedAt
            )).ToList();

            return new PagedResult<CashMovementDto>(dtos, totalCount, request.Page, request.PageSize);
        }
    }

    // ===== Daily Cash Report =====
    public class GetDailyCashReportHandler : IRequestHandler<GetDailyCashReportQuery, DailyCashReportDto>
    {
        private readonly IApplicationDbContext _context;

        public GetDailyCashReportHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DailyCashReportDto> Handle(GetDailyCashReportQuery request, CancellationToken ct)
        {
            var dayStart = request.Date.Date;
            var dayEnd = dayStart.AddDays(1);

            var movements = await _context.CashMovements
                .Where(x => !x.IsDeleted && x.Date >= dayStart && x.Date < dayEnd)
                .OrderBy(x => x.Date)
                .ToListAsync(ct);

            // Get previous day closing balance
            var previousDayEnd = dayStart;
            var previousMovements = await _context.CashMovements
                .Where(x => !x.IsDeleted && x.Date < dayStart)
                .ToListAsync(ct);

            var openingBalance = previousMovements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Income)
                .Sum(x => x.Amount) -
                previousMovements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense)
                .Sum(x => x.Amount);

            var totalIncome = movements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Income)
                .Sum(x => x.Amount);

            var totalExpense = movements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense)
                .Sum(x => x.Amount);

            var closingBalance = openingBalance + totalIncome - totalExpense;

            var movementDtos = movements.Select(x => new CashMovementDto(
                x.Id, x.MovementNumber, x.Date, x.MovementType.ToString(),
                x.Category, x.Amount, x.PaymentMethod.ToString(),
                x.Reference, x.Description, x.IsReconciled, x.ReconciledAt,
                x.PaymentId, null, x.CreatedAt
            )).ToList();

            return new DailyCashReportDto(
                request.Date,
                openingBalance,
                closingBalance,
                totalIncome,
                totalExpense,
                movementDtos,
                new List<CashCountDto>(), // Cash counts - not implemented yet
                0 // Difference
            );
        }
    }

    // ===== Treasury Summary =====
    public class GetTreasurySummaryHandler : IRequestHandler<GetTreasurySummaryQuery, TreasurySummaryDto>
    {
        private readonly IApplicationDbContext _context;

        public GetTreasurySummaryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TreasurySummaryDto> Handle(GetTreasurySummaryQuery request, CancellationToken ct)
        {
            var now = DateTime.Now;
            var today = now.Date;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var allMovements = await _context.CashMovements
                .Where(x => !x.IsDeleted)
                .ToListAsync(ct);

            var cashOnHand = allMovements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Income)
                .Sum(x => x.Amount) -
                allMovements
                .Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense)
                .Sum(x => x.Amount);

            var todayMovements = allMovements.Where(x => x.Date.Date == today).ToList();
            var weekMovements = allMovements.Where(x => x.Date >= weekStart).ToList();
            var monthMovements = allMovements.Where(x => x.Date >= monthStart).ToList();

            var unreconciled = allMovements.Where(x => !x.IsReconciled).Sum(x => x.Amount);

            return new TreasurySummaryDto(
                cashOnHand,
                todayMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Income).Sum(x => x.Amount),
                todayMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense).Sum(x => x.Amount),
                weekMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Income).Sum(x => x.Amount),
                weekMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense).Sum(x => x.Amount),
                monthMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Income).Sum(x => x.Amount),
                monthMovements.Where(x => x.MovementType == Domain.Entities.CashMovementType.Expense).Sum(x => x.Amount),
                unreconciled,
                0 // Bank balance - not implemented yet
            );
        }
    }

    // ===== Reconciliation Candidates =====
    public class GetReconciliationCandidatesHandler : IRequestHandler<GetReconciliationCandidatesQuery, IReadOnlyList<ReconciliationCandidateDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetReconciliationCandidatesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ReconciliationCandidateDto>> Handle(GetReconciliationCandidatesQuery request, CancellationToken ct)
        {
            var query = _context.CashMovements
                .Where(x => !x.IsDeleted && x.Date >= request.FromDate && x.Date <= request.ToDate);

            if (request.Amount.HasValue)
                query = query.Where(x => x.Amount == request.Amount.Value);

            var movements = await query
                .OrderBy(x => x.Date)
                .ThenBy(x => x.Amount)
                .ToListAsync(ct);

            return movements.Select(x => new ReconciliationCandidateDto(
                x.Id,
                x.MovementNumber,
                x.Date,
                x.Amount,
                x.Reference,
                x.IsReconciled
            )).ToList();
        }
    }
}
