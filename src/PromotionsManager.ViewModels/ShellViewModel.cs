using System.Windows.Input;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

/// <summary>Головне вікно: заголовок із користувачем і поточна сторінка.</summary>
public sealed class ShellViewModel : ViewModelBase
{
    private readonly INavigationService _navigation;
    private readonly IUserSession _session;
    private readonly IAuthService _auth;

    public ShellViewModel(INavigationService navigation, IUserSession session, IAuthService auth)
    {
        _navigation = navigation;
        _session = session;
        _auth = auth;

        LogoutCommand = new RelayCommand(Logout);
        _navigation.CurrentChanged += OnCurrentChanged;
    }

    public ViewModelBase? CurrentViewModel => _navigation.Current;

    public bool IsAuthenticated => _session.IsAuthenticated;

    public string UserText => _session.CurrentUser is null
        ? string.Empty
        : $"{_session.CurrentUser.FullName} · {_session.CurrentUser.RoleName}";

    public ICommand LogoutCommand { get; }

    /// <summary>Показує сторінку входу.</summary>
    public void Start() => _navigation.NavigateTo<LoginViewModel>();

    private void Logout()
    {
        _auth.Logout();
        _navigation.NavigateTo<LoginViewModel>();
    }

    private void OnCurrentChanged()
    {
        OnPropertyChanged(nameof(CurrentViewModel));
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(UserText));
    }
}
