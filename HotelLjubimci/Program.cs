using HotelLjubimci.PoslovnaLogika.Obracun;
using HotelLjubimci.PoslovnaLogika.Servisi;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Authentication.Cookies;
using HotelLjubimci.Servisi;
using HotelLjubimci.Podaci.KlasePristupaPodacima;

var builder = WebApplication.CreateBuilder(args);

var kultura = new CultureInfo("sr-Latn-RS");

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(kultura);
    options.SupportedCultures = new List<CultureInfo> { kultura };
    options.SupportedUICultures = new List<CultureInfo> { kultura };
});

// Registracija MVC servisa
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<TipSmestajaPristupPodacima>();

builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/Index";

        options.Cookie.Name = "PawStay.Prijava";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy =
            CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<AutentifikacijaServis>();
builder.Services.AddScoped<UpravljanjeKorisnicimaServis>();
builder.Services.AddScoped<PocetniKorisniciInicijalizator>();

// Registracija REST servisa za preuzimanje parametara poslovnog pravila
builder.Services.AddHttpClient<PoslovnoPraviloServis>(klijent =>
{
    klijent.BaseAddress = new Uri("https://localhost:7002/");

    klijent.DefaultRequestVersion = System.Net.HttpVersion.Version11;
    klijent.DefaultVersionPolicy =
        System.Net.Http.HttpVersionPolicy.RequestVersionExact;
});

// Registracija glavne klase poslovne logike
builder.Services.AddScoped<ObracunPoslovneLogike>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var inicijalizator = scope.ServiceProvider
        .GetRequiredService<PocetniKorisniciInicijalizator>();

    inicijalizator.Inicijalizuj();
}

app.UseRequestLocalization();

// Konfiguracija HTTP zahteva
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
