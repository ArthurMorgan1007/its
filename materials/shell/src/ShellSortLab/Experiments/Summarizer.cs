using System.Globalization;
using ShellSortLab.Cli;

namespace ShellSortLab.Experiments;

public static class Summarizer
{
    public static int Run(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--in", "--baseline", "--out");
        string input = options.Required("--in");
        string baseline = options.String("--baseline", "div2");
        string[] lines = File.ReadAllLines(input);
        if (lines.Length < 2) throw new ArgumentException("Входной CSV пуст или содержит только заголовок.");
        string defaultOutput = Path.Combine(
            Path.GetDirectoryName(input) ?? "",
            Path.GetFileNameWithoutExtension(input) + "_summary.csv");
        string output = options.String("--out", defaultOutput);

        string[] header = Csv.ParseLine(lines[0]);
        var rows = lines.Skip(1).Select(Csv.ParseLine).ToList();
        List<string> summary = header.Contains("comparisons")
            ? SummarizeCounts(rows, header, baseline)
            : header.Contains("ms")
                ? SummarizeTimes(rows, header, baseline)
                : throw new ArgumentException("Неизвестный тип CSV: ожидался файл count или time.");
        Csv.WriteNew(output, summary, out string actualPath);
        Console.WriteLine($"Сводка сохранена: {actualPath}");
        return 0;
    }

    private static List<string> SummarizeCounts(List<string[]> rows, string[] header, string baseline)
    {
        int data = Array.IndexOf(header, "data");
        int n = Array.IndexOf(header, "n");
        int sequence = Array.IndexOf(header, "sequence");
        int comparisons = Array.IndexOf(header, "comparisons");
        int writes = Array.IndexOf(header, "writes");
        var groups = rows.GroupBy(r => (r[data], N: int.Parse(r[n], CultureInfo.InvariantCulture), r[sequence]));
        var result = new List<string>
        {
            "data,n,sequence,comparisons_median,comparisons_min,comparisons_max,writes_median,writes_min,writes_max,seeds_count,comparisons_ratio,writes_ratio"
        };
        var medians = new Dictionary<(string Data, int N, string Sequence), (double Comparisons, double Writes)>();
        foreach (var group in groups)
        {
            double[] c = group.Select(r => double.Parse(r[comparisons], CultureInfo.InvariantCulture)).OrderBy(x => x).ToArray();
            double[] w = group.Select(r => double.Parse(r[writes], CultureInfo.InvariantCulture)).OrderBy(x => x).ToArray();
            medians.Add(group.Key, (Median(c), Median(w)));
        }
        foreach (var group in groups)
        {
            double[] c = group.Select(r => double.Parse(r[comparisons], CultureInfo.InvariantCulture)).OrderBy(x => x).ToArray();
            double[] w = group.Select(r => double.Parse(r[writes], CultureInfo.InvariantCulture)).OrderBy(x => x).ToArray();
            (double cMedian, double wMedian) = medians[group.Key];
            bool hasBaseline = medians.TryGetValue((group.Key.Item1, group.Key.N, baseline), out var baseValues);
            result.Add(Csv.Line(group.Key.Item1, group.Key.N, group.Key.Item3,
                Number(cMedian), Number(c[0]), Number(c[^1]), Number(Median(w)), Number(w[0]), Number(w[^1]), c.Length,
                hasBaseline ? Number(cMedian / baseValues.Comparisons) : "",
                hasBaseline && baseValues.Writes != 0 ? Number(wMedian / baseValues.Writes) : ""));
        }
        return result;
    }

    private static List<string> SummarizeTimes(List<string[]> rows, string[] header, string baseline)
    {
        int data = Array.IndexOf(header, "data");
        int n = Array.IndexOf(header, "n");
        int seed = Array.IndexOf(header, "seed");
        int sequence = Array.IndexOf(header, "sequence");
        int warmup = Array.IndexOf(header, "is_warmup");
        int ms = Array.IndexOf(header, "ms");
        var perSeed = rows.Where(r => !bool.Parse(r[warmup]))
            .GroupBy(r => (r[data], N: int.Parse(r[n], CultureInfo.InvariantCulture), Seed: r[seed], r[sequence]))
            .Select(g => new { g.Key, Median = Median(g.Select(r => double.Parse(r[ms], CultureInfo.InvariantCulture)).OrderBy(x => x).ToArray()) })
            .GroupBy(x => (x.Key.Item1, x.Key.N, x.Key.Item4));
        var medians = perSeed.ToDictionary(g => g.Key, g => Median(g.Select(x => x.Median).OrderBy(x => x).ToArray()));
        var result = new List<string> { "data,n,sequence,ms_median,ms_min,ms_max,ms_ratio,seeds_count" };
        foreach (var group in perSeed)
        {
            double[] values = group.Select(x => x.Median).OrderBy(x => x).ToArray();
            double median = medians[group.Key];
            bool hasBaseline = medians.TryGetValue((group.Key.Item1, group.Key.N, baseline), out double baseMedian);
            result.Add(Csv.Line(group.Key.Item1, group.Key.N, group.Key.Item3,
                Number(median), Number(values[0]), Number(values[^1]),
                hasBaseline && baseMedian != 0 ? Number(median / baseMedian) : "", values.Length));
        }
        return result;
    }

    private static double Median(double[] sorted)
    {
        if (sorted.Length == 0) throw new ArgumentException("Нельзя вычислить медиану пустого набора.");
        int middle = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2.0;
    }

    private static string Number(double value) => value.ToString("0.####", CultureInfo.InvariantCulture);
}
