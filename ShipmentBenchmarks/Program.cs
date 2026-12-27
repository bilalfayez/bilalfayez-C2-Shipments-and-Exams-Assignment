using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

// 19
BenchmarkRunner.Run<ShipmentListBenchmarks>();

[MemoryDiagnoser]
public class ShipmentListBenchmarks
{
    private const string Line = "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)]
    public int Lines { get; set; }

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string result = "";
        for (int i = 0; i < Lines; i++)
        {
            result += Line + Environment.NewLine;
        }
        return result;
    }

    [Benchmark]
    public string Builder()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < Lines; i++)
        {
            sb.AppendLine(Line);
        }
        return sb.ToString();
    }

    [Benchmark]
    public string BuilderWithCapacity()
    {
        int capacity = (Line.Length + Environment.NewLine.Length) * Lines;
        StringBuilder sb = new StringBuilder(capacity);
        for (int i = 0; i < Lines; i++)
        {
            sb.AppendLine(Line);
        }
        return sb.ToString();
    }
}
