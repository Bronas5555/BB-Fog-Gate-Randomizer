using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace BB_Fog_Gate_Randomizer.Util;

public class AppUtil
{
    public static void RestartApp()
    {
        string processPath = Environment.ProcessPath ?? throw new NullReferenceException("Couldn't determine the current executable path.");
        Console.WriteLine(processPath);
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = processPath,
            WorkingDirectory = Environment.CurrentDirectory,
            UseShellExecute = false,
        };
        
        Process.Start(startInfo);
        
        Environment.Exit(0);

    }
    private static string[]? _commandLineArguments;
    public static string? GetCommandLineArgument(int index)
    {
        if (_commandLineArguments == null || _commandLineArguments.Length == 0) return null;
        return _commandLineArguments[index];
    }

    public static void SetCommandLineArguments(string[] args)
    {
        _commandLineArguments = args;
        Console.WriteLine("Setting Args: ");
        foreach (string arg in _commandLineArguments)
        {
            Console.WriteLine(arg);
        }
    }
}