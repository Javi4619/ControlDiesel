using CommunityToolkit.Maui;
using ControlDiesel.APP.Services;
using ControlDiesel.APP.ViewModels;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace ControlDiesel.APP
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionCore()
                .UsePrism(prism => {
                    prism.RegisterTypes(containerRegistry =>
                    {
                        containerRegistry.RegisterForNavigation<MainPage, MainPageViewModel>();
                        containerRegistry.RegisterSingleton<ApiService>();
                    })
                    .OnAppStart(async (start) =>
                    {
                        //SettingsApp.IsInitSync = false;
                        var result = await start.NavigateAsync("/NavigationPage/MainPage");
                    })
                    .OnInitialized(() =>
                    {
                        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzE4MTA1MUAzMjM1MmUzMDJlMzBKUSsrZCswejFNYWJNTzB5QTRJeDE5NFNFL2JUT2k5TUlCWjFJS1dlTGpjPQ==");
                    });

                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
