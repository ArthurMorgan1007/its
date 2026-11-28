namespace ShellSortLab.Data;

public enum DataKind
{
    Sorted,
    Reversed,
    Random,
    NearlySorted,
    Duplicates,
    RandomInt,
    Interleaved
}

public static class DataKindParser
{
    public static DataKind Parse(string value) => value switch
    {
        "sorted" => DataKind.Sorted,
        "reversed" => DataKind.Reversed,
        "random" => DataKind.Random,
        "nearly-sorted" => DataKind.NearlySorted,
        "duplicates" => DataKind.Duplicates,
        "random-int" => DataKind.RandomInt,
        "interleaved" => DataKind.Interleaved,
        _ => throw new ArgumentException($"Неизвестный тип данных '{value}'. Доступны: sorted, reversed, random, nearly-sorted, duplicates, random-int, interleaved.")
    };

    public static string ToCliName(DataKind kind) => kind switch
    {
        DataKind.Sorted => "sorted",
        DataKind.Reversed => "reversed",
        DataKind.Random => "random",
        DataKind.NearlySorted => "nearly-sorted",
        DataKind.Duplicates => "duplicates",
        DataKind.RandomInt => "random-int",
        DataKind.Interleaved => "interleaved",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
