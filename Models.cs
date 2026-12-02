namespace BudgetHandler;
public class Transaction { public string Description { get; set; } = ""; public decimal Amount { get; set; } public string Type { get; set; } = "Expense"; public string Category { get; set; } = "Living"; public DateTime Date { get; set; } = DateTime.Today; }
