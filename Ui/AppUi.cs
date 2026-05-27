using Spectre.Console;

namespace SpectreTest;

public static class AppUi
{
    public static void ClearAndDrawHeader()
    {
        Console.Clear();
        AnsiConsole.Write(
            new Panel(new Markup("[bold green] Little Somethingg tihi :3 ^^ c: :p :D[/]").Centered())
                .Expand()
                .BorderColor(Color.Green)
                .RoundedBorder()
                .Padding(0, 1)
        );
    }
}