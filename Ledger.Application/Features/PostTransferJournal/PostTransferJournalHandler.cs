using Ledger.Application.Common.Interfaces.Persistence;
using Ledger.Domain;
using MediatR;

namespace Ledger.Application.Features.PostTransferJournal;

public sealed class PostTransferJournalHandler : IRequestHandler<PostTransferJournalCommand>
{
    private readonly ILedgerRepository _ledgerRepository;

    public PostTransferJournalHandler(ILedgerRepository ledgerRepository)
    {
        _ledgerRepository = ledgerRepository;
    }

    public async Task Handle(PostTransferJournalCommand request, CancellationToken cancellationToken)
    {
        if (await _ledgerRepository.JournalEntryExistsAsync(ReferenceType.Transfer, request.TransferId,
                cancellationToken))
            return;

        var fromWallet =
            await _ledgerRepository.GetWalletAccountAsync(request.FromWalletId, request.Currency, cancellationToken);
        if (fromWallet is null)
        {
            fromWallet = LedgerAccount.CreateWalletAccount(request.FromWalletId, request.Currency);
            _ledgerRepository.AddAccount(fromWallet);
        }

        var toWallet =
            await _ledgerRepository.GetWalletAccountAsync(request.ToWalletId, request.Currency, cancellationToken);
        if (toWallet is null)
        {
            toWallet = LedgerAccount.CreateWalletAccount(request.ToWalletId, request.Currency);
            _ledgerRepository.AddAccount(toWallet);
        }

        if (request.FromWalletId == request.ToWalletId)
            throw new InvalidOperationException("From wallet and to wallet can not be same");

        var lineItems = new List<JournalLineDraft>()
        {
            new(fromWallet.Id, request.AmountMinor, request.Currency, EntryDirection.Debit),
            new(toWallet.Id, request.AmountMinor, request.Currency, EntryDirection.Credit)
        };
        var journalEntry = JournalEntry.Create(ReferenceType.Transfer, request.TransferId,
            request.CorrelationId ?? request.EventId,
            $"Transfer {request.TransferId} from wallet {request.FromWalletId} to wallet {request.ToWalletId}",
            lineItems);
        _ledgerRepository.AddJournalEntry(journalEntry);
        await _ledgerRepository.SaveChangesAsync(cancellationToken);
    }
}