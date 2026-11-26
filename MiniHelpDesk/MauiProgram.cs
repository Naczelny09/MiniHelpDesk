
using Microsoft.Extensions.Logging;
using MiniHelpDesk.Services;
using MiniHelpDesk.Commands;
using MiniHelpDesk.Queries;
using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk
{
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

            builder.Services.AddSingleton<TicketRepository>();

            builder.Services.AddSingleton<AddTicketHandler>();
            builder.Services.AddSingleton<UpdateTicketHandler>();
            builder.Services.AddSingleton<DeleteTicketHandler>();

            builder.Services.AddSingleton<GetAllTicketsHandler>();

            // Rejestracja CommandBus — tego brakowało!
            builder.Services.AddSingleton<CommandBus>();

            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
