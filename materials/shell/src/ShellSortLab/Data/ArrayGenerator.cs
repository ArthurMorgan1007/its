namespace ShellSortLab.Data;

public static class ArrayGenerator
{
    public static int[] Generate(DataKind kind, int n, int seed)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Размер массива не может быть отрицательным.");
        }

        var a = new int[n];
        var rng = new Random(seed);

        switch (kind)
        {
            case DataKind.Sorted:
                for (int i = 0; i < n; i++) a[i] = i;
                break;
            case DataKind.Reversed:
                for (int i = 0; i < n; i++) a[i] = n - 1 - i;
                break;
            case DataKind.Random:
                for (int i = 0; i < n; i++) a[i] = i;
                for (int i = n - 1; i >= 1; i--)
                {
                    int j = rng.Next(0, i + 1);
                    (a[i], a[j]) = (a[j], a[i]);
                }
                break;
            case DataKind.NearlySorted:
                for (int i = 0; i < n; i++) a[i] = i;
                int k = Math.Max(1, n / 100);
                for (int swap = 0; swap < k; swap++)
                {
                    int i = rng.Next(0, n);
                    int j = rng.Next(0, n);
                    (a[i], a[j]) = (a[j], a[i]);
                }
                break;
            case DataKind.Duplicates:
                for (int i = 0; i < n; i++) a[i] = rng.Next(0, 10);
                break;
            case DataKind.RandomInt:
                for (int i = 0; i < n; i++) a[i] = rng.Next(0, 1_000_000);
                break;
            case DataKind.Interleaved:
                for (int i = 0; i < n; i++)
                {
                    a[i] = i % 2 == 0 ? i / 2 : (n + 1) / 2 + i / 2;
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
        return a;
    }
}
