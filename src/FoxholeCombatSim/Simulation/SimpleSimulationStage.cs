using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Simulation;

public sealed record SimpleSimulationStage
{
    public required string Name { get; init; }

    public required TankProfile FirstTank { get; init; }

    public required string FirstWeaponName { get; init; }

    public required AmmoProfile FirstAmmunition { get; init; }

    public required TankProfile SecondTank { get; init; }

    public required string SecondWeaponName { get; init; }

    public required AmmoProfile SecondAmmunition { get; init; }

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
        ArgumentNullException.ThrowIfNull(FirstAmmunition);
        ArgumentNullException.ThrowIfNull(SecondTank);
        ArgumentNullException.ThrowIfNull(SecondAmmunition);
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

        var firstWeapon = FirstTank.Weapons.Single(item => item.Name == FirstWeaponName);
        var secondWeapon = SecondTank.Weapons.Single(item => item.Name == SecondWeaponName);

        if (!firstWeapon.CompatibleAmmunition.Contains(FirstAmmunition))
        {
            throw new ArgumentException(
                $"{FirstAmmunition.Name} is not compatible with {FirstWeaponName}.");
        }

        if (!secondWeapon.CompatibleAmmunition.Contains(SecondAmmunition))
        {
            throw new ArgumentException(
                $"{SecondAmmunition.Name} is not compatible with {SecondWeaponName}.");
        }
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
}
