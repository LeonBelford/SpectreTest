using Spectre.Console;

namespace SpectreTest;

public class Error
{
    public void ErrorDisplay()
    {
        AnsiConsole.MarkupLineInterpolated($"[bold red]✗ Error:[/] Missing dependency at line 324. 'Brain.cs'");
        var name = AnsiConsole.Ask<string>("do you want to continue[green] Y/n[/]?");
        if (name.ToLower() != "n")
        {
            AnsiConsole.Progress()
   .Start(ctx =>
   {
       // World map is large (200 units)
        var random = new Random(42);
       var worldMap = ctx.AddTask("loading missing dependency.. :3", maxValue: 200);
       while (!ctx.IsFinished)
       {
           worldMap.Increment(random.NextDouble() * 3);
           Thread.Sleep(50);
       }    
   });

      AnsiConsole.Status()
        .Start("evaluating", ctx =>
        {
        Thread.Sleep(1500);
        });
            Console.Clear();
            
            AnsiConsole.MarkupLine("[yellow]missing dependency found:[/] [Bold Red]'cute-date.78.1.02' | 'time-with-lui.4.3.1'[/]");
       
           var Date = AnsiConsole.Prompt(
           new MultiSelectionPrompt<string>()
            .Title("fixxing dependencys [green] how would you like to fix it[/]")
            .NotRequired()
            .InstructionsText("[grey](Press [blue]<space>[/] to toggle, [green]<enter>[/] to confirm)[/]")
            .AddChoices("zimtschnecke ^^", "joint c:", "kochen :p", "kuscheln :3", "schlafen :c", "spazieren ^^", "schloss anschauen o.O", 
            "kissing each other >.<", "playing minecraft together :p", "show you everything i own :O","show me everything you own c:", "sleep overr ^^", "starring contest UwU"
            ,"giggles :)", "feeling like 15 again ^^", "obsessed sein >.<"
            ));
      
            if (Date.Count == 0)
            {
                AnsiConsole.MarkupLine("wait you dont like meee :c");
            }
            else
            {
                Console.Clear();
                AnsiConsole.MarkupLine($"next date will contain:\n [Fuchsia]{string.Join(", ", Date)}[/]");
                Thread.Sleep(3000);
                Console.WriteLine();
                AnsiConsole.MarkupLine($"wait... you wanna go on a date with me??");
                Thread.Sleep(1500);
                 AnsiConsole.MarkupLine($"like me, me?");
                Thread.Sleep(3000);
                Console.WriteLine();
                AnsiConsole.MarkupLine($"Yaayyyy omgg yaay");
                Thread.Sleep(1500);
                AnsiConsole.MarkupLine($"im so happyyyyy im planning everything now, im so happyy yayy :3 >.<");
                Console.WriteLine("\n\ndo ypu want to continue [press enter]");
                Console.ReadLine();
                Console.Clear();

               AnsiConsole.Status()
                .Start("loading :3", ctx =>
                {
                Thread.Sleep(1500);

                ctx.Status("Wrinting down information...");
                string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                File.WriteAllText("date-log.txt", $"Date: {date} | DateIdeas: {string.Join(", ", Date)}");
                Thread.Sleep(2000);
                });
                Console.Clear();

        AnsiConsole.MarkupLine($"[Green]yaaayyyyy ich freu miiich du süßmaussss hihihih <333[/]");
        Console.ReadLine();

            }
                
       
        }
        else
            return;

}
}