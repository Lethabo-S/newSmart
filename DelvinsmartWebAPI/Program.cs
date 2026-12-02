using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace DelvinsmartWebAPI;

public class Program
{
	public static void Main(string[] args)
	{
		CreateHostBuilder(args).Build().Run();
	}

	public static IHostBuilder CreateHostBuilder(string[] args)
	{
		#if DEBUG
		if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"))
			&& string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")))
		{
			Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", Environments.Development);
		}
		#endif

		return Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults((IWebHostBuilder webBuilder) =>
		{
			webBuilder.UseStartup<Startup>();
		});
	}
}
