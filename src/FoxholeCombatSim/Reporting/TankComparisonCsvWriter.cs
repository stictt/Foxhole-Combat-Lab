using System.Globalization;
using System.Text;

namespace FoxholeCombatSim.Reporting;

public static class TankComparisonCsvWriter
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static void Write(
        string path,
        IReadOnlyList<TankComparisonReportRow> rows)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(rows);

        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath)
            ?? throw new ArgumentException("Output path has no directory.", nameof(path));
        Directory.CreateDirectory(directory);

        using var writer = new StreamWriter(
            fullPath,
            append: false,
            encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        writer.WriteLine(
            "scenario," +
            "warden_tank,warden_weapons,warden_ammunition,warden_armour_percent," +
            "colonial_tank,colonial_weapons,colonial_ammunition,colonial_armour_percent," +
            "iterations,warden_wins,warden_win_percent," +
            "colonial_wins,colonial_win_percent," +
            "mutual_destructions,mutual_destruction_percent," +
            "timeouts,timeout_percent," +
            "average_duration_seconds,average_shots,average_penetrations");

        foreach (var row in rows)
        {
            var result = row.Result;
            WriteRow(
                writer,
                row.Variant.Name,
                row.Warden.Tank.Name,
                row.Warden.WeaponSummary,
                row.Warden.AmmunitionSummary,
                Number(row.Variant.WardenArmourPercent),
                row.Colonial.Tank.Name,
                row.Colonial.WeaponSummary,
                row.Colonial.AmmunitionSummary,
                Number(row.Variant.ColonialArmourPercent),
                result.Stage.Iterations.ToString(Invariant),
                result.FirstWins.ToString(Invariant),
                Number(result.FirstWinPercent),
                result.SecondWins.ToString(Invariant),
                Number(result.SecondWinPercent),
                result.MutualDestructions.ToString(Invariant),
                Number(result.MutualDestructionPercent),
                result.Timeouts.ToString(Invariant),
                Number(result.TimeoutPercent),
                Number(result.AverageDurationSeconds),
                Number(result.AverageShots),
                Number(result.AveragePenetrations));
        }
    }

    public static void Combine(
        string outputPath,
        IReadOnlyList<string> inputPaths)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentNullException.ThrowIfNull(inputPaths);

        if (inputPaths.Count == 0)
        {
            throw new ArgumentException(
                "At least one CSV input is required.",
                nameof(inputPaths));
        }

        var fullOutputPath = Path.GetFullPath(outputPath);
        var outputDirectory = Path.GetDirectoryName(fullOutputPath)
            ?? throw new ArgumentException(
                "Output path has no directory.",
                nameof(outputPath));
        Directory.CreateDirectory(outputDirectory);

        using var writer = new StreamWriter(
            fullOutputPath,
            append: false,
            encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        string? expectedHeader = null;
        var headerWasWritten = false;

        foreach (var inputPath in inputPaths)
        {
            using var reader = new StreamReader(
                Path.GetFullPath(inputPath),
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: true);
            var header = reader.ReadLine()
                ?? throw new InvalidDataException($"CSV is empty: {inputPath}");

            expectedHeader ??= header;
            if (!string.Equals(header, expectedHeader, StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"CSV header does not match: {inputPath}");
            }

            if (!headerWasWritten)
            {
                writer.WriteLine(header);
                headerWasWritten = true;
            }

            while (reader.ReadLine() is { } line)
            {
                writer.WriteLine(line);
            }
        }
    }

    private static string Number(double value) =>
        value.ToString("0.######", Invariant);

    private static void WriteRow(TextWriter writer, params string[] values)
    {
        writer.WriteLine(string.Join(',', values.Select(Escape)));
    }

    private static string Escape(string value)
    {
        if (!value.Contains(',') &&
            !value.Contains('"') &&
            !value.Contains('\r') &&
            !value.Contains('\n'))
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
