using System.ComponentModel.DataAnnotations;

namespace BudgetPal.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public string Note { get; set; }
    }
}
