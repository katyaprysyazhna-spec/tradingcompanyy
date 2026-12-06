using System.Collections.ObjectModel;
using System.Windows.Input;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

public sealed record StatusFilterOption(string Title, PromotionStatus? Status);

/// <summary>Сторінка зі списком акцій і фільтром за статусом.</summary>
public sealed class PromotionsListViewModel : ViewModelBase
{
    private readonly IPromotionService _service;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogs;

    private StatusFilterOption _selectedFilter;
    private PromotionInfo? _selectedPromotion;

    public PromotionsListViewModel(IPromotionService service, INavigationService navigation, IDialogService dialogs)
    {
        _service = service;
        _navigation = navigation;
        _dialogs = dialogs;

        FilterOptions = new[]
        {
            new StatusFilterOption("Усі акції", null),
            new StatusFilterOption("Минулі", PromotionStatus.Past),
            new StatusFilterOption("Активні", PromotionStatus.Active),
            new StatusFilterOption("Майбутні", PromotionStatus.Future)
        };
        _selectedFilter = FilterOptions[0];

        CreateCommand = new RelayCommand(() => _navigation.NavigateTo<PromotionEditViewModel>(vm => vm.Initialize(null)));
        EditCommand = new RelayCommand(
            () => _navigation.NavigateTo<PromotionEditViewModel>(vm => vm.Initialize(SelectedPromotion)),
            () => SelectedPromotion?.CanEdit == true);
        ProductsCommand = new RelayCommand(
            () => _navigation.NavigateTo<PromotionProductsViewModel>(vm => vm.Initialize(SelectedPromotion!)),
            () => SelectedPromotion is not null);
        RefreshCommand = new RelayCommand(Load);
        BackCommand = new RelayCommand(() => _navigation.NavigateTo<MainMenuViewModel>());

        Load();
    }

    public IReadOnlyList<StatusFilterOption> FilterOptions { get; }

    public ObservableCollection<PromotionInfo> Items { get; } = new();

    public StatusFilterOption SelectedFilter
    {
        get => _selectedFilter;
        set
        {
            if (SetProperty(ref _selectedFilter, value))
            {
                Load();
            }
        }
    }

    public PromotionInfo? SelectedPromotion
    {
        get => _selectedPromotion;
        set
        {
            if (SetProperty(ref _selectedPromotion, value))
            {
                OnPropertyChanged(nameof(HintText));
                RaiseCommandsChanged();
            }
        }
    }

    public string CountText => $"Показано акцій: {Items.Count}";

    public string HintText => SelectedPromotion is { CanEdit: false }
        ? "Редагувати можна лише майбутню акцію. Для вибраної акції доступний тільки перегляд складу."
        : "Редагувати можна лише майбутні акції.";

    public ICommand CreateCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand ProductsCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand BackCommand { get; }

    public void Load()
    {
        try
        {
            var promotions = _service.GetPromotions(SelectedFilter.Status);
            Items.Clear();
            foreach (var promotion in promotions)
            {
                Items.Add(promotion);
            }

            SelectedPromotion = null;
            OnPropertyChanged(nameof(CountText));
        }
        catch (BusinessRuleException ex)
        {
            _dialogs.ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Не вдалося завантажити акції: " + ex.Message);
        }
    }

    private void RaiseCommandsChanged()
    {
        ((RelayCommand)EditCommand).RaiseCanExecuteChanged();
        ((RelayCommand)ProductsCommand).RaiseCanExecuteChanged();
    }
}
