using ShellSortLab.Cli;
using ShellSortLab.Data;
using ShellSortLab.Gaps;
using ShellSortLab.Sorting;

namespace ShellSortLab.Experiments;

public static class CountExperiment
{
    public static int Run(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--data", "--seq", "--sizes", "--seeds", "--out");
        DataKind data = DataKindParser.Parse(options.Required("--data"));
        string[] names = GapRegistry.GetMany(options.Required("--seq"));
        int[] sizes = options.IntList("--sizes", [1024, 4096, 16384, 65536]);
        int[] seeds = options.IntList("--seeds", [11, 29, 47], int.MinValue);
        string cliData = DataKindParser.ToCliName(data);
        string output = options.String("--out", $"results/counts_{cliData}_{Csv.Timestamp()}.csv");

        foreach (string name in names)
        {
            int[] gaps = GapPreparation.Prepare(name, sizes[0]);
            Console.WriteLine($"{name}: {string.Join(' ', gaps)}");
        }

        var lines = new List<string>
        {
            "data,n,seed,sequence,gaps,comparisons,writes,distinct_count,duplicate_count,sorted_ok"
        };
        bool allSorted = true;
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
                int[] expected = (int[])original.Clone();
                Array.Sort(expected);

                int distinct = original.Distinct().Count();
                foreach (string name in names)
                {
                    int[] gaps = prepared[name];
                    int[] copy = (int[])original.Clone();
                    GapPreparation.Validate(gaps, n);
                    ShellSort.ResetCounters();
                    ShellSort.SortCounted(copy, gaps);
                    bool sortedOk = copy.AsSpan().SequenceEqual(expected);
                    allSorted &= sortedOk;
                    lines.Add(Csv.Line(cliData, n, seed, name,
                        string.Join(' ', gaps), ShellSort.Comparisons, ShellSort.Writes, distinct, n - distinct,
                        sortedOk ? "true" : "false"));
                }
            }
        }
        Csv.WriteNew(output, lines, out string actualPath);
        Console.WriteLine($"Записано строк: {lines.Count - 1}");
        Console.WriteLine($"CSV: {actualPath}");
        Console.WriteLine("Дальше: table --team <буква> и общая таблица класса");
        if (!allSorted)
        {
            Console.Error.WriteLine("ВНИМАНИЕ: ЕСТЬ НЕВЕРНО ОТСОРТИРОВАННЫЕ МАССИВЫ. Данные нельзя использовать для выводов.");
            return 1;
        }
        return 0;
    }
}
