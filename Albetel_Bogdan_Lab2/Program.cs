using Albetel_Bogdan_Lab2.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options => options.Conventions.AddPageRoute("/Books/Index", ""));
builder.Services.AddDbContext<Albetel_Bogdan_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Library")));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
