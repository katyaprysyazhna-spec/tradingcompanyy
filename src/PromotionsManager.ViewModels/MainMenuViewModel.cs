using System.Windows.Input;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

/// <summary>Стартова сторінка з меню.</summary>
public sealed class MainMenuViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly IAuthService _auth;

    public MainMenuViewModel(INavigationService navigation, IUserSession session, IAuthService auth)
    {
        _navigation = navigation;
        _auth = auth;

        Greeting = $"Вітаємо, {session.CurrentUser?.FullName}!";
        RoleText = $"Роль: {session.CurrentUser?.RoleName}";

        PromotionsCommand = new RelayCommand(() => _navigation.NavigateTo<PromotionsListViewModel>());
        LogoutCommand = new RelayCommand(Logout);
    }

    public string Greeting { get; }

    public string RoleText { get; }

    public ICommand PromotionsCommand { get; }

    public ICommand LogoutCommand { get; }

    private void Logout()
    {
        _auth.Logout();
        _navigation.NavigateTo<LoginViewModel>();
    }
}
