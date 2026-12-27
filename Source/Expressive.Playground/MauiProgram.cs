using Microsoft.Extensions.DependencyInjection;

namespace Expressive.Playground;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder().UseMauiApp<App>();
        builder.Services.AddPlaygroundExpressions();
        builder.Services.AddScoped<MainPage>();
        return builder.Build();
    }
}
