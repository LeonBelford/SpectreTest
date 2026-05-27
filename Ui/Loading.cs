using Spectre.Console;

namespace SpectreTest;

public class Loading
{


    public void Loadfeelings()
    {
    AppUi.ClearAndDrawHeader();
     AnsiConsole.Status()
.Start("setting up things ^^", ctx =>
{
Thread.Sleep(1500);

ctx.Status("thinking about you :)");
Thread.Sleep(2000);

});

        AnsiConsole.MarkupLine("[green]Done!![/]");
        
        Thread.Sleep(1000);
        AppUi.ClearAndDrawHeader();
        AnsiConsole.MarkupLine("[green]loading data... hihi[/]");
        AnsiConsole.Progress()
    .Start(ctx =>
    {
        // World map is large (200 units)
        var worldMap = ctx.AddTask("loading feelings <3", maxValue: 400);
        // Character data uses default (100 units)
        var character = ctx.AddTask("regulating cuteness c:", maxValue: 325);
        // Sound effects are small (50 units)
        var sounds = ctx.AddTask("making room in my head O.o", maxValue: 350);

        var random = new Random(42);
        while (!ctx.IsFinished)
        {
            worldMap.Increment(random.NextDouble() * 3);
            character.Increment(random.NextDouble() * 1.5);
            sounds.Increment(random.NextDouble() * 1.5);
            Thread.Sleep(50);
        }
    });

        AnsiConsole.MarkupLine("[green]everything loaded up hihi[/]");
    }
}

