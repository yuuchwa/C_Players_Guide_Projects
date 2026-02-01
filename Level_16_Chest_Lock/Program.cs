namespace Level_16_Chest_Lock;
internal class Program
{
    private static LockState _currentState = LockState.Locked;

    static void Main(string[] args)
    {
        Console.Write($"The chest is {_currentState}. What do you want to do?");

        while (true) {
            string actionString = Console.ReadLine();
            switch (actionString)
            {
                case "unlock": Unlock(); break;
                case "open": Open(); break;
                case "close": Close(); break;
                case "lock": Lock(); break;
                default: Console.WriteLine($"This action is unknown. The chest stays {_currentState}."); break;
            }
        }
    }

    static void Unlock()
    {
        if (_currentState == LockState.Locked)
        {
            _currentState = LockState.Closed;
            Console.Write("The chest is closed. What do you want to do?");
        }
        else
        {
            Console.Write($"The chest is {_currentState}. You cannot do that action. What do you want to do?");
        }
    }

    static void Open()
    {
        if (_currentState == LockState.Closed)
        {
            _currentState = LockState.Opened;
            Console.Write("The chest is opened. What do you want to do?");
        }
        else
        {
            Console.Write($"The chest is {_currentState}. You cannot do that action. What do you want to do?");
        }
    }

    static void Lock()
    {
        if (_currentState == LockState.Closed)
        {
            _currentState = LockState.Locked;
            Console.Write("The chest is locked. What do you want to do?");
        }
        else
        {
            Console.Write($"The chest is {_currentState}. You cannot do that action. What do you want to do?");
        }
    }

    static void Close()
    {
        if (_currentState == LockState.Opened)
        {
            _currentState = LockState.Closed;
            Console.Write("The chest is closed. What do you want to do?");
        }
        else
        {
            Console.Write($"The chest is {_currentState}. You cannot do that action. What do you want to do?");
        }
    }
}

enum LockState { Opened, Closed, Locked}
