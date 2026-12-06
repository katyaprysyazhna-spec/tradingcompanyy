using System.Windows;
using PromotionsManager.ViewModels;

namespace PromotionsManager.Wpf;

public partial class MainWindow : Window
{
    public MainWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
