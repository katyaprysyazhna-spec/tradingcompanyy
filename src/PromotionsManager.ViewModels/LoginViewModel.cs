using System.Windows.Input;
using PromotionsManager.BL;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

public sealed class LoginViewModel : ValidatableViewModelBase
{
    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;

    private string _login = string.Empty;
    private string _password = string.Empty;
    private string? _errorMessage;

    public LoginViewModel(IAuthService auth, INavigationService navigation)
    {
        _auth = auth;
        _navigation = navigation;
        LoginCommand = new RelayCommand(DoLogin);
    }

    public string Login
    {
        get => _login;
        set
        {
            if (SetAndValidate(ref _login, value))
            {
                ErrorMessage = null;
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetAndValidate(ref _password, value))
            {
                ErrorMessage = null;
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoginCommand { get; }

    protected override IEnumerable<string> ValidatedProperties => new[] { nameof(Login), nameof(Password) };

    protected override IReadOnlyList<string> Validate(string propertyName) => propertyName switch
    {
        nameof(Login) when string.IsNullOrWhiteSpace(Login) => new[] { "Введіть логін." },
        nameof(Password) when string.IsNullOrEmpty(Password) => new[] { "Введіть пароль." },
        _ => Array.Empty<string>()
    };

    private void DoLogin()
    {
        if (!ValidateAll())
        {
            return;
        }

        try
        {
            _auth.Login(Login, Password);
        }
        catch (BusinessRuleException ex)
        {
            ErrorMessage = ex.Message;
            return;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Помилка доступу до бази даних: " + ex.Message;
            return;
        }

        _navigation.NavigateTo<MainMenuViewModel>();
    }
}
