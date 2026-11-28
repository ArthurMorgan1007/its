namespace ShellSortLab.Checks;

public sealed record ExpectedCase(string Name, int N, int[] Gaps);

public static class Expected
{
    public static readonly ExpectedCase[] TeamCases =
    {
        new("hibbard", 20, new[] { 15, 7, 3, 1 }),
        new("hibbard", 1000, new[] { 511, 255, 127, 63, 31, 15, 7, 3, 1 }),
        new("knuth", 100, new[] { 40, 13, 4, 1 }),
        new("knuth", 1000, new[] { 364, 121, 40, 13, 4, 1 }),
        new("sedgewick", 120, new[] { 109, 41, 19, 5, 1 }),
        new("sedgewick", 1000, new[] { 929, 505, 209, 109, 41, 19, 5, 1 }),
        new("ciura", 4000, new[] { 1750, 701, 301, 132, 57, 23, 10, 4, 1 }),
        new("ciura", 20000, new[] { 19930, 8858, 3937, 1750, 701, 301, 132, 57, 23, 10, 4, 1 }),
        new("lee", 1000, new[] { 516, 230, 102, 45, 20, 9, 4, 1 }),
        new("liu", 1000, new[] { 585, 300, 116, 47, 20, 8, 3, 1 }),
        new("fibprod", 1000, new[] { 714, 273, 104, 40, 15, 6, 2, 1 }),
        new("primes", 20, new[] { 19, 17, 13, 11, 7, 5, 3, 2, 1 })
    };
}
