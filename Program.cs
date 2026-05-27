using Spectre.Console;
using SpectreTest;


public partial class Program
{
    private static void Main(string[] args)
    {
        Console.Clear();
    Loading loading = new Loading();
    Error error = new Error();

    loading.Loadfeelings();
    error.ErrorDisplay();


    }

}