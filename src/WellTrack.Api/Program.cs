using Microsoft.EntityFrameworkCore;
using WellTrack.Modules.Compliance.Infrastructure.EF;
using WellTrack.Modules.Engagement.Infrastructure.EF;
using WellTrack.Modules.Identity.Infrastructure.EF;
using WellTrack.Modules.Notification.Infrastructure.EF;
using WellTrack.Modules.Participation.Infrastructure.EF;
using WellTrack.Modules.Reporting.Infrastructure.EF;
using WellTrack.Modules.Wellness.Infrastructure.EF;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<IdentityDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Identity")));

builder.Services.AddDbContext<ProgramDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Wellness")));

builder.Services.AddDbContext<ParticipationDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Participation")));

builder.Services.AddDbContext<EngagementDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Engagement")));

builder.Services.AddDbContext<ComplianceDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Compliance")));

builder.Services.AddDbContext<ReportingDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Reporting")));

builder.Services.AddDbContext<NotificationDbContext>(options =>
	options.UseSqlServer(
		connectionString,
		x => x.MigrationsAssembly("WellTrack.Modules.Notification")));

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
	"Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};
app.MapGet("/weatherforecast", () =>
{
	var forecast = Enumerable.Range(1, 5).Select(index =>
		new WeatherForecast
		(
			DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
			Random.Shared.Next(-20, 55),
			summaries[Random.Shared.Next(summaries.Length)]
		))
		.ToArray();
	return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
