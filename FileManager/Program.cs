using FileManager;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Program
{
    static string logPath = Path.Combine(AppContext.BaseDirectory,
            $"error_{DateTime.Now:yyyyMMdd_HHmmss}.log");
    static void Main()
    {

        try
        {
            string projectDir = Directory.GetParent(AppContext.BaseDirectory)  // bin
                              .Parent                             // Debug
                              .Parent                             // net8.0
                              .Parent
                              .FullName;
            string configPath = Path.Combine(projectDir, "config.json");
            Console.WriteLine(projectDir);

            if (!File.Exists(configPath))
            {
                Console.WriteLine("Configuration file not found.");
                return;
            }

            string json = File.ReadAllText(configPath);
            Config config = JsonSerializer.Deserialize<Config>(json);

            if (config == null || string.IsNullOrWhiteSpace(config.BaseFolder))
            {
                Console.WriteLine("Invalid configuration.");
                return;
            }

            if (!Directory.Exists(config.BaseFolder))
            {
                Console.WriteLine($"Base folder '{config.BaseFolder}' does not exist.");
                return;
            }

            // Process each subfolder
            foreach (string subfolder in Directory.GetDirectories(config.BaseFolder))
            {
                foreach (string filePath in Directory.GetFiles(subfolder, "*.pdf"))
                {
                    string fileName = Path.GetFileName(filePath).ToLower();

                    // Find the first matching rule
                    Rule matchedRule = config.Rules
                        .FirstOrDefault(r =>
                            r.Patterns.Any(p =>
                                fileName.Contains(p.ToLower())));

                    if (matchedRule != null)
                    {
                        string targetFolderPath = Path.Combine(subfolder, matchedRule.TargetFolder);

                        Directory.CreateDirectory(targetFolderPath);

                        string targetFilePath = Path.Combine(targetFolderPath, Path.GetFileName(filePath));

                        File.Move(filePath, targetFilePath, overwrite: true);

                        Console.WriteLine($"Moved '{fileName}' to '{matchedRule.TargetFolder}'");
                    }
                }
            }

            Console.WriteLine("File organization completed.");
        }
        catch(Exception ex)
        {
            // Log any top-level failures and also show on console
            LogError("Fatal error occurred.", ex);
            Console.WriteLine("A fatal error occurred. Check log for details.");
        }

        
    }
    static void LogError(string message, Exception ex = null)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        if (ex != null) line += Environment.NewLine + ex;
        File.AppendAllText(logPath, line + Environment.NewLine);
    }
}
