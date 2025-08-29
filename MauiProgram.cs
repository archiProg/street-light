
#if ANDROID
using Lamp.Platforms.Android.Handlers; // Add this line at the top
# endif
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Mopups.Hosting;
using CommunityToolkit.Maui.Core;
using Mopups.Interfaces;
using Mopups.Services;
using Lamp.Pages;
using Lamp.TabbedPageKits;
using Microsoft.Maui.Platform;

namespace Lamp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureMopups()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                    fonts.AddFont("Poppins-Light.ttf", "PoppinsLight");
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-Medium.ttf", "PoppinsMedium");
                    fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemiBold");
                    fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");


                    /*fonts.AddFont("fa-brands-400.ttf", "BrandsRegular");
                    fonts.AddFont("fa-regular-400.ttf", "FreeRegular");
                    fonts.AddFont("fa-solid-900.ttf", "FreeSolid");
                    fonts.AddFont("fa-v4compatibility.ttf", "FCompa");*/
                });

#if DEBUG
    		builder.Logging.AddDebug();
# endif


            
            builder.Services.AddSingleton<IPopupNavigation>(MopupService.Instance);
            //builder.Services.AddTransient<MainTabbedPage>();

            return builder.Build();
        }
    }
}
