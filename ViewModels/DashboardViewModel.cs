using System;
using System.Collections.Generic;

namespace ExpensePlanner.ViewModels
{
    public class DashboardViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public decimal MonthlyBudget { get; set; }
        public decimal SpentThisMonth { get; set; }
        public decimal Remaining => MonthlyBudget - SpentThisMonth;

        public List<ExpenseItem> RecentExpenses { get; set; } = new();

        public class ExpenseItem
        {
            public string Title { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
        }
    }
}
