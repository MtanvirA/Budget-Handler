using Microsoft.JSInterop;
namespace BudgetHandler;
public class BudgetStore(IJSRuntime js) {
 public string Currency => "BDT";
 public List<Transaction> Items { get; } = [new() { Description="Salary", Amount=65000, Type="Income", Category="Income", Date=DateTime.Today.AddDays(-3) }, new() { Description="Apartment rent", Amount=18000, Category="Home", Date=DateTime.Today.AddDays(-2) }, new() { Description="Groceries", Amount=5300, Category="Living", Date=DateTime.Today.AddDays(-1) }, new() { Description="Freelance project", Amount=12000, Type="Income", Category="Income", Date=DateTime.Today }, new() { Description="Internet bill", Amount=1500, Category="Utilities", Date=DateTime.Today }];
 public decimal Income => Items.Where(x => x.Type == "Income").Sum(x => x.Amount); public decimal Expenses => Items.Where(x => x.Type == "Expense").Sum(x => x.Amount); public decimal Balance => Income - Expenses; public decimal BudgetLeft => Math.Max(0, 50000 - Expenses); public decimal SavingsRate => Income == 0 ? 0 : Balance / Income * 100; public decimal ExpenseRatio => Income == 0 ? 0 : Expenses / Income * 100;
 public IEnumerable<KeyValuePair<string, decimal>> CategoryTotals => Items.Where(x => x.Type == "Expense").GroupBy(x => x.Category).Select(x => new KeyValuePair<string, decimal>(x.Key, x.Sum(y => y.Amount))).OrderByDescending(x => x.Value);
 public async Task Add(Transaction item) { Items.Insert(0, item); await js.InvokeVoidAsync("budgetly.save", Items); }
}
