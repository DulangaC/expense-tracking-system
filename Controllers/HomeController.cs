using ExpenseFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
namespace ExpenseFlow.Controllers;
public class HomeController(LedgerContext db): Controller {
 static DateOnly Month(string? month) => DateOnly.TryParseExact(month+"-01","yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var d) && d.Year>=1900 && d.Year<9999 ? d : new(DateTime.Today.Year,DateTime.Today.Month,1);
 static string Key(DateOnly d)=>d.ToString("yyyy-MM",CultureInfo.InvariantCulture);
 public async Task<IActionResult> Index(string? month,string? search,string? kind) {
 var m=Month(month); var end=m.AddMonths(1);
 var all=await db.Entries.Where(x=>x.Date>=m && x.Date<end).OrderByDescending(x=>x.Date).ThenByDescending(x=>x.Id).ToListAsync();
 var history=await db.Entries.Where(x=>x.Date>=m.AddMonths(-5)&&x.Date<end).ToListAsync();
 var months=Enumerable.Range(0,6).Select(i=>m.AddMonths(i-5)).ToArray();
 var visible=all.Where(x=>(string.IsNullOrWhiteSpace(search)||x.Description.Contains(search,StringComparison.OrdinalIgnoreCase)||x.Category.Contains(search,StringComparison.OrdinalIgnoreCase))&&(string.IsNullOrEmpty(kind)||x.Kind==kind)).ToList();
 return View(new Dashboard(m,visible,all.Where(x=>x.Kind=="Income").Sum(x=>x.Amount),all.Where(x=>x.Kind=="Expense").Sum(x=>x.Amount),await db.Budgets.Where(x=>x.Month==m).Select(x=>x.Limit).FirstOrDefaultAsync(),all.Where(x=>x.Kind=="Expense").GroupBy(x=>x.Category).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Amount)),months.Select(t=>history.Where(x=>x.Kind=="Income"&&x.Date>=t&&x.Date<t.AddMonths(1)).Sum(x=>x.Amount)).ToArray(),months.Select(t=>history.Where(x=>x.Kind=="Expense"&&x.Date>=t&&x.Date<t.AddMonths(1)).Sum(x=>x.Amount)).ToArray(),months.Select(t=>t.ToString("MMM yy")).ToArray(),search??"",kind??""));
 }
 public IActionResult Create(string? month)=>View("Edit",new Entry{Date=Month(month)==Month(null)?DateOnly.FromDateTime(DateTime.Today):Month(month)});
 public async Task<IActionResult> Edit(int id)=>await db.Entries.FindAsync(id) is Entry e?View(e):NotFound();
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Save([Bind("Id,Description,Kind,Category,Amount,Date")] Entry e){
 if(e.Date.Year<1900||e.Date.Year>=9999) ModelState.AddModelError("Date","Choose a date between 1900 and 9998.");
 if(!ModelState.IsValid)return View("Edit",e);
 if(e.Id==0)db.Entries.Add(e);else {var old=await db.Entries.FindAsync(e.Id);if(old==null)return NotFound();db.Entry(old).CurrentValues.SetValues(e);} await db.SaveChangesAsync();return RedirectToAction("Index",new{month=Key(e.Date)});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id,string? month){var e=await db.Entries.FindAsync(id);if(e!=null){db.Remove(e);await db.SaveChangesAsync();}return RedirectToAction("Index",new{month});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> SetBudget(string month,decimal limit){var m=Month(month);if(!ModelState.IsValid||limit<0||limit>999999999.99m){TempData["Error"]="Enter a valid non-negative budget.";return RedirectToAction("Index",new{month});}var b=await db.Budgets.SingleOrDefaultAsync(x=>x.Month==m);if(b==null)db.Budgets.Add(new Budget{Month=m,Limit=limit});else b.Limit=limit;await db.SaveChangesAsync();return RedirectToAction("Index",new{month});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Sample(){if(!await db.Entries.AnyAsync()){var m=Month(null);db.Entries.AddRange(new Entry{Description="Monthly salary",Kind="Income",Category="Salary",Amount=120000,Date=m},new Entry{Description="Groceries",Category="Food",Amount=8500,Date=m},new Entry{Description="Bus fare",Category="Transport",Amount=2400,Date=m},new Entry{Description="Rent",Category="Housing",Amount=30000,Date=m});await db.SaveChangesAsync();}return RedirectToAction("Index");}
 public async Task<IActionResult> Export(string? month){var m=Month(month);var rows=await db.Entries.Where(x=>x.Date>=m&&x.Date<m.AddMonths(1)).OrderBy(x=>x.Date).ToListAsync();var s=new StringBuilder("Date,Description,Kind,Category,Amount\r\n");foreach(var e in rows)s.AppendLine($"{e.Date:yyyy-MM-dd},{Csv(e.Description)},{Csv(e.Kind)},{Csv(e.Category)},{e.Amount.ToString(CultureInfo.InvariantCulture)}");return File(Encoding.UTF8.GetBytes(s.ToString()),"text/csv",$"expenseflow-{Key(m)}.csv");}
 static string Csv(string s){if(s.TrimStart().StartsWith('=')||s.TrimStart().StartsWith('+')||s.TrimStart().StartsWith('-')||s.TrimStart().StartsWith('@')||s.StartsWith('\t')||s.StartsWith('\r'))s="'"+s;return "\""+s.Replace("\"","\"\"")+"\"";}
}
