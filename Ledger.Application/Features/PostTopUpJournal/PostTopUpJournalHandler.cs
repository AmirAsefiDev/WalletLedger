using Ledger.Application.Common.Interfaces.Persistence;
using Ledger.Domain;
using MediatR;

namespace Ledger.Application.Features.PostTopUpJournal;

public sealed class PostTopUpJournalHandler : IRequestHandler<PostTopUpJournalCommand>
{
    private readonly ILedgerRepository _ledgerRepository;

    public PostTopUpJournalHandler(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task Handle(PostTopUpJournalCommand request, CancellationToken cancellationToken)
    {
        if (await _ledgerRepository.JournalEntryExistsAsync(ReferenceType.TopUp, request.TopUpId, cancellationToken))
            return;
        var bankAccount =
            await _ledgerRepository.GetByCodeAsync("ASSET_BANK_MAIN", request.Currency, cancellationToken);
        if (bankAccount is null)
            throw new InvalidOperationException($"Bank account not found by Currency:{request.Currency}");
        var userWallet =
            await _ledgerRepository.GetWalletAccountAsync(request.WalletId, request.Currency, cancellationToken);
        if (userWallet is null)
        {
            userWallet = LedgerAccount.CreateWalletAccount(request.WalletId, request.Currency);
            _ledgerRepository.AddAccount(userWallet);
        }

        var lineItems = new List<JournalLineDraft>()
        {
            new(bankAccount.Id, request.AmountMinor, request.Currency, EntryDirection.Debit),
            new(userWallet.Id, request.AmountMinor, request.Currency, EntryDirection.Credit)
        };
        var journalEntry = JournalEntry.Create(ReferenceType.TopUp, request.TopUpId,
            request.CorrelationId ?? request.EventId, $"TopUp {request.TopUpId} for wallet {request.WalletId}",
            lineItems);
        _ledgerRepository.AddJournalEntry(journalEntry);
        await _ledgerRepository.SaveChangesAsync(cancellationToken);
    }
}