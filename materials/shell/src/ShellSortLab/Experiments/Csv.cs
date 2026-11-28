using System.Globalization;
using System.Text;

namespace ShellSortLab.Experiments;

public static class Csv
{
    public static string Escape(object? value)
    {
        string text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        if (text.Contains(',') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
        {
            return '"' + text.Replace("\"", "\"\"") + '"';
        }
        return text;
    }

    public static string Line(params object?[] values) => string.Join(',', values.Select(Escape));

    public static string[] ParseLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else if (c == '"') quoted = false;
                else current.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else current.Append(c);
        }
        if (quoted) throw new ArgumentException("В CSV не закрыта кавычка.");
        fields.Add(current.ToString());
        return fields.ToArray();
    }

    public static string UniquePath(string desiredPath)
    {
        string? directory = Path.GetDirectoryName(desiredPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        if (!File.Exists(desiredPath)) return desiredPath;

        string stem = Path.GetFileNameWithoutExtension(desiredPath);
        string extension = Path.GetExtension(desiredPath);
        for (int suffix = 2; ; suffix++)
        {
            string candidate = Path.Combine(directory ?? "", $"{stem}_{suffix}{extension}");
            if (!File.Exists(candidate)) return candidate;
        }
    }

    public static void WriteNew(string desiredPath, IEnumerable<string> lines, out string actualPath)
    {
        actualPath = UniquePath(desiredPath);
        File.WriteAllLines(actualPath, lines, new UTF8Encoding(false));
    }

    public static string Timestamp() => DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
}
