// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;

// Requirement
// 1. First user decide how fare the Minticore is from the city, in the range 0 to 100
// 2. Second player repeatedly attempt to destroy the Manticore by picking the range until the Consolas for Manticore is destroyed
// 3. Each round the second player is told if the shot was too far, not far eenough or hit.
// 4. the damage depends on the turn number. Normally the damage is 1. But if the Round is a multiple of 3 it make 3 daamge and
// when it's a multiple of 5 then it takes 3 damage and if it's a multiple of 3 and 5 then it takes 10 damage.
// 5. If the Manticore survives a turn, it will deal 1 point to the city.
// 6. The Manticore has 10 lifes and the city 15
class Programm
{
    public static void Main(String[] args)
    {
        int mantiCoreHealth = 10;
        int cityHealth = 15;
        int round = 1;

        bool gameEnd = false;

        int mantiCoreRange = GetMantisCoreRange();
        Console.Clear();
        int enteredRange = -1;

        Console.WriteLine("Player 2, it is your turn.");

        while (!gameEnd)
        {
            PrintRoundInformation(round, cityHealth, mantiCoreHealth);
            enteredRange = GetUserRange();

            if (enteredRange < mantiCoreRange)
            {
                Console.WriteLine("That Round FELL SHORT of the target.");
            }
            else if (mantiCoreRange < enteredRange)
            {
                Console.WriteLine("That round OVERSHOT the target.");
            }
            else if (mantiCoreRange == enteredRange)
            {
                Console.WriteLine("That round was a DIRECT HIT!");
                int takenDamage = GetExpectedDamage(round);
                mantiCoreHealth -= takenDamage;
            }

            if (mantiCoreHealth <= 0)
            {
                gameEnd = true;
                Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
            }

            cityHealth -= 1;
            if (!gameEnd && cityHealth <= 0)
            {
                gameEnd = true;
                Console.WriteLine("The City has been destroyed! The city is lost.");
            }
            ++round;
        }
    }

    private static void PrintRoundInformation(int round, int cityHealth, int mantiCoreHealth)
    {
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"STATUS: Round: {round} City: {cityHealth}/15 Manticore: {mantiCoreHealth}/10");

        int expectedDamage = GetExpectedDamage(round);
        Console.WriteLine($"The cannon is expected to deal {expectedDamage} damage this round.");
    }

    private static int GetMantisCoreRange()
    {
        Console.Write("Player 1, how far away from the city do you want to station the Manticore? ");
        while (true)
        {
            string mantiCoreRangeString = Console.ReadLine();
            int enteredRange = int.Parse(mantiCoreRangeString);

            if (MantisCoreInRange(enteredRange))
            {
                return enteredRange;
            }
            else
            {
                Console.WriteLine("You cannot entered a number outside of the range.");
                Console.Write("Please Enter a new range: ");
            }
        }
    }

    private static int GetExpectedDamage(int round)
    {
        int damage = 1;
        if ((round % 3 == 0) && (round % 5 == 0))
        {
            damage = 5;
        }
        else if ((round % 3 == 0) || (round % 5 == 0))
        {
            damage = 3;
        }
        return damage;
    }

    private static int GetUserRange()
    {
        Console.Write("Enter desired cannon range: ");
        string rangeString = Console.ReadLine();
        return int.Parse(rangeString);
    }

    private static bool MantisCoreInRange(int range) => (0 <= range && range <= 100);
}
