const string CorrectPin = "1234";
const int MaxAttemps = 3;

int attempsLeft = MaxAttemps;
bool isAuthenticated = false;

while (attempsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter Your Pin: ");
    string? enteredPin = Console.ReadLine()?.Trim();

    if (enteredPin == CorrectPin)
        isAuthenticated = true;

    else
    {
        attempsLeft-- ;
        Console.WriteLine($"Wrong PIN. Attempts left: {attempsLeft}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked. The application will close.");
    return;
}

Console.WriteLine("PIN accepted.");

decimal balance = 15000m;
bool isRunning = true;

while(isRunning)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance  2. Withdraw Cash  3. Deposit Cash  4. Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
        Console.WriteLine($"Current balance: {balance:N2} EGP");
        break;
        
        case "2":
        Console.WriteLine("Withdraw is not ready yet.");
        break;

        case "3":
        Console.WriteLine("Deposit is not ready yet.");
        break;

        case "4":
        Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
        break;

    }
}

Console.WriteLine("Goodbye.");