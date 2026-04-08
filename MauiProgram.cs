using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
namespace vedic_hbr
{
    

    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore() // 🔥 MUST
                 .ConfigureFonts(fonts =>
                 {
                     // Font add
                     fonts.AddFont("Mukta-ExtraBold.ttf", "MuktaExtraBold");
                 });

            return builder.Build();
        }
    }
}
