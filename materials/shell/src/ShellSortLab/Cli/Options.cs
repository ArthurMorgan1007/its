using System.Globalization;

namespace ShellSortLab.Cli;

public sealed class Options
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);

    public static Options Parse(string[] args, params string[] flagNames)
    {
        var result = new Options();
        var flags = new HashSet<string>(flagNames, StringComparer.Ordinal);
        for (int i = 0; i < args.Length; i++)
        {
            string name = args[i];
            if (!name.StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Неожиданный аргумент '{name}'. Используйте --help.");
            }
            if (flags.Contains(name))
            {
                result._flags.Add(name);
                continue;
            }
            if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Для аргумента '{name}' не указано значение.");
            }
            if (!result._values.TryAdd(name, args[++i]))
            {
                throw new ArgumentException($"Аргумент '{name}' указан дважды.");
            }
        }
        return result;
    }

    public void EnsureKnown(params string[] names)
    {
        var known = new HashSet<string>(names, StringComparer.Ordinal);
        foreach (string name in _values.Keys.Concat(_flags))
        {
            if (!known.Contains(name))
            {
                throw new ArgumentException($"Неизвестный аргумент '{name}'. Используйте --help.");
            }
        }
    }

    public string Required(string name)
    {
        if (!_values.TryGetValue(name, out string? value) || string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Обязательный аргумент {name} не указан.");
        }
        return value;
    }

    public string String(string name, string defaultValue) =>
        _values.TryGetValue(name, out string? value) ? value : defaultValue;

    public int Int(string name, int defaultValue, int minimum = 0)
    {
        if (!_values.TryGetValue(name, out string? value)) return defaultValue;
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed) || parsed < minimum)
        {
            throw new ArgumentException($"Аргумент {name} должен быть целым числом не меньше {minimum}; получено '{value}'.");
        }
        return parsed;
    }

    public int[] IntList(string name, int[] defaults, int minimum = 1)
    {
        if (!_values.TryGetValue(name, out string? value)) return defaults;
        string[] parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0) throw new ArgumentException($"Список {name} пуст.");
        var result = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out result[i]) || result[i] < minimum)
            {
                throw new ArgumentException($"В списке {name} все значения должны быть целыми числами не меньше {minimum}.");
            }
        }
        return result;
    }

    public bool Flag(string name) => _flags.Contains(name);
}
