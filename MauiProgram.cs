using Microsoft.Extensions.Logging;
using MyMauiApp.Repositories;
using MyMauiApp.Services;

namespace MyMauiApp;

using MauiIcons.Fluent;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
			.UseFluentMauiIcons();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		string dbPath = FileAccessHelper.GetLocalFilesPath("people.db3");
		builder.Services.AddSingleton<PersonRepository>(s => 
			ActivatorUtilities.CreateInstance<PersonRepository>(s, dbPath));

		return builder.Build();
	}
}
