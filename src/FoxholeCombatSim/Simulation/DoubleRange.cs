namespace FoxholeCombatSim.Simulation;

public sealed record DoubleRange(double Minimum, double Maximum)
{
    public void Validate(string parameterName)
    {
        if (Minimum is < 0 or > 100 || Maximum is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                "Range values must be between 0 and 100.");
        }

        if (Maximum < Minimum)
        {
            throw new ArgumentException(
                "Range maximum cannot be lower than its minimum.",
                parameterName);
        }
    }

    public double Sample(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (Minimum == Maximum)
        {
            return Minimum;
        }

        return Minimum + random.NextDouble() * (Maximum - Minimum);
    }
}
