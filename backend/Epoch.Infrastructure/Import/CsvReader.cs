namespace Epoch.Infrastructure.Import;

/// <summary>
/// Minimal RFC 4180 CSV parser: handles quoted fields, escaped quotes (""),
/// and commas or newlines inside quotes — the counterpart to the quoting done
/// by the export writer. Returns rows of string fields; empty lines are skipped.
/// </summary>
internal static class CsvReader
{
    public static List<List<string>> Parse(string content)
    {
        var rows = new List<List<string>>();
        var field = new System.Text.StringBuilder();
        var row = new List<string>();
        var inQuotes = false;
        var fieldStarted = false;

        for (var i = 0; i < content.Length; i++)
        {
            var c = content[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }

                continue;
            }

            switch (c)
            {
                case '"':
                    inQuotes = true;
                    fieldStarted = true;
                    break;
                case ',':
                    row.Add(field.ToString());
                    field.Clear();
                    fieldStarted = true;
                    break;
                case '\r':
                    break;
                case '\n':
                    EndRow(rows, row, field, fieldStarted);
                    row = new List<string>();
                    field.Clear();
                    fieldStarted = false;
                    break;
                default:
                    field.Append(c);
                    fieldStarted = true;
                    break;
            }
        }

        EndRow(rows, row, field, fieldStarted);
        return rows;
    }

    private static void EndRow(List<List<string>> rows, List<string> row, System.Text.StringBuilder field, bool fieldStarted)
    {
        // Only flush a row that actually held content, so trailing newlines don't
        // produce a spurious empty row.
        if (row.Count == 0 && field.Length == 0 && !fieldStarted)
        {
            return;
        }

        row.Add(field.ToString());
        rows.Add(row);
    }
}
