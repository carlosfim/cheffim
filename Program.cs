using Cheffim.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Cheffim.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5500); // HTTP
    options.ListenAnyIP(5501, listenOptions =>
    {
        listenOptions.UseHttps(); // HTTPS
    });
});

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CheffimContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Configuração de localização
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var formattingCultures = new[]
    {
        new System.Globalization.CultureInfo("pt-BR"),
        new System.Globalization.CultureInfo("en-US"),
        new System.Globalization.CultureInfo("es-ES")
    };

    var uiCultures = new[]
    {
        new System.Globalization.CultureInfo("pt-BR"),
        new System.Globalization.CultureInfo("en-US"),
        new System.Globalization.CultureInfo("es-ES"),
        new System.Globalization.CultureInfo("mg-MG"),
        new System.Globalization.CultureInfo("pt-BR-x-GA"),
        new System.Globalization.CultureInfo("pt-BR-x-BA")
    };

    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("pt-BR");
    options.SupportedCultures = formattingCultures;
    options.SupportedUICultures = uiCultures;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(locOptions.Value);

app.UseMiddleware<CulturaUsuarioMiddleware>();


app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
