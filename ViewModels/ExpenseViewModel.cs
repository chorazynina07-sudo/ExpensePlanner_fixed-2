using System;

namespace ExpensePlanner.ViewModels
{
    public class ExpenseViewModel
    {
        public int ExpenseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; } = null;

        // new: whether this is an expense (true) or income (false)
        public bool IsExpense { get; set; } = true;
    }
}
