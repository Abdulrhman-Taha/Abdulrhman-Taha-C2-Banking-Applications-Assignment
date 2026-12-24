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
const decimal DepositLimit = 20000m;
decimal totalDeposited = 0m;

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
{
    Console.Write("How many banknotes do you want to deposit? ");
    string? countText = Console.ReadLine()?.Trim();

    if (!int.TryParse(countText, out int noteCount) || noteCount <= 0)
    {
        Console.WriteLine("Rejected: please enter a valid number of banknotes.");
        Console.WriteLine("No deposit was made.");
        break;
    }

    decimal depositTotal = 0m;
    int deposited200 = 0;
    int deposited100 = 0;

    for (int i = 1; i <= noteCount; i++)
    {
        Console.Write($"Banknote {i}: ");
        string? noteText = Console.ReadLine()?.Trim();

        if (!int.TryParse(noteText, out int noteValue) || (noteValue != 100 && noteValue != 200))
        {
            Console.WriteLine("Rejected: only 100 and 200 EGP banknotes are accepted.");
            continue;   // الورقة دي اتحسبت، روح للي بعدها
        }

        if (depositTotal + noteValue > DepositLimit)
        {
            Console.WriteLine("Deposit limit of 20,000.00 EGP reached. This banknote is not accepted.");
            break;      // وقف اللوب، اللي اتقبل قبل كده يفضل
        }

        depositTotal += noteValue;
        if (noteValue == 200) deposited200++;
        else deposited100++;
    }

    if (depositTotal == 0)
    {
        Console.WriteLine("No deposit was made.");
    }
    else
    {
        balance += depositTotal;
        totalDeposited += depositTotal;
        notes200 += deposited200;
        notes100 += deposited100;

        Console.WriteLine($"Deposit accepted: {depositTotal:N2} EGP");
        Console.WriteLine($"New balance: {balance:N2} EGP");
    }
    break;
}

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


