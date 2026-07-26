using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class FactionOption(
    string code,
    string displayNameKey,
    Faction faction)
    : LocalizedChoiceOption(code, displayNameKey)
{
    public Faction Faction { get; } = faction;
}
