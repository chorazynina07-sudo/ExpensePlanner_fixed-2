namespace ExpensePlanner.ViewModels
{
    public class ReportsMonthlyViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Total { get; set; }
        public System.Collections.Generic.Dictionary<string, decimal> Categories { get; set; } = new();
    }
}
