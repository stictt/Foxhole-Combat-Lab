using System.Globalization;
using System.Windows.Data;
using FoxholeCombatSim.Desktop.Data;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.Converters;

public sealed class DamageTypeIconConverter : IValueConverter
{
    public object? Convert(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture) =>
        value is DamageType damageType
            ? DamageTypeIconCatalog.GetResourcePath(damageType)
            : null;

    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        CultureInfo culture) =>
        throw new NotSupportedException();
}
