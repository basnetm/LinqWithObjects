using System;

partial class Program
{
    private static void SectionTitle(string title)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.DarkYellow;

        Console.WriteLine($"*** {title} ***");

        Console.ForegroundColor = previousColor;
    }
}