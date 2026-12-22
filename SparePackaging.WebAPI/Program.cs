using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using SparePackaging.Application.AppSettings;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.Helpers.Validators;
using SparePackaging.Application.IServices;
using SparePackaging.Application.Services;
using SparePackaging.Domain.Interfaces;
using SparePackaging.Infrastructure.AppdbContext;
using SparePackaging.Infrastructure.Repositories;
using SparePackaging.Infrastructure.Services;
using SparePackaging.WebAPI.MiddleWare;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);
//Create Logger from settings from appsettings.json
var logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger();
//Add Logger
Log.Logger = logger;
builder.Host.UseSerilog(logger);
//Add Connection
var connecton = builder.Configuration.GetConnectionString("Defaultconnection");
builder.Services.AddDbContext<AppDbcontext>(options =>
{
    options.UseSqlServer(connecton);
    options.UseLazyLoadingProxies();
});
// Add Identity

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 5;
    options.Lockout.MaxFailedAccessAttempts = 5;
}).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbcontext>();
//clear default claim for mapping 
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
//Get JwtSetting from configuration
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];
var expiry = jwtSettings["AccessTokenExpiryMinutes"];
builder.Services.Configure<JwtSettings>(jwtSettings);
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.Configure<ImageStorageOptions>(builder.Configuration.GetSection("ImageStorage"));

builder.Services.AddScoped<IImageStorageService,ImageStorageService>();

builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();
//Add Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(jwtOptions =>
{
    jwtOptions.SaveToken = true;
    jwtOptions.ClaimsIssuer = jwtSettings["Issuer"];
    jwtOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SigningKey"]!)),

        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
    };
    jwtOptions.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.TryAdd("IS-TOKEN-EXPIRED", "Y");
            }

            return Task.CompletedTask;
        }
    };
});

// Add services to the container.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddAutoMapper(c => { }, typeof(MappingProfile));
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen();before 
// Add Swagger JWT Authentication
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authentication",
        Type = SecuritySchemeType.Http,
        Description = "Please enter a valid JWT",
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(document =>
     new OpenApiSecurityRequirement
     {
         [new OpenApiSecuritySchemeReference("Bearer", document)] = []
     });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    //app.MapOpenApi();
//}
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DefaultModelExpandDepth(-1);
    //options.SupportedSubmitMethods();
});

app.UseHttpsRedirection();
app.UseMiddleware<CustomExceptionMiddleWare>();
app.UseSerilogRequestLogging();
app.UseAuthorization();

app.MapControllers();

app.Run();
