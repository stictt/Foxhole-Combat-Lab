using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record SimpleSimulationStage
{
    public required string Name { get; init; }

    public required IArmouredCombatVehicleProfile FirstTank { get; init; }

    public string? FirstWeaponName { get; init; }

    public AmmoProfile? FirstAmmunition { get; init; }

    public required IArmouredCombatVehicleProfile SecondTank { get; init; }

    public string? SecondWeaponName { get; init; }

    public AmmoProfile? SecondAmmunition { get; init; }

    public bool UseAllTankWeapons { get; init; }

    public bool FirstArmouredCombatAmmunitionOnly { get; init; }

    public bool SecondArmouredCombatAmmunitionOnly { get; init; }

    public double CombatDistanceMetres { get; init; } = 30;

    public double FirstInitialHealthPercent { get; init; } = 100;

    public double FirstInitialArmourPercent { get; init; } = 100;

    public double SecondInitialHealthPercent { get; init; } = 100;

    public double SecondInitialArmourPercent { get; init; } = 100;

    /// <summary>
    /// Random penetration angle bonus in percentage points. One value is rolled
    /// at the start of each duel and remains constant for that entire duel.
    /// </summary>
    public DoubleRange AngleBonusRangePercent { get; init; } = new(0, 5);

    public bool GrantLongerRangeOpeningShot { get; init; } = true;

    public int Iterations { get; init; } = 10_000;

    public int RandomSeed { get; init; } = 1;

    public double TickSeconds { get; init; } = 1;

    public double MaximumDuelDurationSeconds { get; init; } = 300;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Name);
        ArgumentNullException.ThrowIfNull(FirstTank);
        ArgumentNullException.ThrowIfNull(SecondTank);
        ArgumentNullException.ThrowIfNull(AngleBonusRangePercent);
        FirstTank.Validate();
        SecondTank.Validate();
        ArgumentOutOfRangeException.ThrowIfNegative(CombatDistanceMetres);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Iterations);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(TickSeconds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaximumDuelDurationSeconds);
        ValidatePercent(FirstInitialHealthPercent, nameof(FirstInitialHealthPercent));
        ValidatePercent(FirstInitialArmourPercent, nameof(FirstInitialArmourPercent));
        ValidatePercent(SecondInitialHealthPercent, nameof(SecondInitialHealthPercent));
        ValidatePercent(SecondInitialArmourPercent, nameof(SecondInitialArmourPercent));
        AngleBonusRangePercent.Validate(nameof(AngleBonusRangePercent));

        if (FirstTank.Faction == SecondTank.Faction)
        {
            throw new ArgumentException(
                "Only Colonial-versus-Warden simulation stages are allowed.");
        }

        ValidateSelectedWeapon(
            FirstTank,
            FirstWeaponName,
            FirstAmmunition,
            nameof(FirstWeaponName));
        ValidateSelectedWeapon(
            SecondTank,
            SecondWeaponName,
            SecondAmmunition,
            nameof(SecondWeaponName));
    }

    private static void ValidatePercent(double value, string parameterName)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "Expected 0-100%.");
        }
    }

    private void ValidateSelectedWeapon(
        IArmouredCombatVehicleProfile vehicle,
        string? weaponName,
        AmmoProfile? ammunition,
        string parameterName)
    {
        if (weaponName is null || ammunition is null)
        {
            if (!UseAllTankWeapons || vehicle.InstalledWeapons.Count > 0)
            {
                throw new ArgumentException(
                    $"A weapon and ammunition are required for {vehicle.Name}.",
                    parameterName);
            }

            return;
        }

        var weapon = vehicle.InstalledWeapons.Single(
            item => item.Name == weaponName);
        if (!weapon.CompatibleAmmunition.Contains(ammunition))
        {
            throw new ArgumentException(
                $"{ammunition.Name} is not compatible with {weaponName}.",
                parameterName);
        }
    }
}
