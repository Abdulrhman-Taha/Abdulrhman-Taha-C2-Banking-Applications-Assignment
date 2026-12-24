using System.Collections;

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
{
    Console.Write("Amount to withdraw: ");
    string? amountText = Console.ReadLine()?.Trim();

    if (!decimal.TryParse(amountText, out decimal amount))
    {
        Console.WriteLine("Rejected: please enter a valid number.");
    }
    else if (amount < MinWithdraw)
    {
        Console.WriteLine("Rejected: the minimum withdrawal is 100.00 EGP.");
    }
    else if (amount > MaxWithdraw)
    {
        Console.WriteLine("Rejected: the maximum per withdrawal is 5,000.00 EGP.");
    }
    else if (amount % 100 != 0)
    {
        Console.WriteLine("Rejected: the amount must be a multiple of 100.");
    }
    else if (amount > balance)
    {
        Console.WriteLine("Rejected: not enough balance.");
    }
    else if (amount > DailyLimit - totalWithdrawn)
    {
        Console.WriteLine($"Rejected: daily limit exceeded. Remaining today: {DailyLimit - totalWithdrawn:N2} EGP.");
    }
    else
    {
        int amountInt = (int)amount;

        
        int used200 = Math.Min(amountInt / 200, notes200);
        int remaining = amountInt - used200 * 200;

        
        int used100 = remaining / 100;

        if (used100 > notes100)
        {
            Console.WriteLine("Rejected: the ATM cannot give this exact amount with the banknotes it has.");
        }
        else
        {
            
            balance -= amount;
            totalWithdrawn += amount;
            notes200 -= used200;
            notes100 -= used100;

            Console.WriteLine($"Take: {used200} x 200, {used100} x 100");
            Console.WriteLine($"New balance: {balance:N2} EGP");
        }
    }
    break;
}

        case "3":
        Console.WriteLine("Deposit is not ready yet.");
        break;

        case "4":
        Console.WriteLine("Invalid choice. Please enter a number from 1 to 4.");
        break;

    }
}

Console.WriteLine("Goodbye.");


const decimal MinWithdraw = 100m;
const decimal MaxWithdraw = 5000m;
const decimal DailyLimit = 1000m;

decimal openingBalance = balance;
decimal totlaWithdraw = 0m;
int notes200 = 20;
int notes100 = 30;


