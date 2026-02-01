namespace Level_17_Simulas_Soup;

internal class Program {
    static void Main(string[] args) {

        (Type type, Ingredient ingredient, Seasoning seasoning) soupOrder;

        Console.WriteLine("Welcome to Simula's Soup!");


        Console.WriteLine("Please select a type of soup (Soup, Stew, Gumbo):");
        string typeInput = Console.ReadLine() ?? "";
        soupOrder.type = GetSoupType(typeInput);

        Console.WriteLine("Please select a type of ingredient (mushrooms, chicken, carrot, potatoes):");
        string ingedientInput = Console.ReadLine() ?? "";
        soupOrder.ingredient = GetIngredient(ingedientInput);

        Console.WriteLine("Please select a type of seasoning (spicy, salty, sweet):");
        string seasoningInput = Console.ReadLine() ?? "";
        soupOrder.seasoning = GetSeasoning(seasoningInput);

        Console.WriteLine($"Good choice! You ordered a {soupOrder.seasoning} {soupOrder.ingredient} {soupOrder.type}.");
    }
    static Type GetSoupType(string input) {
        if (Enum.TryParse<Type>(input, ignoreCase: true, out var result)) {
            return result;
        }
        Console.WriteLine("Invalid soup type. Please try again.");
        return GetSoupType(Console.ReadLine() ?? "");
    }

    static Ingredient GetIngredient(string input) {
        if (Enum.TryParse<Ingredient>(input, ignoreCase: true, out var result)) {
            return result;
        }
        Console.WriteLine("Invalid ingredient. Please try again.");
        return GetIngredient(Console.ReadLine() ?? "");
    }

    static Seasoning GetSeasoning(string input) {
        if (Enum.TryParse<Seasoning>(input, ignoreCase: true, out var result)) {
            return result;
        }
        Console.WriteLine("Invalid seasoning. Please try again.");
        return GetSeasoning(Console.ReadLine() ?? "");
    }
}


enum Type {
    Soup,
    Stew,
    Gumbo
}

enum Ingredient {
    mushrooms,
    chicken, carrots,
    potatoes
}

enum Seasoning {
    spicy,
    salty,
    sweet
}