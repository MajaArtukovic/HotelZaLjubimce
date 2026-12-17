
var builder = WebApplication.CreateBuilder(args);

// Registracija MVC i REST API kontrolera
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

var app = builder.Build();

// Konfiguracija HTTP zahteva
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// REST API rute
app.MapControllers();

// MVC rute
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
