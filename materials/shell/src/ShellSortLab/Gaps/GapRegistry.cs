namespace ShellSortLab.Gaps;

public static class GapRegistry
{
    private static readonly string[] Names =
    {
        "div2", "div3", "example", "hibbard", "knuth", "sedgewick",
        "ciura", "lee", "liu", "fibprod", "primes", "custom"
    };

    public static string[] GetNames()
    {
        return (string[])Names.Clone();
    }

    public static string[] GetMany(string commaSeparatedNames)
    {
        string[] names = commaSeparatedNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (names.Length == 0)
        {
            throw new ArgumentException("Укажите хотя бы одну последовательность через --seq.");
        }
        for (int i = 0; i < names.Length; i++)
        {
            GetRule(names[i]);
        }
        return names;
    }

    public static List<long> Generate(string name, int n)
    {
        if (name == "div2") return Div2.Generate(n);
        if (name == "div3") return Div3.Generate(n);
        if (name == "example") return ExampleFixed.Generate(n);
        if (name == "hibbard") return Hibbard.Generate(n);
        if (name == "knuth") return Knuth.Generate(n);
        if (name == "sedgewick") return Sedgewick1986.Generate(n);
        if (name == "ciura") return Ciura.Generate(n);
        if (name == "lee") return Lee2021.Generate(n);
        if (name == "liu") return Liu2026.Generate(n);
        if (name == "fibprod") return FibonacciProducts.Generate(n);
        if (name == "primes") return PrimesWithOne.Generate(n);
        if (name == "custom") return Custom.Generate(n);
        throw new ArgumentException($"Неизвестная последовательность '{name}'. Доступны: {string.Join(", ", Names)}.");
    }

    public static string GetRule(string name)
    {
        if (name == "div2") return "h = ⌊n / 2⌋; далее делим шаг на 2; явно добавляем 1";
        if (name == "div3") return "h = ⌊n / 3⌋; далее делим шаг на 3; явно добавляем 1";
        if (name == "example") return "пример: кандидаты 5, 3, 1";
        if (name == "hibbard") return "hₖ = 2ᵏ − 1, k ≥ 1; оставляем h < n";
        if (name == "knuth") return "h₀ = 1; hₖ₊₁ = 3hₖ + 1; останавливаемся на первом h ≥ n";
        if (name == "sedgewick") return "две серии: 9·4ᵏ − 9·2ᵏ + 1 (k ≥ 0) и 4ᵏ − 3·2ᵏ + 1 (k ≥ 2)";
        if (name == "ciura") return "1, 4, 10, 23, 57, 132, 301, 701, 1750; далее h = h·9/4";
        if (name == "lee") return "hₖ = ⌈(γᵏ − 1)/(γ − 1)⌉, γ = 2.243609061420001, k ≥ 1";
        if (name == "liu") return "фиксированный список Liu";
        if (name == "fibprod") return "произведения соседних чисел Фибоначчи";
        if (name == "primes") return "1 и все простые числа p < n";
        if (name == "custom") return "собственное правило команды H";
        throw new ArgumentException($"Неизвестная последовательность '{name}'. Доступны: {string.Join(", ", Names)}.");
    }
}
