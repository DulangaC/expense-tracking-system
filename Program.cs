using ExpenseFlow.Models;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<LedgerContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Ledger") ?? throw new InvalidOperationException("Configure ConnectionStrings:Ledger.")));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<LedgerContext>().Database.EnsureCreatedAsync();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
