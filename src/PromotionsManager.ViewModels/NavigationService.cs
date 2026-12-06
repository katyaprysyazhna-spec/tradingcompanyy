namespace PromotionsManager.ViewModels;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private ViewModelBase? _current;

    public NavigationService(IServiceProvider services)
    {
        _services = services;
    }

    public ViewModelBase? Current => _current;

    public event Action? CurrentChanged;

    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase =>
        NavigateTo<TViewModel>(_ => { });

    public void NavigateTo<TViewModel>(Action<TViewModel> initialize) where TViewModel : ViewModelBase
    {
        var viewModel = (TViewModel)(_services.GetService(typeof(TViewModel))
                                     ?? throw new InvalidOperationException(
                                         $"{typeof(TViewModel).Name} не зареєстровано в контейнері."));
        initialize(viewModel);
        _current = viewModel;
        CurrentChanged?.Invoke();
    }
}
