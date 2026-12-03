using KadenaFiesta.Data;
using KadenaFiesta.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, builder.Configuration["Database:Path"] ?? "App_Data/kadena_fiesta.db");
var db = new KadenaDb(dbPath);
db.EnsureCreated(new SeedAccounts
{
    AdminUsername = builder.Configuration["Admin:Username"] ?? "admin",
    AdminPassword = builder.Configuration["Admin:DefaultPassword"] ?? "Handaan@2026",
    UserUsername = builder.Configuration["DemoUser:Username"] ?? "user",
    UserPassword = builder.Configuration["DemoUser:DefaultPassword"] ?? "Handaan@2026",
});

builder.Services.AddSingleton(db);
builder.Services.AddSingleton(sp => new PresentationService(db));
builder.Services.AddSingleton<WorkspaceStore>();
builder.Services.AddSingleton(FiestackImporter.FromConfig(builder.Environment.ContentRootPath, builder.Configuration["Fiestack:DatabasePath"]));
builder.Services.AddSingleton<RevisionEditor>();
builder.Services.AddSingleton<UserAccounts>();
builder.Services.AddSingleton<KadenaFiesta.Infrastructure.ImageUploads>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = ".KadenaFiesta.Auth";
        o.LoginPath = "/account/login";
        o.LogoutPath = "/account/logout";
        o.AccessDeniedPath = "/account/denied";
        o.SlidingExpiration = true;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews(o => o.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
}
app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Logger.LogInformation("Kadena Fiesta database: {Path}", db.DatabasePath);
var importer = app.Services.GetRequiredService<FiestackImporter>();
app.Logger.LogInformation("Fiestack import source: {Path} (found: {Found})", importer.DatabasePath, importer.DatabaseExists);
app.Run();

public partial class Program { }
