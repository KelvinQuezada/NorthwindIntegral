using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;

var builder = WebApplication.CreateBuilder(args);

// La cadena real se lee de appsettings.Development.json (ignorado por Git),
// user-secrets o la variable de entorno ConnectionStrings__Northwind.
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Northwind")
        ?? throw new InvalidOperationException(
            "No se encontró la cadena de conexión 'Northwind'. Configúrela en appsettings.Development.json o ConnectionStrings__Northwind.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
