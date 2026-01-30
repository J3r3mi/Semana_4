using Microsoft.EntityFrameworkCore;
using Tienda_Inventario_Web.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// REGISTRAR EL CONTEXT (ESTA ES LA PARTE IMPORTANTE)
builder.Services.AddDbContext<TiendaInventarioContext>(options =>
    options.UseSqlServer("Server=(localdb)\\Jeremias;Database=Tienda_Inventario;Trusted_Connection=True;"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();