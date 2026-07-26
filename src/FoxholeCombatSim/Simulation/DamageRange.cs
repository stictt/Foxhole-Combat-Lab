namespace FoxholeCombatSim.Simulation;

public sealed record DamageRange(double Minimum, double Maximum)
{
    public double Average => (Minimum + Maximum) / 2;
}
