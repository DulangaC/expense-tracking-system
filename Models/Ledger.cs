using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace ExpenseFlow.Models;
public class Entry {
 public int Id {get;set;}
 [Required, StringLength(100)] public string Description {get;set;} = "";
 [Required, RegularExpression("Income|Expense")] public string Kind {get;set;} = "Expense";
 [Required, RegularExpression("Salary|Freelance|Food|Transport|Housing|Utilities|Shopping|Health|Other")] public string Category {get;set;} = "Other";
 [Range(typeof(decimal),"0.01","999999999.99")] [Precision(12,2)] public decimal Amount {get;set;}
 [DataType(DataType.Date)] public DateOnly Date {get;set;} = DateOnly.FromDateTime(DateTime.Today);
}
public class Budget {
 public int Id {get;set;}
 public DateOnly Month {get;set;}
 [Precision(12,2)] public decimal Limit {get;set;}
}
public class LedgerContext(DbContextOptions<LedgerContext> options): DbContext(options) {
 public DbSet<Entry> Entries => Set<Entry>();
 public DbSet<Budget> Budgets => Set<Budget>();
 protected override void OnModelCreating(ModelBuilder b) => b.Entity<Budget>().HasIndex(x=>x.Month).IsUnique();
}
public record Dashboard(DateOnly Month, List<Entry> Entries, decimal Income, decimal Expense, decimal Limit, Dictionary<string,decimal> Categories, decimal[] MonthlyIncome, decimal[] MonthlyExpense, string[] Labels, string Search, string Kind);
