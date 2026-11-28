using ShellSortLab.Checks;
using ShellSortLab.Cli;
using ShellSortLab.Data;
using ShellSortLab.Experiments;
using ShellSortLab.Gaps;
using ShellSortLab.Sorting;

namespace ShellSortLab;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "--help" or "-h")
        {
            PrintHelp();
            return args.Length == 0 ? 2 : 0;
        }

        string[] rest = args.Skip(1).ToArray();
        try
        {
            return args[0] switch
            {
                "selfcheck" => SelfCheck.Run(),
                "control" => Control(rest),
                "gaps" => Gaps(rest),
                "export-arrays" => ArrayExporter.Run(rest),
                "compare-gaps" => GapComparer.Run(rest),
                "count" => CountExperiment.Run(rest),
                "table" => TeamResults.Table(rest),
                "time" => TimeExperiment.Run(rest),
                "summarize" => Summarizer.Run(rest),
                "count-file" => CountFile(rest),
                _ => UnknownCommand(args[0])
            };
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine("Ошибка аргументов: " + ex.Message);
            return 2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Ошибка: " + ex.Message);
            return 1;
        }
    }

    private static int Control(string[] args)
    {
        if (args.Length != 0) throw new ArgumentException("Команда control не принимает аргументов.");
        if (!SelfCheck.CountersImplemented())
        {
            Console.WriteLine("Счётчики не реализованы: сначала selfcheck, группа «Счётчики»");
            return 1;
        }
        const int n = 32;
        const int seed = 11;
        int[] gaps = { 16, 8, 4, 2, 1 };
        int[] original = ArrayGenerator.Generate(DataKind.Random, n, seed);
        int[] copy = (int[])original.Clone();
        ShellSort.ResetCounters();
        ShellSort.SortCounted(copy, gaps);
        long checksum = ArrayExporter.Checksum(original);
        Console.WriteLine("Контрольный запуск: random, n = 32, seed = 11, gaps = 16 8 4 2 1");
        Console.WriteLine("Первые 8 элементов исходного массива: " + string.Join(' ', original.Take(8)));
        Console.WriteLine("Контрольная сумма исходного массива: " + checksum);
        Console.WriteLine("Сравнения: " + ShellSort.Comparisons);
        Console.WriteLine("Записи: " + ShellSort.Writes);
        Console.WriteLine("Массив отсортирован: " + (IsSorted(copy) ? "да" : "нет"));
        return IsSorted(copy) ? 0 : 1;
    }

    private static int Gaps(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--seq", "--n");
        string name = options.Required("--seq");
        int n = options.Int("--n", 0, 0);
        if (!_hasN(args)) throw new ArgumentException("Обязательный аргумент --n не указан.");
        Console.WriteLine("Правило: " + GapRegistry.GetRule(name));
        Console.WriteLine("Шаги в порядке выполнения: " + string.Join(' ', GapPreparation.Prepare(name, n)));
        return 0;
    }

    private static int CountFile(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--file", "--seq");
        string file = options.Required("--file");
        string[] names = GapRegistry.GetMany(options.Required("--seq"));
        string[] tokens = File.ReadAllText(file).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var original = new int[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!int.TryParse(tokens[i], out original[i]))
            {
                throw new ArgumentException($"Элемент '{tokens[i]}' не является целым числом.");
            }
        }
        int[] expected = (int[])original.Clone();
        Array.Sort(expected);
        if (!expected.AsSpan().SequenceEqual(Enumerable.Range(0, original.Length).ToArray()))
        {
            throw new ArgumentException($"Файл должен содержать перестановку 0..{original.Length - 1}: каждое число ровно один раз, без пропусков и повторов.");
        }
        foreach (string name in names)
        {
            int[] copy = (int[])original.Clone();
            int[] gaps = GapPreparation.Prepare(name, original.Length);
            GapPreparation.Validate(gaps, original.Length);
            ShellSort.ResetCounters();
            ShellSort.SortCounted(copy, gaps);
            Console.WriteLine($"{name}: gaps = {string.Join(' ', gaps)}; сравнения = {ShellSort.Comparisons}; записи = {ShellSort.Writes}; отсортировано = {(IsSorted(copy) ? "да" : "нет")}");
        }
        return 0;
    }

    private static bool _hasN(string[] args) => args.Any(x => x == "--n");

    private static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++) if (a[i - 1] > a[i]) return false;
        return true;
    }

    private static int UnknownCommand(string command)
    {
        Console.Error.WriteLine($"Неизвестная команда '{command}'. Используйте --help.");
        return 2;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("ShellSortLab — исследование последовательностей шагов сортировки Шелла");
        Console.WriteLine();
        Console.WriteLine("  selfcheck");
        Console.WriteLine("      Проверить счётчики, шаги и генераторы. НЕ РЕАЛИЗОВАНО — не ошибка.");
        Console.WriteLine("  control");
        Console.WriteLine("      Фиксированный контрольный запуск: random, n = 32, seed = 11.");
        Console.WriteLine("  gaps --seq <имя> --n <n>");
        Console.WriteLine("      Показать правило и шаги в порядке выполнения.");
        Console.WriteLine("  export-arrays --data random --n 50000 --seeds 11,29,47 --out <путь.json>");
        Console.WriteLine("      Выгрузить массивы и контрольные суммы в JSON.");
        Console.WriteLine("  compare-gaps --seq <имя> --n 50000 --list \"<список>\"");
        Console.WriteLine("      Напечатать «совпадает» или первую позицию расхождения списков.");
        Console.WriteLine("  count --data <тип> --seq <имена>");
        Console.WriteLine("      [--sizes 1024,4096,16384,65536] [--seeds 11,29,47] [--out путь]");
        Console.WriteLine("      Подсчитать сравнения и записи; типы: sorted, reversed, random, nearly-sorted, duplicates, random-int, interleaved.");
        Console.WriteLine("  table --team <A-H> [--in <csv>] [--out <tsv>]");
        Console.WriteLine("      Перенести строки count CSV в TSV команды без пересчёта.");
        Console.WriteLine("  time --data <тип> --seq <имена>");
        Console.WriteLine("      [--sizes ...] [--seeds ...] [--warmups 1] [--repeats 5] [--out путь] [--allow-debug]");
        Console.WriteLine("      Измерить время SortPlain; обычно запускать только в Release.");
        Console.WriteLine("  count-file --file <путь> --seq <имена>");
        Console.WriteLine("      Подсчёт на перестановке 0..n-1 из текстового файла.");
    }
}
