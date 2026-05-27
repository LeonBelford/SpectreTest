using Spectre.Console;

namespace SpectreTest;

public static class AppUi
{
    public static void ClearAndDrawHeader()
    {
        Console.Clear();
        var art = new Text(
@".____    .__  __    __  .__             _________                      __  .__    .__                               _____             .____    .__       
|    |   |__|/  |__/  |_|  |   ____    /   _____/ ____   _____   _____/  |_|  |__ |__| ____    ____                /  |  |            |    |   |__|__ __ 
|    |   |  \   __\   __\  | _/ __ \   \_____  \ /  _ \ /     \_/ __ \   __\  |  \|  |/    \  / ___\     ______   /   |  |_   ______  |    |   |  |  |  \
|    |___|  ||  |  |  | |  |_\  ___/   /        (  <_> )  Y Y  \  ___/|  | |   Y  \  |   |  \/ /_/  >   /_____/  /    ^   /  /_____/  |    |___|  |  |  /
|_______ \__||__|  |__| |____/\___  > /_______  /\____/|__|_|  /\___  >__| |___|  /__|___|  /\___  /             \____   |            |_______ \__|____/ 
        \/                        \/          \/             \/     \/          \/        \//_____/                   |__|                    \/         ", new Style(Color.Green)).Centered();

        AnsiConsole.Write(
            new Panel(art)
                .Expand()
                .BorderColor(Color.Green)
                .RoundedBorder()
                .Padding(0, 1)
        );
    }
}