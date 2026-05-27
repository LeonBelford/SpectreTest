/*
using Spectre.Console;

Console.Clear();

var layout = new Layout("Root")
    .SplitColumns(
        new Layout("Left"),
        new Layout("Right"));

layout["Left"].Update(
    new Panel("Left Panel")
        .BorderColor(Color.Green)
        .Expand()
        .Header("Data List")
        .RoundedBorder()
        );
        
    
  
layout["Right"].SplitRows(
    new Layout("Top"),
    new Layout("Bottom"));

  
layout["Top"].Update(
    new Panel("Top Right")
    .Expand()
    .Header("Information")
    .RoundedBorder()
    );

layout["Bottom"].Update(
    new Panel("Bottom Right")
    .Expand()
    .Header("MetaData")
    .RoundedBorder()
    );




AnsiConsole.Write(layout);
Console.ReadLine();
*/