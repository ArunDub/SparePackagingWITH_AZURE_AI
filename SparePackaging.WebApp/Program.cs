using Microsoft.AspNetCore.Authentication.Cookies;
using SparePackaging.Application.AppSettings;
using SparePackaging.Domain.Interfaces;
using SparePackaging.WebApp.Handlers;
using SparePackaging.WebApp.Models;
using SparePackaging.WebApp.Services.Implementation;
using SparePackaging.WebApp.Services.Interfaces;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));
builder.Services.AddHttpClient("SparePackagingApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["AppSettinngs:Baseurl"]!);

});
builder.Services.AddHttpClient("SparePackagingSecureApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["AppSettinngs:Baseurl"]!);

}).AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IVendorMasterService, VendorMasterService>();
builder.Services.AddScoped<IVendorItemService, VendorItemService>();
builder.Services.AddScoped<IPackagingService,PackagingService>();
builder.Services.AddScoped<ICountryMasterService,CountryMasterService>();
builder.Services.AddScoped<IPackagingImageService,PackagingImageService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<AuthTokenHandler>();
//Coockie Settings
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization();
///////////
var app = builder.Build();
var key = builder.Configuration["JwtSettings:SigningKey"];
var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
