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

StringBuilder candidatesList = new StringBuilder();
int candidateCount = 0;
int acceptedCount = 0;
int rejectedCount = 0;
int passedCount = 0;
int failedCount = 0;
int invalidSubmissionCount = 0;
int scoredCount = 0;
double totalScore = 0.0;
double highestScore = 0.0;
int certificateCounter = 0;

bool keepGoing = true;
while (keepGoing)
{
    // 12
    string candidateName;
    while (true)
    {
        Console.Write("Candidate full name: ");
        string input = (Console.ReadLine() ?? "").Trim();

        if (input.Length == 0)
        {
            Console.WriteLine("Invalid name. Enter first and last name, letters only.");
            continue;
        }

        StringBuilder sb = new StringBuilder();
        bool valid = true;
        bool newWord = true;
        bool pendingSpace = false;
        int wordCount = 0;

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
                    wordCount++;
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

        if (valid && wordCount >= 2)
        {
            candidateName = sb.ToString();
            break;
        }

        Console.WriteLine("Invalid name. Enter first and last name, letters only.");
    }

    string locationName;
    string locationTzId;
    while (true)
    {
        Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");
        string input = (Console.ReadLine() ?? "").Trim();

        if (input == "1")
        {
            locationName = "Germany";
            locationTzId = "Europe/Berlin";
            break;
        }
        if (input == "2")
        {
            locationName = "Egypt";
            locationTzId = "Africa/Cairo";
            break;
        }
        if (input == "3")
        {
            locationName = "UAE";
            locationTzId = "Asia/Dubai";
            break;
        }
        if (input == "4")
        {
            locationName = "New York";
            locationTzId = "America/New_York";
            break;
        }

        Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
    }

    TimeZoneInfo candidateTz = TimeZoneInfo.FindSystemTimeZoneById(locationTzId);
    DateTimeOffset localExamStart = TimeZoneInfo.ConvertTime(new DateTimeOffset(examStartUtc), candidateTz);
    DateTimeOffset localExamEnd = TimeZoneInfo.ConvertTime(new DateTimeOffset(examEndUtc), candidateTz);

    Console.WriteLine($"{"Local exam start".PadRight(16)}: {localExamStart.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture)}");
    Console.WriteLine($"{"Local exam end".PadRight(16)}: {localExamEnd.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture)}");

    // 13
    DateTime loginUtc;
    while (true)
    {
        Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
        string input = (Console.ReadLine() ?? "").Trim();

        if (!DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        DateTime candidate = DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified);

        if (candidateTz.IsInvalidTime(candidate))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (candidateTz.IsAmbiguousTime(candidate))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        loginUtc = TimeZoneInfo.ConvertTimeToUtc(candidate, candidateTz);
        break;
    }

    bool loginAccepted;
    DateTime candidateStartUtc = examStartUtc;
    string loginDecision;
    string listOutcome;

    if (loginUtc < loginOpensUtc)
    {
        loginAccepted = false;
        loginDecision = "Rejected: too early";
        listOutcome = loginDecision;
        rejectedCount++;
        Console.WriteLine(loginDecision);
    }
    else if (loginUtc > loginClosesUtc || loginUtc > examEndUtc)
    {
        loginAccepted = false;
        loginDecision = "Rejected: too late";
        listOutcome = loginDecision;
        rejectedCount++;
        Console.WriteLine(loginDecision);
    }
    else
    {
        loginAccepted = true;
        acceptedCount++;
        listOutcome = "";

        if (loginUtc < examStartUtc)
        {
            int waitMinutes = (int)(examStartUtc - loginUtc).TotalMinutes;
            loginDecision = $"Accepted, wait {waitMinutes} minutes";
            candidateStartUtc = examStartUtc;
        }
        else if (loginUtc == examStartUtc)
        {
            loginDecision = "Accepted on time";
            candidateStartUtc = examStartUtc;
        }
        else
        {
            int lateMinutes = (int)(loginUtc - examStartUtc).TotalMinutes;
            loginDecision = $"Accepted late by {lateMinutes} minutes";
            candidateStartUtc = loginUtc;
        }

        int availableMinutes = (int)(examEndUtc - candidateStartUtc).TotalMinutes;
        Console.WriteLine(loginDecision);
        Console.WriteLine($"Available exam time: {availableMinutes} minutes");
    }

    if (loginAccepted)
    {
        // 14
        DateTime submissionUtc;
        while (true)
        {
            Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            DateTime candidate = DateTime.SpecifyKind(parsed, DateTimeKind.Unspecified);

            if (candidateTz.IsInvalidTime(candidate))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
                continue;
            }

            if (candidateTz.IsAmbiguousTime(candidate))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
                continue;
            }

            submissionUtc = TimeZoneInfo.ConvertTimeToUtc(candidate, candidateTz);
            break;
        }

        if (submissionUtc < candidateStartUtc || submissionUtc > examEndUtc)
        {
            invalidSubmissionCount++;
            listOutcome = "Submission rejected: outside the allowed time";
            Console.WriteLine(listOutcome);
        }
        else
        {
            string answers;
            while (true)
            {
                Console.Write("Answers (A-D, - for blank): ");
                string input = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

                StringBuilder ansBuilder = new StringBuilder();
                bool valid = true;

                for (int i = 0; i < input.Length; i++)
                {
                    char c = input[i];
                    if (c == ' ')
                        continue;

                    if ((c >= 'A' && c <= 'D') || c == '-')
                        ansBuilder.Append(c);
                    else
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid && ansBuilder.Length == answerKey.Length)
                {
                    answers = ansBuilder.ToString();
                    break;
                }

                Console.WriteLine("Invalid answers. Use A to D, or - for a blank.");
            }

            // 15
            StringBuilder markingBuilder = new StringBuilder();
            int correctCount = 0;

            for (int i = 0; i < answerKey.Length; i++)
            {
                if (answers[i] == '-')
                {
                    markingBuilder.Append('-');
                }
                else if (answers[i] == answerKey[i])
                {
                    markingBuilder.Append('+');
                    correctCount++;
                }
                else
                {
                    markingBuilder.Append('x');
                }
            }

            string markingLine = markingBuilder.ToString();
            double score = (double)correctCount / answerKey.Length * 100.0;
            string grade;
            if (score >= 90.0) grade = "Excellent";
            else if (score >= 80.0) grade = "Very Good";
            else if (score >= 70.0) grade = "Good";
            else if (score >= 60.0) grade = "Pass";
            else grade = "Fail";

            scoredCount++;
            totalScore += score;
            if (scoredCount == 1 || score > highestScore)
                highestScore = score;

            if (grade != "Fail")
                passedCount++;
            else
                failedCount++;

            string scoreText = $"{score.ToString("F2", CultureInfo.InvariantCulture)}%";
            listOutcome = $"{grade} {scoreText}";

            // 16
            int usedMinutes = (int)(submissionUtc - candidateStartUtc).TotalMinutes;
            const int resultLabelWidth = 12;
            string border = new string('=', 40);
            string resultTitle = "EXAM RESULT";
            string centeredResultTitle = new string(' ', (40 - resultTitle.Length) / 2) + resultTitle;

            StringBuilder resultReport = new StringBuilder();
            resultReport.AppendLine(border);
            resultReport.AppendLine(centeredResultTitle);
            resultReport.AppendLine(border);
            resultReport.AppendLine($"{"Candidate".PadRight(resultLabelWidth)} : {candidateName}");
            resultReport.AppendLine($"{"Exam".PadRight(resultLabelWidth)} : {examTitle}");
            resultReport.AppendLine($"{"Location".PadRight(resultLabelWidth)} : {locationName}");
            resultReport.AppendLine($"{"Used time".PadRight(resultLabelWidth)} : {usedMinutes} minutes");
            resultReport.AppendLine();
            resultReport.AppendLine($"{"Answer key".PadRight(resultLabelWidth)} : {answerKey}");
            resultReport.AppendLine($"{"Your answers".PadRight(resultLabelWidth)} : {answers}");
            resultReport.AppendLine($"{"Marking".PadRight(resultLabelWidth)} : {markingLine}");
            resultReport.AppendLine($"{"Correct".PadRight(resultLabelWidth)} : {correctCount} of {answerKey.Length}");
            resultReport.AppendLine($"{"Score".PadRight(resultLabelWidth)} : {scoreText}");
            resultReport.AppendLine($"{"Grade".PadRight(resultLabelWidth)} : {grade}");
            resultReport.AppendLine(border);

            Console.Write(resultReport.ToString());

            // 17
            if (grade != "Fail")
            {
                certificateCounter++;
                DateOnly certDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(submissionUtc, germanyTz));
                DateOnly expiryDate = certDate.AddYears(2);
                char firstInitial = candidateName[0];
                char lastInitial = candidateName[candidateName.LastIndexOf(' ') + 1];
                string certNumber = $"CERT-{certDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{firstInitial}{lastInitial}-{certificateCounter.ToString("D4", CultureInfo.InvariantCulture)}";

                StringBuilder cert = new StringBuilder();
                cert.AppendLine("Certificate {NUMBER}");
                cert.AppendLine("This certifies that {NAME} passed {EXAM}");
                cert.AppendLine("with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

                cert.Replace("{NUMBER}", certNumber);
                cert.Replace("{NAME}", candidateName);
                cert.Replace("{EXAM}", examTitle);
                cert.Replace("{GRADE}", grade);
                cert.Replace("{DATE}", certDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                cert.Replace("{EXPIRY}", expiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                Console.Write(cert.ToString());
            }
        }
    }

    // 18
    candidateCount++;
    candidatesList.AppendLine($"{candidateCount}. {candidateName} | {locationName} | {listOutcome}");

    while (true)
    {
        Console.Write("Process another candidate? (Y/N): ");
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

candidatesList.Insert(0, $"CANDIDATES TODAY: {candidateCount}{Environment.NewLine}");

const int summaryLabelWidth = 18;
StringBuilder summary = new StringBuilder();
summary.Append(candidatesList);
summary.AppendLine();
summary.AppendLine($"{"Accepted".PadRight(summaryLabelWidth)} : {acceptedCount}");
summary.AppendLine($"{"Rejected".PadRight(summaryLabelWidth)} : {rejectedCount}");
summary.AppendLine($"{"Passed".PadRight(summaryLabelWidth)} : {passedCount}");
summary.AppendLine($"{"Failed".PadRight(summaryLabelWidth)} : {failedCount}");
summary.AppendLine($"{"Invalid submission".PadRight(summaryLabelWidth)} : {invalidSubmissionCount}");

string avgScoreText = scoredCount == 0
    ? "N/A"
    : $"{(totalScore / scoredCount).ToString("F2", CultureInfo.InvariantCulture)}%";
string highScoreText = scoredCount == 0
    ? "N/A"
    : $"{highestScore.ToString("F2", CultureInfo.InvariantCulture)}%";

summary.AppendLine($"{"Average score".PadRight(summaryLabelWidth)} : {avgScoreText}");
summary.AppendLine($"{"Highest score".PadRight(summaryLabelWidth)} : {highScoreText}");

Console.Write(summary.ToString());
