namespace MiniSupermarket.WinForms;

internal sealed record ProductRow(int ProductId, string Barcode, string ProductName, int CategoryId,
    decimal Price, int StockQuantity)
{
    public string DisplayName => $"{ProductName} · {Barcode}";
}

internal sealed record UserRow(int UserId, string Username, string FullName, string Role, bool IsActive);

internal sealed record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CashierUsername,
    int CustomerId, int TotalItems, decimal FinalAmount, int RewardPoints);

internal sealed record OrderDetailRow(int OrderDetailId, int OrderId,
    int ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);
