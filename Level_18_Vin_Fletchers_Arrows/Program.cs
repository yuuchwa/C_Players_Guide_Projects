namespace Level_18_Vin_Fletchers_Arrows;
internal class Program
{
    static void Main(string[] args)
    {
        // User nach den Materialien fragen.
        Console.Write("What material you want the arrowhead made of? (steel, wood or obsidian): ");
        string arrowHeadInput = Console.ReadLine() ?? "";
        ArrowHead arrowHead = GetArrowHead(arrowHeadInput);

        Console.Write("What length you want the arrow to be? (Choose between 60 cm to 100 cm): ");
        string arrowLengthInput = Console.ReadLine() ?? "";
        int arrowLength = GetArrowLength(arrowLengthInput);

        Console.Write("What material you want the fletching made of? (plastic, turkeyfeathers or goosefeathers): ");
        string arrowfletchingInput = Console.ReadLine() ?? "";
        Fletching arrowFletching = GetArrowFletching(arrowfletchingInput);

        // Objekt erstellen
        Arrow arrow = new Arrow(arrowHead, arrowLength, arrowFletching);

        // Kosten Berechnen
        float arrowCost = arrow.GetCost();

        // Kosten darstellen
        Console.WriteLine($"The arrow costs {arrowCost}");
    }

    private static ArrowHead GetArrowHead(string input) {
        if (Enum.TryParse<ArrowHead>(input, ignoreCase: true, out var result)) {
            return result;
        }
        Console.WriteLine("Invalid arrow head. Please try again");
        return GetArrowHead(Console.ReadLine() ?? "");
    }

    private static int GetArrowLength(string input) {
        int length = int.Parse(input);
        if (60 <= length && length <= 100) {
            return length;
        }
        Console.WriteLine("Invalid arrow length. Please try again");
        return GetArrowLength(Console.ReadLine() ?? "");
    }
    private static Fletching GetArrowFletching(string input) {
        if (Enum.TryParse<Fletching>(input, ignoreCase: true, out var result)) {
            return result;
        }
        Console.WriteLine("Invalid arrow fletching. Please try again");
        return GetArrowFletching(Console.ReadLine() ?? "");
    }
}

public class Arrow(ArrowHead head, int length, Fletching fletching) {
    private readonly ArrowHead Head = head;
    private readonly int Length = length;
    private readonly Fletching Fletching = fletching;
    public float GetCost() {
        return GetArrowHeadCost() + GetShaftCost() + GetFletchingCost();
    }

    private float GetArrowHeadCost() {
        return Head switch {
            ArrowHead.Steel => 10,
            ArrowHead.Wood => 3,
            ArrowHead.Obsidian => 3,
            _ => 0,
        };
    }

    private float GetShaftCost() {
        return (float)(0.05 * Length);
    }

    private float GetFletchingCost() {
        return Fletching switch {
            Fletching.Plastic => 10,
            Fletching.TurkeyFeathers => 5,
            Fletching.GooseFeathers => 3,
            _ => 0,
        };
    }
}

public enum ArrowHead {
    Steel,
    Wood,
    Obsidian
}

public enum Fletching {
    Plastic,
    TurkeyFeathers,
    GooseFeathers
}