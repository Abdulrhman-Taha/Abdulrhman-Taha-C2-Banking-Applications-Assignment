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