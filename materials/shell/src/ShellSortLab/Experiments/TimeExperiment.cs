using System.Diagnostics;
using System.Globalization;
using ShellSortLab.Cli;
using ShellSortLab.Data;
using ShellSortLab.Gaps;
using ShellSortLab.Sorting;

namespace ShellSortLab.Experiments;

public static class TimeExperiment
{
    public static int Run(string[] args)
    {
        var options = Options.Parse(args, "--allow-debug");
        options.EnsureKnown("--data", "--seq", "--sizes", "--seeds", "--warmups", "--repeats", "--out", "--allow-debug");
#if DEBUG
        if (!options.Flag("--allow-debug"))
        {
            Console.Error.WriteLine("Замер времени только в Release: dotnet run -c Release -- time ...");
            return 2;
        }
#endif
        DataKind data = DataKindParser.Parse(options.Required("--data"));
        string[] names = GapRegistry.GetMany(options.Required("--seq"));
        int[] sizes = options.IntList("--sizes", new[] { 1024, 4096, 16384, 65536 });
        int[] seeds = options.IntList("--seeds", new[] { 11, 29, 47 }, int.MinValue);
        int warmups = options.Int("--warmups", 1);
        int repeats = options.Int("--repeats", 5, 1);
        string cliData = DataKindParser.ToCliName(data);
        string output = options.String("--out", $"results/times_{cliData}_{Csv.Timestamp()}.csv");
#if DEBUG
        const string build = "Debug";
#else
        const string build = "Release";
#endif
        var lines = new List<string> { "build,data,n,seed,sequence,run_index,is_warmup,ms" };
        foreach (int n in sizes)
        {
            Dictionary<string, int[]> prepared = new Dictionary<string, int[]>();
            foreach (string name in names)
            {
                prepared[name] = GapPreparation.Prepare(name, n);
            }
            foreach (int seed in seeds)
            {
                int[] original = ArrayGenerator.Generate(data, n, seed);
                for (int pass = 0; pass < warmups + repeats; pass++)
                {
                    bool isWarmup = pass < warmups;
                    int runIndex = isWarmup ? pass + 1 : pass - warmups + 1;
                    foreach (string name in names)
                    {
                        int[] gaps = prepared[name];
                        int[] copy = (int[])original.Clone(); // копирование не входит в измерение
                        GapPreparation.Validate(gaps, n);
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        ShellSort.SortPlain(copy, gaps);
                        stopwatch.Stop();
                        if (!IsSorted(copy))
                        {
                            throw new InvalidOperationException($"Последовательность {name} неверно отсортировала массив.");
                        }
                        lines.Add(Csv.Line(build, cliData, n, seed, name,
                            runIndex, isWarmup ? "true" : "false",
                            stopwatch.Elapsed.TotalMilliseconds.ToString("F4", CultureInfo.InvariantCulture)));
                    }
                }
            }
        }
        Csv.WriteNew(output, lines, out string actualPath);
        Console.WriteLine($"CSV сохранён: {actualPath}");
        return 0;
    }

    private static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++) if (a[i - 1] > a[i]) return false;
        return true;
    }
}
