namespace FinansApp.Models;

public class Transaction
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Note { get; set; } = string.Empty;

    // Joined fields (not stored in DB directly)
    public string CategoryName { get; set; } = string.Empty;
    public bool IsIncome { get; set; }
}
