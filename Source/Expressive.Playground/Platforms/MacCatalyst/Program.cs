using UIKit;

namespace Expressive.Playground;

public class Program
{
    static void Main(string[] args)
    {
        if (args is ["--verify"])
        {
            Console.WriteLine(PlaygroundChecks.Run());
            return;
        }

        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
