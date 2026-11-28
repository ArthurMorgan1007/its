namespace ShellSortLab.Gaps;

public static class GapPreparation
{
    public static int[] Prepare(string name, int n)
    {
        if (n <= 1)
        {
            return Array.Empty<int>();
        }
        List<long> candidates = GapRegistry.Generate(name, n);
        return PrepareCandidates(name, candidates, n);
    }

    public static int[] PrepareCandidates(string name, List<long> candidates, int n)
    {
        if (n <= 1)
        {
            return Array.Empty<int>();
        }

        SortedSet<long> sorted = new SortedSet<long>();
        for (int i = 0; i < candidates.Count; i++)
        {
            long candidate = candidates[i];
            if (candidate >= 1 && candidate < n)
            {
                sorted.Add(candidate);
            }
        }

        if (!sorted.Contains(1))
        {
            throw new InvalidOperationException(
                $"Последовательность '{name}' при n = {n} не содержит шаг 1. " +
                "Массив не будет отсортирован. Проверьте правило генерации");
        }

        int[] result = new int[sorted.Count];
        int index = sorted.Count - 1;
        foreach (long gap in sorted)
        {
            result[index] = (int)gap;
            index--;
        }
        Validate(result, n);
        return result;
    }

    public static void Validate(int[] gaps, int n)
    {
        if (n <= 1)
        {
            if (gaps.Length != 0)
            {
                throw new InvalidOperationException($"Для n = {n} список шагов должен быть пустым.");
            }
            return;
        }

        if (gaps.Length == 0 || gaps[^1] != 1)
        {
            throw new InvalidOperationException($"При n = {n} последний шаг обязан быть равен 1.");
        }

        for (int i = 0; i < gaps.Length; i++)
        {
            if (gaps[i] < 1 || gaps[i] >= n)
            {
                throw new InvalidOperationException($"Шаг {gaps[i]} не лежит в диапазоне 1..n-1 при n = {n}.");
            }
            if (i > 0 && gaps[i - 1] <= gaps[i])
            {
                throw new InvalidOperationException("Шаги должны строго убывать и не повторяться.");
            }
        }
    }
}
