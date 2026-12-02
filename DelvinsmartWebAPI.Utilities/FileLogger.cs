using System;
using System.Runtime.CompilerServices;
using DelvinsmartWebAPI.Utilities.Log;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace DelvinsmartWebAPI.Utilities;

public sealed class FileLogger
{
	private static ILog _logObserver = null;

	private static FileLogger instance;

	private IConfiguration _configuration;

	private IHostEnvironment _hostEnvironment;

	private static readonly object _lock = new object();

	public FileLogger(IConfiguration configuration, IHostEnvironment hostEnvironment)
	{
		_configuration = configuration;
		_hostEnvironment = hostEnvironment;
		InitializeLogger();
	}

	public static FileLogger GetFileLogger()
	{
		lock (_lock)
		{
			if (instance == null)
			{
				IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json", optional: true, reloadOnChange: true).Build();
				HostEnvironment hostEnvironment = new HostEnvironment
				{
					ContentRootPath = AppDomain.CurrentDomain.BaseDirectory
				};
				instance = new FileLogger(configuration, hostEnvironment);
			}
			return instance;
		}
	}

	private void InitializeLogger()
	{
		string fileName = _configuration["FileLoggerFileName"];
		string value = _configuration["LogSeverity"];
		if (_logObserver == null)
		{
			_logObserver = new LogToFile(fileName, _configuration, _hostEnvironment);
			GenericLogger.Instance.Severity = (string.IsNullOrEmpty(value) ? LogSeverity.Debug : ((LogSeverity)Enum.Parse(typeof(LogSeverity), value, ignoreCase: true)));
			GenericLogger.Instance.Attach(_logObserver);
		}
	}

	public void Log(string message, [CallerFilePath] string filePath = "", [CallerMemberName] string memberName = "", [CallerLineNumber] int lineNumber = 0)
	{
		if (_logObserver == null)
		{
			InitializeLogger();
		}
		GenericLogger.Instance.Debug($"(File: {filePath}, MemberName:{memberName}, Line: {lineNumber})");
		GenericLogger.Instance.Debug(message);
	}
}
