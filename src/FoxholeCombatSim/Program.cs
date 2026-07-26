using System.Globalization;
using System.Text;
using FoxholeCombatSim.Data;
using FoxholeCombatSim.Domain;
using FoxholeCombatSim.Reporting;
using FoxholeCombatSim.Simulation;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var iterations = ReadIterations(args, defaultValue: 10_000);
var tankFilter = ReadTankFilter(args);
var opponentFilter = ReadStringOption(args, "--opponent");
var excludedColonialAmmunition =
    ReadStringOption(args, "--exclude-colonial-ammo");
var wardens = FilterTanks(TankCatalog.Wardens, tankFilter)
    .Select(TankCombatLoadout.Full)
    .ToArray();

if (wardens.Length == 0)
{
    throw new ArgumentException($"Warden tank not found: {tankFilter}");
}

var colonials = FilterTanks(TankCatalog.Colonials, opponentFilter)
    .Select(tank => ExcludeAmmunition(
        tank,
        excludedColonialAmmunition))
    .Select(TankCombatLoadout.Full)
    .ToArray();

if (colonials.Length == 0)
{
    throw new ArgumentException($"Colonial tank not found: {opponentFilter}");
}
var variants = new[]
{
    new ArmourComparisonVariant(
        Name: "Оба танка: 100% брони",
        WardenArmourPercent: 100,
        ColonialArmourPercent: 100),
    new ArmourComparisonVariant(
        Name: "Warden: 100%, Colonial: 60% брони",
        WardenArmourPercent: 100,
        ColonialArmourPercent: 60),
    new ArmourComparisonVariant(
        Name: "Оба танка: 60% брони",
        WardenArmourPercent: 60,
        ColonialArmourPercent: 60)
};

Console.WriteLine("Foxhole Combat Research — отчёт Colonial против Warden");
Console.WriteLine($"Танков Warden: {wardens.Length}");
Console.WriteLine($"Противников Colonial: {colonials.Length}");
Console.WriteLine($"Состояний брони: {variants.Length}");
Console.WriteLine($"Симуляций на состояние: {iterations:N0}");
Console.WriteLine(
    $"Всего боёв: " +
    $"{wardens.Length * colonials.Length * variants.Length * iterations:N0}");
Console.WriteLine("Дистанция: 30 м; угловой бонус: 0–5 п.п.; тик: 1 с");
Console.WriteLine();

var projectRoot = FindProjectRoot();
var outputRoot = ReadOutputRoot(
    args,
    Path.Combine(projectRoot, "results", "warden"));
var allRows = new List<TankComparisonReportRow>(
    wardens.Length * colonials.Length * variants.Length);

for (var wardenIndex = 0; wardenIndex < wardens.Length; wardenIndex++)
{
    var warden = wardens[wardenIndex];
    Console.WriteLine(
        $"[{wardenIndex + 1}/{wardens.Length}] {warden.Tank.Name} — " +
        $"{warden.WeaponSummary}");

    var rows = WardenComparisonReportRunner.Run(
        warden,
        colonials,
        variants,
        iterations: iterations,
        distanceMetres: 30,
        angleBonusRangePercent: new DoubleRange(0, 5),
        grantLongerRangeOpeningShot: true,
        tickSeconds: 1,
        maximumDuelDurationSeconds: 300,
        baseRandomSeed: 26_072_026 + wardenIndex * 10_000);
    allRows.AddRange(rows);

    var tankDirectory = Path.Combine(
        outputRoot,
        SanitizePathSegment(warden.Tank.Name));
    var tankReportPath = Path.Combine(tankDirectory, "win-rates.csv");
    TankComparisonCsvWriter.Write(tankReportPath, rows);
    PrintCompactResult(rows);
}

var allTankReportPaths = TankCatalog.Wardens
    .Select(tank => Path.Combine(
        outputRoot,
        SanitizePathSegment(tank.Name),
        "win-rates.csv"))
    .ToArray();
var combinedReportPath = Path.Combine(outputRoot, "all-win-rates.csv");
var combinedWasWritten =
    tankFilter is null &&
    opponentFilter is null &&
    excludedColonialAmmunition is null &&
    allTankReportPaths.All(File.Exists);

if (combinedWasWritten)
{
    TankComparisonCsvWriter.Combine(combinedReportPath, allTankReportPaths);
}

Console.WriteLine();
Console.WriteLine($"Создано отдельных отчётов: {wardens.Length}");
Console.WriteLine(combinedWasWritten
    ? $"Общий CSV: {combinedReportPath}"
    : "Общий CSV не обновлён: ещё не все индивидуальные отчёты существуют.");
return;

static void PrintCompactResult(IReadOnlyList<TankComparisonReportRow> rows)
{
    var fullArmourRows = rows
        .Where(row =>
            row.Variant.WardenArmourPercent == 100 &&
            row.Variant.ColonialArmourPercent == 100)
        .ToArray();
    var averageWinPercent = fullArmourRows.Average(
        row => row.Result.FirstWinPercent);
    var strongestOpponent = fullArmourRows.MinBy(
        row => row.Result.FirstWinPercent)!;

    Console.WriteLine(
        $"    Средняя победа при 100/100: {averageWinPercent:0.00}% | " +
        $"самый сложный противник: {strongestOpponent.Colonial.Tank.CommonName} " +
        $"({strongestOpponent.Result.FirstWinPercent:0.00}% побед Warden)");
}

static int ReadIterations(string[] arguments, int defaultValue)
{
    for (var index = 0; index < arguments.Length; index++)
    {
        if (arguments[index] == "--iterations" &&
            index + 1 < arguments.Length &&
            int.TryParse(arguments[index + 1], out var separatedValue) &&
            separatedValue > 0)
        {
            return separatedValue;
        }

        const string prefix = "--iterations=";
        if (arguments[index].StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(arguments[index][prefix.Length..], out var inlineValue) &&
            inlineValue > 0)
        {
            return inlineValue;
        }
    }

    return defaultValue;
}

static string ReadOutputRoot(string[] arguments, string defaultValue)
{
    for (var index = 0; index < arguments.Length; index++)
    {
        if (arguments[index] == "--output" && index + 1 < arguments.Length)
        {
            return Path.GetFullPath(arguments[index + 1]);
        }

        const string prefix = "--output=";
        if (arguments[index].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return Path.GetFullPath(arguments[index][prefix.Length..]);
        }
    }

    return Path.GetFullPath(defaultValue);
}

static string? ReadTankFilter(string[] arguments)
{
    return ReadStringOption(arguments, "--tank");
}

static string? ReadStringOption(string[] arguments, string option)
{
    for (var index = 0; index < arguments.Length; index++)
    {
        if (arguments[index].Equals(
                option,
                StringComparison.OrdinalIgnoreCase) &&
            index + 1 < arguments.Length)
        {
            return arguments[index + 1];
        }

        var prefix = option + "=";
        if (arguments[index].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return arguments[index][prefix.Length..];
        }
    }

    return null;
}

static IReadOnlyList<TankProfile> FilterTanks(
    IReadOnlyList<TankProfile> tanks,
    string? filter)
{
    if (string.IsNullOrWhiteSpace(filter))
    {
        return tanks;
    }

    var exactMatches = tanks
        .Where(tank =>
            tank.Name.Equals(filter, StringComparison.OrdinalIgnoreCase) ||
            tank.CommonName.Equals(filter, StringComparison.OrdinalIgnoreCase))
        .ToArray();
    if (exactMatches.Length > 0)
    {
        return exactMatches;
    }

    return tanks
        .Where(tank =>
            tank.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            tank.CommonName.Contains(filter, StringComparison.OrdinalIgnoreCase))
        .ToArray();
}

static TankProfile ExcludeAmmunition(
    TankProfile tank,
    string? ammunitionFilter)
{
    if (string.IsNullOrWhiteSpace(ammunitionFilter))
    {
        return tank;
    }

    var weapons = tank.Weapons
        .Select(weapon => weapon with
        {
            CompatibleAmmunition = weapon.CompatibleAmmunition
                .Where(ammunition => !ammunition.Name.Contains(
                    ammunitionFilter,
                    StringComparison.OrdinalIgnoreCase))
                .ToArray()
        })
        .Where(weapon => weapon.CompatibleAmmunition.Count > 0)
        .ToArray();

    if (weapons.Length == 0)
    {
        throw new ArgumentException(
            $"Excluding ammunition '{ammunitionFilter}' leaves " +
            $"{tank.Name} without any weapons.");
    }

    var filteredTank = tank with { Weapons = weapons };
    filteredTank.Validate();
    return filteredTank;
}

static string FindProjectRoot()
{
    var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

    while (directory is not null)
    {
        if (Directory.Exists(
                Path.Combine(directory.FullName, "src", "FoxholeCombatSim")))
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return Directory.GetCurrentDirectory();
}

static string SanitizePathSegment(string value)
{
    var invalidCharacters = Path.GetInvalidFileNameChars().ToHashSet();
    var characters = value
        .Select(character => invalidCharacters.Contains(character) ? '_' : character)
        .ToArray();

    return new string(characters).Trim();
}
