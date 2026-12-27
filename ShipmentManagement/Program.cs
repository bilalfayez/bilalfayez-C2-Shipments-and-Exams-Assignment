using System.Globalization;
using System.Text;

DateTime currentUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

// 01
string reference;
while (true)
{
    Console.Write("Shipment reference: ");
    string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

    bool valid = input.Length == 7 && input.StartsWith("SH-");
    if (valid)
    {
        for (int i = 3; i < 7; i++)
        {
            if (input[i] < '0' || input[i] > '9')
            {
                valid = false;
                break;
            }
        }
    }

    if (valid)
    {
        reference = input;
        break;
    }

    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
}

// 02
string customerName;
while (true)
{
    Console.Write("Customer name: ");
    string input = (Console.ReadLine() ?? "").Trim();

    if (input.Length == 0)
    {
        Console.WriteLine("Invalid name. Use letters and spaces only.");
        continue;
    }

    StringBuilder sb = new StringBuilder();
    bool valid = true;
    bool newWord = true;
    bool pendingSpace = false;

    for (int i = 0; i < input.Length; i++)
    {
        char c = input[i];
        if (c == ' ')
        {
            if (!newWord)
            {
                pendingSpace = true;
                newWord = true;
            }
        }
        else if (char.IsLetter(c))
        {
            if (pendingSpace)
            {
                sb.Append(' ');
                pendingSpace = false;
            }

            if (newWord)
            {
                sb.Append(char.ToUpperInvariant(c));
                newWord = false;
            }
            else
            {
                sb.Append(char.ToLowerInvariant(c));
            }
        }
        else
        {
            valid = false;
            break;
        }
    }

    if (valid && sb.Length > 0)
    {
        customerName = sb.ToString();
        break;
    }

    Console.WriteLine("Invalid name. Use letters and spaces only.");
}
