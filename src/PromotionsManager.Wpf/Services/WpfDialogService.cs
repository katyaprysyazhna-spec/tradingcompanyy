using System.Windows;
using PromotionsManager.ViewModels;

namespace PromotionsManager.Wpf.Services;

public sealed class WpfDialogService : IDialogService
{
    private const string Caption = "Менеджер акцій";

    public void ShowError(string message) =>
        MessageBox.Show(message, Caption, MessageBoxButton.OK, MessageBoxImage.Error);

    public void ShowInfo(string message) =>
        MessageBox.Show(message, Caption, MessageBoxButton.OK, MessageBoxImage.Information);

    public bool Confirm(string message) =>
        MessageBox.Show(message, Caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
}
