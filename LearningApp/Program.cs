// See https://aka.ms/new-console-template for more information

Console.WriteLine("The following items are available:?");
Console.WriteLine("1 - Rope");
Console.WriteLine("2 - Torches");
Console.WriteLine("3 - Climbing Equipment");
Console.WriteLine("4 - Clean Water");
Console.WriteLine("5 - Machete");
Console.WriteLine("6 - Canoe");
Console.WriteLine("7 - Food Supplies");
Console.Write("What number do you want to see the price of?");
string item = Console.ReadLine();

Console.WriteLine("What is your name?");
string name = Console.ReadLine();
bool discoundApplable = name == "Leon";

if (discoundApplable)
    Console.Write("Ah, my friend. for you the ");

string priceText = item switch
{
    "1" => "Ropes cost " + (discoundApplable ? "10" : "5"),
    "2" => "Torches cost " + (discoundApplable ? "15" : "7,5"),
    "3" => "Climbing Equipment cost 25",
    "4" => "Clean Water cost 1",
    "5" => "Machete cost 20",
    "6" => "Canoes cost 200",
    "7" => "Food Supplies cost 1"
};

Console.WriteLine(priceText);