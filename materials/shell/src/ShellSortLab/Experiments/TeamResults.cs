using ShellSortLab.Cli;

namespace ShellSortLab.Experiments;

public static class TeamResults
{
    private const string TsvHeader = "команда\tданные\tпоследовательность\tn\tseed\tсравнения\tзаписи";

    public static int Table(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--team", "--in", "--out");
        char team = Team(options.Required("--team"));
        string input = options.String("--in", "");
        if (input.Length == 0) input = FindLatestCountCsv();
        if (!File.Exists(input))
        {
            throw new ArgumentException($"CSV '{input}' не найден. Сначала запустите count или укажите --in <csv>.");
        }

        string[] lines = File.ReadAllLines(input);
        if (lines.Length < 2)
        {
            throw new ArgumentException($"CSV '{input}' пуст или содержит только заголовок.");
        }

        string[] header = Csv.ParseLine(lines[0]);
        int data = RequiredColumn(header, "data", input);
        int sequence = RequiredColumn(header, "sequence", input);
        int n = RequiredColumn(header, "n", input);
        int seed = RequiredColumn(header, "seed", input);
        int comparisons = RequiredColumn(header, "comparisons", input);
        int writes = RequiredColumn(header, "writes", input);

        var outputLines = new List<string> { TsvHeader };
        foreach (string line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] row = Csv.ParseLine(line);
            outputLines.Add(string.Join('\t', team, row[data], row[sequence], row[n], row[seed], row[comparisons], row[writes]));
        }

        string output = options.String("--out", Path.Combine("results", $"table_{team}_{Csv.Timestamp()}.tsv"));
        Csv.WriteNew(output, outputLines, out string actualPath);
        Console.WriteLine(string.Join(Environment.NewLine, outputLines));
        Console.Error.WriteLine($"TSV сохранён: {actualPath}");
        return 0;
    }

    private static char Team(string value)
    {
        string team = value.Trim().ToUpperInvariant();
        if (team.Length != 1 || team[0] < 'A' || team[0] > 'H')
        {
            throw new ArgumentException("Аргумент --team должен быть одной буквой от A до H.");
        }
        return team[0];
    }

    private static string FindLatestCountCsv() => LatestFile("results", "counts_*.csv", "summary")
        ?? throw new ArgumentException("В results нет CSV команды count. Сначала запустите count или укажите --in <csv>.");

    private static string? LatestFile(string directory, string pattern, string? excludedNamePart = null)
    {
        if (!Directory.Exists(directory)) return null;
        return Directory.EnumerateFiles(directory, pattern)
            .Where(path => excludedNamePart is null || !Path.GetFileName(path).Contains(excludedNamePart, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .ThenByDescending(path => path, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private static int RequiredColumn(string[] header, string name, string input)
    {
        int index = Array.IndexOf(header, name);
        if (index < 0) throw new ArgumentException($"В CSV '{input}' нет обязательной колонки '{name}'. Ожидался CSV команды count.");
        return index;
    }
}
