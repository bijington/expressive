namespace Expressive.Playground;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new Window(new MainPage()) { Title = "Expressive Playground" };
}
