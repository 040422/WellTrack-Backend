using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration

.AddJsonFile("appsettings.json")

.AddJsonFile("appsettings.Local.json", optional: true)

.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Same JWT settings as all services — validates token at gateway level
//
builder.Services

  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer("Bearer", opts =>
{

	opts.TokenValidationParameters = new TokenValidationParameters
	{

		ValidateIssuer = true,

		ValidateAudience = true,

		ValidateLifetime = true,

		ValidateIssuerSigningKey = true,

		ValidIssuer = builder.Configuration["Jwt:Issuer"],

		ValidAudience = builder.Configuration["Jwt:Audience"],

		IssuerSigningKey = new SymmetricSecurityKey(

	Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))

	};

});

builder.Services.AddCors(options =>
{

	options.AddPolicy("AllowAngular", policy =>
	{

		policy.WithOrigins("http://localhost:4200")

		  .AllowAnyHeader()

		  .AllowAnyMethod();

	});

});

builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseCors("AllowAngular"); app.UseAuthentication(); await app.UseOcelot(); app.Run();