using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using PromotionsManager.BL;

namespace PromotionsManager.Wpf.Converters;

/// <summary>PromotionStatus → український текст.</summary>
public sealed class StatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        PromotionStatus.Past => "Минула",
        PromotionStatus.Active => "Активна",
        PromotionStatus.Future => "Майбутня",
        _ => string.Empty
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>PromotionStatus → колір позначки (ресурси PastBrush / ActiveBrush / FutureBrush із Theme.xaml).</summary>
public sealed class StatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var key = value switch
        {
            PromotionStatus.Past => "PastBrush",
            PromotionStatus.Active => "ActiveBrush",
            PromotionStatus.Future => "FutureBrush",
            _ => null
        };

        return key is not null && Application.Current.TryFindResource(key) is Brush brush
            ? brush
            : Brushes.Gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
