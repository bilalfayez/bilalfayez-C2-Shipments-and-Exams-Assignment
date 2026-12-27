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

// 03
string origin;
while (true)
{
    Console.Write("Origin: ");
    string input = (Console.ReadLine() ?? "").Trim();
    string? normalized = NormalizeCenter(input);

    if (normalized != null)
    {
        origin = normalized;
        break;
    }

    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
}

string destination;
while (true)
{
    Console.Write("Destination: ");
    string input = (Console.ReadLine() ?? "").Trim();
    string? normalized = NormalizeCenter(input);

    if (normalized == null)
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        continue;
    }

    if (normalized == origin)
    {
        Console.WriteLine("Destination must be different from origin.");
        continue;
    }

    destination = normalized;
    break;
}

string category;
int deliveryDays;
while (true)
{
    Console.Write("Category (Express / Standard / Heavy Cargo): ");
    string input = (Console.ReadLine() ?? "").Trim();

    if (input.Equals("Express", StringComparison.OrdinalIgnoreCase))
    {
        category = "Express";
        deliveryDays = 1;
        break;
    }
    if (input.Equals("Standard", StringComparison.OrdinalIgnoreCase))
    {
        category = "Standard";
        deliveryDays = 3;
        break;
    }
    if (input.Equals("Heavy Cargo", StringComparison.OrdinalIgnoreCase))
    {
        category = "Heavy Cargo";
        deliveryDays = 5;
        break;
    }

    Console.WriteLine("Unknown category.");
}

TimeZoneInfo originTz = TimeZoneInfo.FindSystemTimeZoneById(GetTimeZoneId(origin));
TimeZoneInfo destTz = TimeZoneInfo.FindSystemTimeZoneById(GetTimeZoneId(destination));

// 04
DateTime registeredLocal;
while (true)
{
    Console.Write("Registration date (yyyy-MM-dd): ");
    string dateInput = (Console.ReadLine() ?? "").Trim();
    Console.Write("Registration time (HH:mm): ");
    string timeInput = (Console.ReadLine() ?? "").Trim();

    bool dateOk = DateOnly.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly regDate);
    bool timeOk = TimeOnly.TryParseExact(timeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly regTime);

    if (!dateOk || !timeOk)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    DateTime candidate = new DateTime(regDate.Year, regDate.Month, regDate.Day, regTime.Hour, regTime.Minute, 0, DateTimeKind.Unspecified);

    if (originTz.IsInvalidTime(candidate))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (originTz.IsAmbiguousTime(candidate))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    registeredLocal = candidate;
    break;
}

static string? NormalizeCenter(string input)
{
    if (input.Equals("Berlin", StringComparison.OrdinalIgnoreCase)) return "Berlin";
    if (input.Equals("Cairo", StringComparison.OrdinalIgnoreCase)) return "Cairo";
    if (input.Equals("Dubai", StringComparison.OrdinalIgnoreCase)) return "Dubai";
    return null;
}

static string GetTimeZoneId(string center) => center switch
{
    "Berlin" => "Europe/Berlin",
    "Cairo" => "Africa/Cairo",
    "Dubai" => "Asia/Dubai",
    _ => "UTC"
};
