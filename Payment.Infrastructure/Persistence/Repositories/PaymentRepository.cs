using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Common.Interfaces.Persistence;
using Payment.Domain;

namespace Payment.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _db;

    public PaymentRepository(PaymentDbContext db)
    {
        _db = db;
    }

    public Task<PaymentRequest?> GetByTopUpIdAsync(Guid topUpId, CancellationToken cancellationToken = default)
    {
        return _db.PaymentRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TopUpId == topUpId, cancellationToken);
    }

    public void Add(PaymentRequest paymentRequest)
    {
        _db.PaymentRequests.Add(paymentRequest);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public Task<ProviderCallbackLog?> GetCallbackLogByEventIdAsync(
        string providerEventId,
        CancellationToken cancellationToken = default)
    {
        return _db.ProviderCallbackLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProviderEventId == providerEventId, cancellationToken);
    }

    public Task<PaymentRequest?> GetForCallbackAsync(
        Guid? paymentRequestId,
        string? providerReference,
        CancellationToken cancellationToken = default)
    {
        if (paymentRequestId.HasValue && paymentRequestId.Value != Guid.Empty)
            return _db.PaymentRequests
                .FirstOrDefaultAsync(x => x.Id == paymentRequestId.Value, cancellationToken);

        return _db.PaymentRequests
            .FirstOrDefaultAsync(x => x.ProviderReference == providerReference, cancellationToken);
    }

    public void AddCallbackLog(ProviderCallbackLog callbackLog)
    {
        _db.ProviderCallbackLogs.Add(callbackLog);
    }

    public async Task<bool> TrySaveCallbackAsync(string providerEventId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex is not DbUpdateConcurrencyException && IsUniqueConstraintViolation(ex))
        {
            _db.ChangeTracker.Clear();

            // Confirm the duplicate was actually this ProviderEventId before reporting AlreadyProcessed
            var exists = await _db.ProviderCallbackLogs
                .AsNoTracking()
                .AnyAsync(x => x.ProviderEventId == providerEventId, cancellationToken);

            if (exists)
                return false;

            throw;
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        for (var current = ex.InnerException; current is not null; current = current.InnerException)
            if (current is SqlException sqlEx && sqlEx.Number is 2601 or 2627)
                return true;

        return false;
    }
}