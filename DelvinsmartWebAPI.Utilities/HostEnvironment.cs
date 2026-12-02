using System;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace DelvinsmartWebAPI.Utilities;

internal class HostEnvironment : IHostEnvironment
{
	public string ApplicationName { get; set; } = "DelvinsmartWebAPI";

	public string EnvironmentName { get; set; } = Environments.Production;

	public string ContentRootPath { get; set; } = AppDomain.CurrentDomain.BaseDirectory;

	public IServiceProvider ServiceProvider { get; set; }

	public IFileProvider ContentRootFileProvider
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}
}
