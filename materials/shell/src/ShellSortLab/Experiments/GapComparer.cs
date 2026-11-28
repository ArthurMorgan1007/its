using System.Globalization;
using ShellSortLab.Cli;
using ShellSortLab.Gaps;

namespace ShellSortLab.Experiments;

public static class GapComparer
{
    public static int Run(string[] args)
    {
        var options = Options.Parse(args);
        options.EnsureKnown("--seq", "--n", "--list");
        string name = options.Required("--seq");
        int n = options.Int("--n", 0, 1);
        if (!args.Contains("--n")) throw new ArgumentException("Обязательный аргумент --n не указан.");
        int[] expected = GapPreparation.Prepare(name, n);
        int[] actual = ParseList(options.Required("--list"));

        int common = Math.Min(expected.Length, actual.Length);
        for (int i = 0; i < common; i++)
        {
            if (expected[i] != actual[i])
            {
                Console.WriteLine($"Первая позиция расхождения: {i + 1}; ожидалось {expected[i]}, получено {actual[i]}.");
                return 1;
            }
        }
        if (expected.Length != actual.Length)
        {
            string detail = expected.Length > actual.Length
                ? $"ожидалось {expected[common]}, в присланном списке шаг отсутствует"
                : $"прислан лишний шаг {actual[common]}, ожидался конец списка";
            Console.WriteLine($"Первая позиция расхождения: {common + 1}; {detail}.");
            return 1;
        }
        Console.WriteLine("совпадает");
        return 0;
    }

    private static int[] ParseList(string text)
    {
        string trimmed = text.Trim();
        if (trimmed.StartsWith('[') || trimmed.EndsWith(']'))
        {
            if (!trimmed.StartsWith('[') || !trimmed.EndsWith(']'))
                throw new ArgumentException("Квадратные скобки вокруг списка должны быть парными.");
            trimmed = trimmed[1..^1];
        }
        string[] tokens = trimmed.Split(new[] { ',', ';', ' ', '\t', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0) throw new ArgumentException("Список шагов пуст.");
        var result = new int[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!int.TryParse(tokens[i], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out result[i]))
                throw new ArgumentException($"Элемент '{tokens[i]}' на позиции {i + 1} не является целым числом.");
        }
        return result;
    }
}
