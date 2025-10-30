using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace mauiapp;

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
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.AddServiceDefaults();

		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<IDemoClient, DemoClient>();
        builder.Services.AddHttpClient<IDemoClient, DemoClient>(client => 
			client.BaseAddress = new Uri("https+http://webapi"));

        return builder.Build();
	}
}
