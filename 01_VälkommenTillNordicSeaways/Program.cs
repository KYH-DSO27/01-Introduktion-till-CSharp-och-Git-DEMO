using System.Diagnostics;

Console.Title = "Nordic Seaways";
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine("AVGÅNG\t\tDESTINATION\tSTATUS");
Console.ResetColor();
Console.WriteLine("18:45\t\tKiel\t\tOmbordstigning");

if (Debugger.IsAttached)
{
    Console.Write("\n\nTryck på en tangent för att stänga fönstret...");
    Console.ReadKey();
}
