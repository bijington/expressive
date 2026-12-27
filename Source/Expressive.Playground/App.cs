using Microsoft.Extensions.DependencyInjection;

namespace Expressive.Playground;

public sealed class App(IServiceScopeFactory scopes) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var scope = scopes.CreateScope();
        try
        {
            var window = new Window(scope.ServiceProvider.GetRequiredService<MainPage>())
            {
                Title = "Expressive Playground"
            };
            window.Destroying += (_, _) => scope.Dispose();
            return window;
        }
        catch
        {
            scope.Dispose();
            throw;
        }
    }
}
