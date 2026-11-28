using ShellSortLab.Data;
using ShellSortLab.Gaps;
using ShellSortLab.Sorting;

namespace ShellSortLab.Checks;

public sealed class SelfCheck
{
    private sealed record CounterCase(int[] Array, int[] Gaps, long Comparisons, long Writes, string Hint);

    private static readonly CounterCase[] CounterCases =
    {
        new(new[] { 1, 2, 3 }, new[] { 1 }, 2, 0, "постановка без сдвига не должна становиться записью"),
        new(new[] { 2, 1 }, new[] { 1 }, 1, 2, "проверьте учёт постановки после сдвига"),
        new(new[] { 3, 2, 1 }, new[] { 1 }, 3, 5, "возможно, вы считаете что-то кроме a[j - gap] > temp")
    };

    private int _failures;
    private int _notImplemented;

    public static int Run() => new SelfCheck().Execute();

    public static bool CountersImplemented()
    {
        foreach (CounterCase test in CounterCases)
        {
            int[] copy = (int[])test.Array.Clone();
            ShellSort.ResetCounters();
            ShellSort.SortCounted(copy, test.Gaps);
            if (ShellSort.Comparisons != test.Comparisons || ShellSort.Writes != test.Writes) return false;
        }
        return true;
    }

    private int Execute()
    {
        Console.WriteLine("Самопроверка ShellSortLab — судья по этапам");

        Console.WriteLine("\n=== 1. Счётчики ===");
        Console.WriteLine("Если группа красная, сверьте фактические значения со словесными правилами PROTOCOL.md.");
        foreach (CounterCase test in CounterCases)
        {
            Check($"Счётчики: ({string.Join(", ", test.Array)}), gaps = [{string.Join(' ', test.Gaps)}]", () =>
            {
                int[] copy = (int[])test.Array.Clone();
                ShellSort.ResetCounters();
                ShellSort.SortCounted(copy, test.Gaps);
                Require(ShellSort.Comparisons == test.Comparisons && ShellSort.Writes == test.Writes,
                    $"Сравнений {ShellSort.Comparisons}, ожидалось {test.Comparisons}; записей {ShellSort.Writes}, ожидалось {test.Writes} — {test.Hint}.");
            });
        }
        Check("SortCounted и SortPlain дают одинаковый массив", () =>
        {
            int[] counted = { 4, 1, 4, 2, 1, 3 };
            int[] plain = (int[])counted.Clone();
            ShellSort.ResetCounters();
            ShellSort.SortCounted(counted, new[] { 2, 1 });
            ShellSort.SortPlain(plain, new[] { 2, 1 });
            Require(counted.AsSpan().SequenceEqual(plain), "Массивы после двух версий ядра различаются.");
        });
        bool countersOk = CountersImplemented();

        Console.WriteLine("\n=== 2. Делители 2 и 3 ===");
        if (!countersOk)
        {
            Console.WriteLine("Сначала исправьте счётчики");
        }
        else
        {
            Console.WriteLine("Если группа красная, проверьте полный список кандидатов и ожидаемый порядок шагов.");
            CheckExpected("div2", 20, new[] { 10, 5, 2, 1 });
            CheckExpected("div2", 2, new[] { 1 });
            CheckExpected("div2", 1, Array.Empty<int>());
            CheckExpected("div3", 1000, new[] { 333, 111, 37, 12, 4, 1 });
            CheckExpected("div3", 16000, new[] { 5333, 1777, 592, 197, 65, 21, 7, 2, 1 });
            CheckExpected("div3", 16384, new[] { 5461, 1820, 606, 202, 67, 22, 7, 2, 1 });
            CheckExpected("div3", 2, new[] { 1 });
            Check("Корректность ядра: div2", () => CheckCore("div2"));
            Check("Корректность ядра: div3", () => CheckCore("div3"));
            CheckInterleavedCounters("div2", 140033, 131327);
            CheckInterleavedCounters("div3", 11268, 7402);
            CheckPreparation();
            Check("Генераторы массивов", CheckGenerators);
        }

        Console.WriteLine("\n=== 3. Ваша последовательность ===");
        Console.WriteLine("Если группа красная, сравните шаги с Expected.cs и проверьте сортировку на краевых случаях.");
        Check("Пример ExampleFixed", () => CheckCore("example"));
        string[] teamNames = { "hibbard", "knuth", "sedgewick", "ciura", "lee", "liu", "fibprod", "primes", "custom" };
        foreach (string name in teamNames)
        {
            try
            {
                GapPreparation.Prepare(name, 20);
            }
            catch (NotImplementedException)
            {
                _notImplemented++;
                Console.WriteLine($"[НЕ РЕАЛИЗОВАНО] {name}");
                continue;
            }
            catch (Exception ex)
            {
                Fail(name, ex);
                continue;
            }
            Check($"Корректность: {name}", () => CheckCore(name));
            foreach (ExpectedCase test in Expected.TeamCases.Where(x => x.Name == name))
            {
                CheckExpected(name, test.N, test.Gaps);
            }
        }
        if (GapRegistry.GetNames().Contains("tokuda"))
        {
            Check("Корректность: tokuda", () => CheckCore("tokuda"));
            CheckExpected("tokuda", 1200, new[] { 1182, 525, 233, 103, 46, 20, 9, 4, 1 });
        }
        Check("Командные проверки", TeamChecks.Run);

        Console.WriteLine($"\nИтог: FAIL = {_failures}; НЕ РЕАЛИЗОВАНО = {_notImplemented}");
        return _failures == 0 ? 0 : 1;
    }

    private void CheckInterleavedCounters(string name, long expectedComparisons, long expectedWrites)
    {
        Check($"interleaved, n = 1024: {name}", () =>
        {
            int[] a = ArrayGenerator.Generate(DataKind.Interleaved, 1024, 11);
            int[] gaps = GapPreparation.Prepare(name, a.Length);
            ShellSort.ResetCounters();
            ShellSort.SortCounted(a, gaps);
            Require(ShellSort.Comparisons == expectedComparisons && ShellSort.Writes == expectedWrites,
                $"Получено сравнений {ShellSort.Comparisons}, ожидалось {expectedComparisons}; записей {ShellSort.Writes}, ожидалось {expectedWrites}.");
        });
    }

    private void CheckExpected(string name, int n, int[] expected)
    {
        Check($"{name}, n = {n}", () =>
        {
            int[] actual = GapPreparation.Prepare(name, n);
            Require(actual.AsSpan().SequenceEqual(expected),
                "Ожидалось: " + string.Join(' ', expected) + "; получено: " + string.Join(' ', actual));
        });
    }

    private void CheckCore(string name)
    {
        var cases = new List<int[]>
        {
            Array.Empty<int>(), new[] { 1 }, new[] { 1, 2 }, new[] { 2, 1 },
            new[] { 1, 2, 3, 4, 5 }, new[] { 5, 4, 3, 2, 1 }, new[] { 7, 7, 7, 7 },
            new[] { 4, 1, 4, 2, 1, 3 }, new[] { 0, -1, 5, -8, 0, 2 },
            new[] { int.MinValue, int.MaxValue }, new[] { int.MaxValue, int.MinValue },
            new[] { int.MaxValue, 0, int.MinValue, int.MaxValue, -1, int.MinValue }
        };
        for (int n = 0; n <= 50; n++)
        {
            for (int seed = 1; seed <= 5; seed++) cases.Add(ArrayGenerator.Generate(DataKind.Random, n, seed));
        }
        cases.Add(ArrayGenerator.Generate(DataKind.RandomInt, 1000, 17));
        cases.Add(ArrayGenerator.Generate(DataKind.Duplicates, 1000, 17));
        foreach (int[] original in cases) CheckBoth(name, original);
    }

    private static void CheckBoth(string name, int[] original)
    {
        int n = original.Length;
        int[] gaps = GapPreparation.Prepare(name, n);
        GapPreparation.Validate(gaps, n);
        int[] expected = (int[])original.Clone();
        Array.Sort(expected);
        int[] counted = (int[])original.Clone();
        int[] plain = (int[])original.Clone();
        ShellSort.ResetCounters();
        ShellSort.SortCounted(counted, gaps);
        ShellSort.SortPlain(plain, gaps);
        Require(counted.AsSpan().SequenceEqual(expected), $"SortCounted: {name}, n = {n}");
        Require(plain.AsSpan().SequenceEqual(expected), $"SortPlain: {name}, n = {n}");
        Require(counted.AsSpan().SequenceEqual(plain), $"Версии ядра разошлись: {name}, n = {n}");
    }

    private void CheckPreparation()
    {
        Check("Отсутствие шага 1 вызывает понятное исключение", () =>
        {
            try
            {
                List<long> candidates = new List<long> { 2, 4, 8 };
                GapPreparation.PrepareCandidates("missing-one", candidates, 20);
                throw new InvalidOperationException("Ожидалось InvalidOperationException из-за отсутствия 1.");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("не содержит шаг 1", StringComparison.Ordinal))
            {
                // Ожидаемое исключение получено.
            }
        });
        Check("Подготовка удаляет повторы и шаги >= n", () =>
        {
            List<long> candidates = new List<long> { 8, 4, 8, 20, 3, 1, 1, -2 };
            int[] actual = GapPreparation.PrepareCandidates("dirty", candidates, 10);
            Require(actual.AsSpan().SequenceEqual(new[] { 8, 4, 3, 1 }), "Получено: " + string.Join(' ', actual));
        });
    }

    private static void CheckGenerators()
    {
        const int n = 1000;
        int[] random = ArrayGenerator.Generate(DataKind.Random, n, 11);
        int[] sortedCopy = (int[])random.Clone();
        Array.Sort(sortedCopy);
        Require(sortedCopy.AsSpan().SequenceEqual(Enumerable.Range(0, n).ToArray()), "random не является перестановкой.");
        Require(random.AsSpan().SequenceEqual(ArrayGenerator.Generate(DataKind.Random, n, 11)), "Одинаковый seed дал разные массивы.");
        Require(!random.AsSpan().SequenceEqual(ArrayGenerator.Generate(DataKind.Random, n, 29)), "Разные seed дали одинаковые массивы.");

        int k = Math.Max(1, n / 100);
        int[] nearly = ArrayGenerator.Generate(DataKind.NearlySorted, n, 11);
        int changed = nearly.Select((value, index) => value == index ? 0 : 1).Sum();
        Require(changed <= 2 * k, "nearly-sorted отличается более чем в 2k позициях.");
        Require(ArrayGenerator.Generate(DataKind.Duplicates, n, 11).All(x => x >= 0 && x < 10), "duplicates вне диапазона.");
        Require(ArrayGenerator.Generate(DataKind.RandomInt, n, 11).All(x => x >= 0 && x < 1_000_000), "random-int вне диапазона.");

        for (int size = 0; size <= 50; size++)
        {
            int[] interleaved = ArrayGenerator.Generate(DataKind.Interleaved, size, 11);
            Array.Sort(interleaved);
            Require(interleaved.AsSpan().SequenceEqual(Enumerable.Range(0, size).ToArray()), $"interleaved не перестановка при n = {size}.");
        }
        int[] example = ArrayGenerator.Generate(DataKind.Interleaved, 8, 11);
        Require(example.AsSpan().SequenceEqual(new[] { 0, 4, 1, 5, 2, 6, 3, 7 }), "interleaved при n = 8 не совпал с примером.");
    }

    private void Check(string label, Action action)
    {
        // Лямбды в вызывающем коде позволяют единообразно перехватить ошибку каждой проверки.
        try
        {
            action();
            Console.WriteLine($"[OK] {label}");
        }
        catch (NotImplementedException)
        {
            _notImplemented++;
            Console.WriteLine($"[НЕ РЕАЛИЗОВАНО] {label}");
        }
        catch (Exception ex)
        {
            Fail(label, ex);
        }
    }

    private void Fail(string label, Exception ex)
    {
        _failures++;
        Console.WriteLine($"[FAIL] {label}: {ex.Message}");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
