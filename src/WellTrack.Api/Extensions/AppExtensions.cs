using WellTrack.Api.Middleware;

namespace WellTrack.Api.Extensions;

public static class AppExtensions
{
	public static WebApplication UseSwaggerDocs(this WebApplication app)
	{
		app.UseSwagger();
		app.UseSwaggerUI(c =>
		{
			c.SwaggerEndpoint("/swagger/v1/swagger.json", "WellTrack API v1");
			c.RoutePrefix = "swagger";
		});
		return app;
	}

	public static WebApplication UsePipeline(this WebApplication app)
	{
		app.UseMiddleware<RequestLoggingMiddleware>();
		app.UseMiddleware<ExceptionHandlingMiddleware>();
		app.UseAuthentication();
		app.UseAuthorization();
		app.MapControllers();
		return app;
	}
}