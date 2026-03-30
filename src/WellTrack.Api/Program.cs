using WellTrack.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
	.AddApi()
	.AddDatabases(builder.Configuration)
	.AddAllModules()
	.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseSwaggerDocs()
   .UsePipeline();

app.Run();