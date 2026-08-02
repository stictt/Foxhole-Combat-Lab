using System.ComponentModel;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.Settings;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class VehicleFilterOption : INotifyPropertyChanged
{
    public VehicleFilterOption(
        string code,
        string displayNameKey,
        VehicleCatalogTag requiredTag)
    {
        Code = code;
        DisplayNameKey = displayNameKey;
        RequiredTag = requiredTag;
    }

    public string Code { get; }

    public string DisplayNameKey { get; }

    public VehicleCatalogTag RequiredTag { get; }

    public string DisplayName => LocalizationService.Get(DisplayNameKey);

    public bool Matches(IArmouredCombatVehicleProfile vehicle)
    {
        if (Code == VehicleFilterCodes.ArmouredFightingVehicles)
        {
            return vehicle is ArmouredFightingVehicleProfile;
        }

        return vehicle is TankProfile tank &&
               (RequiredTag == VehicleCatalogTag.None ||
                tank.CatalogTags.HasFlag(RequiredTag));
    }

    public void RefreshLocalization() => OnPropertyChanged(nameof(DisplayName));

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
