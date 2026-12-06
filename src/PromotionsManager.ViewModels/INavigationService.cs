namespace PromotionsManager.ViewModels;

public interface INavigationService
{
    ViewModelBase? Current { get; }

    event Action? CurrentChanged;

    /// <summary>Створює (через DI) і показує сторінку з відповідною ViewModel.</summary>
    void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;

    /// <summary>Те саме, але передає ViewModel початкові дані до показу.</summary>
    void NavigateTo<TViewModel>(Action<TViewModel> initialize) where TViewModel : ViewModelBase;
}
