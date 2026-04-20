namespace BudgetPal.Models
{
    public class BudgetViewModel
    {
        public List<Expense> Expenses { get; set; } = new List<Expense>();

        public decimal TotalBudget { get; set; }

        public decimal TotalSpent { get; set; }

        public decimal Remaining => TotalBudget - TotalSpent;

        public Dictionary<string, decimal> CategoryTotals { get; set; } = new Dictionary<string, decimal>();
    }
}
