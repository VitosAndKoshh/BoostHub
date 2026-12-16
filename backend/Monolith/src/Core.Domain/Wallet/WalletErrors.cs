using Core.Abstractions.Errors;

namespace Core.Domain.Wallet;

public static class WalletErrors
{
    public static Error InvalidAccountId =>
        new (WalletCodes.InvalidAccountId, ErrorType.Validation, "The account ID is invalid");
    
    public static Error InvalidWalletId =>
        new (WalletCodes.InvalidWalletId, ErrorType.Validation, "The wallet ID is invalid");
    
    public static Error TransactionNotFound =>
        new (WalletCodes.TransactionNotFound, ErrorType.NotFound, "The transaction was not found");
    
    public static Error InvalidTransactionStatus =>
        new (WalletCodes.InvalidTransactionStatus, ErrorType.Validation, "The transaction status is invalid");
    
    public static Error NegativeBalance =>
        new (WalletCodes.NegativeBalance, ErrorType.Conflict, "The balance cannot be negative");

    public static Error InvalidAmount =>
        new (WalletCodes.InvalidAmount, ErrorType.Validation, "The wallet amount must be greater than zero");

    public static Error InsufficientFunds =>
        new (WalletCodes.InsufficientFunds, ErrorType.Conflict, "The wallet has insufficient funds");

    public static Error BalanceOverflow =>
        new (WalletCodes.BalanceOverflow, ErrorType.Conflict, "The wallet balance exceeds the allowed limit");
    
    public static Error NotFound =>
        new (WalletCodes.NotFound, ErrorType.NotFound, "The wallet was not found");
}
