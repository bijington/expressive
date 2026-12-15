using Expressive;
using Expressive.Playground;
using System;

try
{
    if (args is ["--verify"])
    {
        Console.WriteLine(PlaygroundChecks.Run());
    }
    else if (args.Length > 0)
    {
        Console.WriteLine(new Expression(string.Join(" ", args)).Evaluate() ?? "null");
    }
    else
    {
        Console.WriteLine("Enter an expression, --verify to run checks, or a blank line to exit.");
        while (Console.ReadLine() is string line && !string.IsNullOrWhiteSpace(line))
        {
            try
            {
                Console.WriteLine(line == "--verify" ? PlaygroundChecks.Run() : new Expression(line).Evaluate() ?? "null");
            }
            catch (Expressive.Exceptions.ExpressiveException error)
            {
                Console.Error.WriteLine(error.Message);
            }
        }
    }
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
