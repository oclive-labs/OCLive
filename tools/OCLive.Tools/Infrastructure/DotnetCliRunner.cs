using System.ComponentModel;
using System.Diagnostics;

namespace OCLive.Tools.Infrastructure;

internal sealed class DotnetCliRunner
{
    public async Task<int> RunAsync(string workingDirectory, params string[] arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(startInfo);

            if (process is null)
            {
                Console.Error.WriteLine("Unable to start dotnet.");
                return 1;
            }

            await process.WaitForExitAsync();
            return process.ExitCode;
        }
        catch (Win32Exception exception)
        {
            Console.Error.WriteLine($"Unable to start dotnet: {exception.Message}");
            return 1;
        }
    }
}
