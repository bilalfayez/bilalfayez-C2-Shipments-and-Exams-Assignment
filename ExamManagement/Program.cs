using System.Globalization;
using System.Text;

TimeZoneInfo germanyTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

// 10
string examTitle;
while (true)
{
    Console.Write("Exam title: ");
    string input = (Console.ReadLine() ?? "").Trim();
    if (input.Length > 0)
    {
        examTitle = input;
        break;
    }
    Console.WriteLine("Title cannot be empty.");
}

DateTime examStartGermany;
while (true)
{
    Console.Write("Exam date in Germany (yyyy-MM-dd): ");
    string dateInput = (Console.ReadLine() ?? "").Trim();
    Console.Write("Exam time in Germany (HH:mm): ");
    string timeInput = (Console.ReadLine() ?? "").Trim();

    bool dateOk = DateOnly.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly examDate);
    bool timeOk = TimeOnly.TryParseExact(timeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly examTime);

    if (!dateOk || !timeOk)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    DateTime candidate = new DateTime(examDate.Year, examDate.Month, examDate.Day, examTime.Hour, examTime.Minute, 0, DateTimeKind.Unspecified);

    if (germanyTz.IsInvalidTime(candidate))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (germanyTz.IsAmbiguousTime(candidate))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    examStartGermany = candidate;
    break;
}

int durationMinutes;
while (true)
{
    Console.Write("Duration in minutes (1-480): ");
    string input = (Console.ReadLine() ?? "").Trim();
    if (int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out int dur) && dur >= 1 && dur <= 480)
    {
        durationMinutes = dur;
        break;
    }
    Console.WriteLine("Invalid duration.");
}

DateTime examStartUtc = TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTz);
DateTime examEndUtc = examStartUtc.AddMinutes(durationMinutes);
DateTime examEndGermany = TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTz);
DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

const int examLabelWidth = 12;
StringBuilder examInfo = new StringBuilder();
examInfo.AppendLine($"{"Exam".PadRight(examLabelWidth)} : {examTitle}");
examInfo.AppendLine($"{"Germany".PadRight(examLabelWidth)} : {examStartGermany.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} to {examEndGermany.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}");
examInfo.AppendLine($"{"UTC".PadRight(examLabelWidth)} : {examStartUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} to {examEndUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}");
examInfo.AppendLine($"{"Login opens".PadRight(examLabelWidth)} : {loginOpensUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC");
examInfo.AppendLine($"{"Login closes".PadRight(examLabelWidth)} : {loginClosesUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC");
Console.Write(examInfo.ToString());

// 11
string answerKey;
while (true)
{
    Console.Write("Answer key: ");
    string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

    StringBuilder keyBuilder = new StringBuilder();
    bool valid = true;

    for (int i = 0; i < input.Length; i++)
    {
        char c = input[i];
        if (c == ' ')
            continue;

        if (c >= 'A' && c <= 'D')
            keyBuilder.Append(c);
        else
        {
            valid = false;
            break;
        }
    }

    if (valid && keyBuilder.Length > 0)
    {
        answerKey = keyBuilder.ToString();
        break;
    }

    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
}
