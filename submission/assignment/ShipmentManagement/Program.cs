using System.Globalization;
using System.Text;

DateTime currentUtc = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

StringBuilder dailyList = new StringBuilder();
int shipmentCount = 0;
int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int deliveredOnTimeCount = 0;
int deliveredLateCount = 0;
int deliveredCount = 0;
long totalTripTicks = 0;

bool keepGoing = true;
while (keepGoing)
{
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

    // 05
    TimeOnly originOpen = GetOpenTime(origin);
    TimeOnly originCutoff = GetCutoffTime(origin);
    TimeOnly regTimeOfDay = TimeOnly.FromDateTime(registeredLocal);

    DateTime dispatchOriginLocal;
    if (IsWorkingDay(origin, registeredLocal.DayOfWeek))
    {
        if (regTimeOfDay < originOpen)
        {
            dispatchOriginLocal = new DateTime(registeredLocal.Year, registeredLocal.Month, registeredLocal.Day, originOpen.Hour, originOpen.Minute, 0, DateTimeKind.Unspecified);
        }
        else if (regTimeOfDay <= originCutoff)
        {
            dispatchOriginLocal = registeredLocal;
        }
        else
        {
            DateOnly nextDay = NextWorkingDay(origin, DateOnly.FromDateTime(registeredLocal));
            dispatchOriginLocal = new DateTime(nextDay.Year, nextDay.Month, nextDay.Day, originOpen.Hour, originOpen.Minute, 0, DateTimeKind.Unspecified);
        }
    }
    else
    {
        DateOnly nextDay = NextWorkingDay(origin, DateOnly.FromDateTime(registeredLocal));
        dispatchOriginLocal = new DateTime(nextDay.Year, nextDay.Month, nextDay.Day, originOpen.Hour, originOpen.Minute, 0, DateTimeKind.Unspecified);
    }

    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(dispatchOriginLocal, originTz);
    DateTime dispatchDestLocal = TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destTz);

    // 06
    DateOnly deadlineDate = DateOnly.FromDateTime(dispatchDestLocal);
    int countedDays = 0;
    while (countedDays < deliveryDays)
    {
        deadlineDate = deadlineDate.AddDays(1);
        if (IsWorkingDay(destination, deadlineDate.DayOfWeek))
            countedDays++;
    }

    TimeOnly destClose = GetCloseTime(destination);
    DateTime deadlineDestLocal = new DateTime(deadlineDate.Year, deadlineDate.Month, deadlineDate.Day, destClose.Hour, destClose.Minute, 0, DateTimeKind.Unspecified);
    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(deadlineDestLocal, destTz);

    // 07
    bool isDelivered;
    while (true)
    {
        Console.Write("Delivered? (Y/N): ");
        string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (input == "Y")
        {
            if (currentUtc < dispatchUtc)
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }
            isDelivered = true;
            break;
        }
        if (input == "N")
        {
            isDelivered = false;
            break;
        }
        Console.WriteLine("Enter Y or N.");
    }

    DateTime deliveredLocal = default;
    TimeSpan tripTime = TimeSpan.Zero;
    string status;

    if (isDelivered)
    {
        DateTime deliveredUtc;
        while (true)
        {
            Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            DateTime candidate = DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified);

            if (destTz.IsInvalidTime(candidate))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
                continue;
            }

            if (destTz.IsAmbiguousTime(candidate))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
                continue;
            }

            DateTime candidateUtc = TimeZoneInfo.ConvertTimeToUtc(candidate, destTz);
            if (candidateUtc < dispatchUtc || candidateUtc > currentUtc)
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }

            deliveredLocal = candidate;
            deliveredUtc = candidateUtc;
            break;
        }

        status = deliveredUtc <= deadlineUtc ? "Delivered on Time" : "Delivered Late";
        tripTime = deliveredUtc - dispatchUtc;
        deliveredCount++;
        totalTripTicks += tripTime.Ticks;

        if (status == "Delivered on Time")
            deliveredOnTimeCount++;
        else
            deliveredLateCount++;
    }
    else
    {
        if (currentUtc < dispatchUtc)
        {
            status = "Scheduled";
            scheduledCount++;
        }
        else if (currentUtc > deadlineUtc)
        {
            status = "Overdue";
            overdueCount++;
        }
        else
        {
            status = "In Transit";
            inTransitCount++;
        }
    }

    // 08
    const int reportLabelWidth = 16;
    string line = new string('=', 40);
    string title = "SHIPMENT REPORT";
    string centeredTitle = new string(' ', (40 - title.Length) / 2) + title;

    StringBuilder report = new StringBuilder();
    report.AppendLine(line);
    report.AppendLine(centeredTitle);
    report.AppendLine(line);
    report.AppendLine($"{"Reference".PadRight(reportLabelWidth)} : {reference}");
    report.AppendLine($"{"Customer".PadRight(reportLabelWidth)} : {customerName}");
    report.AppendLine($"{"Route".PadRight(reportLabelWidth)} : {origin} to {destination}");
    report.AppendLine($"{"Category".PadRight(reportLabelWidth)} : {category}");
    report.AppendLine();
    report.AppendLine($"{"Registered".PadRight(reportLabelWidth)} : {registeredLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} ({origin})");
    report.AppendLine($"{"Dispatch".PadRight(reportLabelWidth)} : {dispatchOriginLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} ({origin})");
    report.AppendLine($"{"Dispatch UTC".PadRight(reportLabelWidth)} : {dispatchUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC");
    report.AppendLine($"{"Destination Time".PadRight(reportLabelWidth)} : {dispatchDestLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} ({destination})");
    report.AppendLine($"{"Deadline".PadRight(reportLabelWidth)} : {deadlineDestLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} ({destination})");
    report.AppendLine();

    if (isDelivered)
    {
        report.AppendLine($"{"Delivered".PadRight(reportLabelWidth)} : {deliveredLocal.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} ({destination})");
        report.AppendLine($"{"Trip Time".PadRight(reportLabelWidth)} : {FormatDuration(tripTime)}");
    }
    else
    {
        report.AppendLine($"{"Delivered".PadRight(reportLabelWidth)} : not delivered yet");
    }

    report.AppendLine($"{"Status".PadRight(reportLabelWidth)} : {status}");
    report.AppendLine(line);

    Console.Write(report.ToString());

    // 09
    shipmentCount++;
    dailyList.AppendLine($"{shipmentCount}. {reference} | {customerName} | {origin} to {destination} | {status}");

    while (true)
    {
        Console.Write("Process another shipment? (Y/N): ");
        string again = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
        if (again == "Y")
        {
            keepGoing = true;
            break;
        }
        if (again == "N")
        {
            keepGoing = false;
            break;
        }
        Console.WriteLine("Enter Y or N.");
    }
}

dailyList.Insert(0, $"SHIPMENTS TODAY: {shipmentCount}{Environment.NewLine}");

const int summaryLabelWidth = 17;
StringBuilder summary = new StringBuilder();
summary.Append(dailyList);
summary.AppendLine();
summary.AppendLine($"{"Scheduled".PadRight(summaryLabelWidth)} : {scheduledCount}");
summary.AppendLine($"{"In Transit".PadRight(summaryLabelWidth)} : {inTransitCount}");
summary.AppendLine($"{"Overdue".PadRight(summaryLabelWidth)} : {overdueCount}");
summary.AppendLine($"{"Delivered on Time".PadRight(summaryLabelWidth)} : {deliveredOnTimeCount}");
summary.AppendLine($"{"Delivered Late".PadRight(summaryLabelWidth)} : {deliveredLateCount}");

string avgTripText = deliveredCount == 0
    ? "N/A"
    : FormatDuration(TimeSpan.FromTicks(totalTripTicks / deliveredCount));

summary.AppendLine($"{"Average trip time".PadRight(summaryLabelWidth)} : {avgTripText}");

Console.Write(summary.ToString());

static string FormatDuration(TimeSpan ts)
{
    int d = ts.Days;
    int h = ts.Hours;
    int m = ts.Minutes;
    string dayWord = d == 1 ? "day" : "days";
    string hourWord = h == 1 ? "hour" : "hours";
    string minWord = m == 1 ? "minute" : "minutes";
    return $"{d} {dayWord}, {h} {hourWord}, {m} {minWord}";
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

static bool IsWorkingDay(string center, DayOfWeek day) => center switch
{
    "Berlin" => day >= DayOfWeek.Monday && day <= DayOfWeek.Friday,
    "Cairo" => day >= DayOfWeek.Sunday && day <= DayOfWeek.Thursday,
    "Dubai" => day >= DayOfWeek.Monday && day <= DayOfWeek.Saturday,
    _ => false
};

static DateOnly NextWorkingDay(string center, DateOnly date)
{
    DateOnly next = date.AddDays(1);
    while (!IsWorkingDay(center, next.DayOfWeek))
        next = next.AddDays(1);
    return next;
}

static TimeOnly GetOpenTime(string center) => center switch
{
    "Berlin" => new TimeOnly(8, 0),
    "Cairo" => new TimeOnly(9, 0),
    "Dubai" => new TimeOnly(8, 0),
    _ => new TimeOnly(8, 0)
};

static TimeOnly GetCloseTime(string center) => center switch
{
    "Berlin" => new TimeOnly(17, 0),
    "Cairo" => new TimeOnly(16, 0),
    "Dubai" => new TimeOnly(18, 0),
    _ => new TimeOnly(17, 0)
};

static TimeOnly GetCutoffTime(string center) => center switch
{
    "Berlin" => new TimeOnly(15, 0),
    "Cairo" => new TimeOnly(14, 0),
    "Dubai" => new TimeOnly(16, 0),
    _ => new TimeOnly(15, 0)
};
