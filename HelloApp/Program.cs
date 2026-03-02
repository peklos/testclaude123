using System;

Console.Clear();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════╗");
Console.WriteLine("║        Hello, World! 🚀           ║");
Console.WriteLine("╚══════════════════════════════════╝");
Console.ResetColor();

Console.WriteLine();
Console.WriteLine($"  Дата запуска: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
Console.WriteLine($"  Платформа:    {Environment.OSVersion}");
Console.WriteLine($"  .NET версия:  {Environment.Version}");
Console.WriteLine();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("  Приложение запущено успешно!");
Console.ResetColor();

Console.WriteLine();
Console.Write("  Нажмите любую клавишу для выхода...");
Console.ReadKey(true);
