using System.Text.Json;
using ShellSortLab.Cli;
using ShellSortLab.Data;

namespace ShellSortLab.Experiments;

public static class ArrayExporter
{
    public static int Run(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--data", "--n", "--seeds", "--out");
        DataKind data = DataKindParser.Parse(options.Required("--data"));
        int n = options.Int("--n", 0, 1);
        if (!args.Contains("--n")) throw new ArgumentException("Обязательный аргумент --n не указан.");
        int[] seeds = options.IntList("--seeds", new[] { 11, 29, 47 }, int.MinValue);
        string output = options.Required("--out");

        int[][] arrays = seeds.Select(seed => ArrayGenerator.Generate(data, n, seed)).ToArray();
        long[] checksums = arrays.Select(Checksum).ToArray();
        var payload = new
        {
            data = DataKindParser.ToCliName(data),
            n,
            seeds,
            arrays,
            checksums
        };
        File.WriteAllText(output, JsonSerializer.Serialize(payload));
        Console.WriteLine($"JSON сохранён: {output}");
        Console.WriteLine("Контрольные суммы: " + string.Join(' ', checksums));
        return 0;
    }

    public static long Checksum(int[] array)
    {
        long sum = 0;
        foreach (int value in array) sum = (sum * 31 + value) % 1_000_000_007;
        return sum;
    }
}
