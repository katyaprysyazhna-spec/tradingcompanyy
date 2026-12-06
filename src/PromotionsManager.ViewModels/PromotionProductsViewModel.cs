using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

/// <summary>Сторінка складу акції: перегляд, додавання товарів зі знижкою, вилучення.</summary>
public sealed class PromotionProductsViewModel : ValidatableViewModelBase
{
    private readonly IPromotionService _service;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogs;

    private int _promotionId;
    private string _promotionTitle = string.Empty;
    private string _periodText = string.Empty;
    private bool _canEdit;
    private ProductInfo? _selectedAvailable;
    private PromotionProductInfo? _selectedItem;
    private string _discountText = "10";

    public PromotionProductsViewModel(IPromotionService service, INavigationService navigation, IDialogService dialogs)
    {
        _service = service;
        _navigation = navigation;
        _dialogs = dialogs;

        AddCommand = new RelayCommand(Add, () => CanEdit && SelectedAvailable is not null);
        RemoveCommand = new RelayCommand(Remove, () => CanEdit && SelectedItem is not null);
        BackCommand = new RelayCommand(() => _navigation.NavigateTo<PromotionsListViewModel>());
    }

    public ObservableCollection<PromotionProductInfo> Items { get; } = new();

    public ObservableCollection<ProductInfo> AvailableProducts { get; } = new();

    public string PromotionTitle
    {
        get => _promotionTitle;
        private set => SetProperty(ref _promotionTitle, value);
    }

    public string PeriodText
    {
        get => _periodText;
        private set => SetProperty(ref _periodText, value);
    }

    public bool CanEdit
    {
        get => _canEdit;
        private set
        {
            if (SetProperty(ref _canEdit, value))
            {
                OnPropertyChanged(nameof(NoticeText));
                RaiseCommandsChanged();
            }
        }
    }

    public string NoticeText => CanEdit
        ? "Виберіть товар, вкажіть знижку (1–90 %) і натисніть «Додати»."
        : "Акція вже розпочалась або завершилась — склад змінювати не можна, лише переглядати.";

    public ProductInfo? SelectedAvailable
    {
        get => _selectedAvailable;
        set
        {
            if (SetProperty(ref _selectedAvailable, value))
            {
                RaiseCommandsChanged();
            }
        }
    }

    public PromotionProductInfo? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                RaiseCommandsChanged();
            }
        }
    }

    public string DiscountText
    {
        get => _discountText;
        set => SetAndValidate(ref _discountText, value);
    }

    public ICommand AddCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand BackCommand { get; }

    protected override IEnumerable<string> ValidatedProperties => new[] { nameof(DiscountText) };

    /// <summary>Розбирає відсоток; приймає і кому, і крапку.</summary>
    public static bool TryParseDiscount(string? text, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return decimal.TryParse(
            text.Trim().Replace(',', '.'),
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    protected override IReadOnlyList<string> Validate(string propertyName)
    {
        if (propertyName != nameof(DiscountText))
        {
            return Array.Empty<string>();
        }

        if (string.IsNullOrWhiteSpace(DiscountText))
        {
            return new[] { "Вкажіть знижку." };
        }

        if (!TryParseDiscount(DiscountText, out var value))
        {
            return new[] { "Знижка має бути числом, наприклад 15 або 12,5." };
        }

        if (value <= 0 || value > PromotionService.MaxDiscountPercent)
        {
            return new[] { $"Знижка має бути більшою за 0 і не більшою за {PromotionService.MaxDiscountPercent:0} %." };
        }

        return Array.Empty<string>();
    }

    public void Initialize(PromotionInfo promotion)
    {
        _promotionId = promotion.PromotionId;
        PromotionTitle = promotion.Name;
        PeriodText = $"{promotion.StartDate:dd.MM.yyyy} — {promotion.EndDate:dd.MM.yyyy}";
        CanEdit = promotion.CanEdit;
        Load();
    }

    private void Load()
    {
        try
        {
            var items = _service.GetPromotionProducts(_promotionId);
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(item);
            }

            AvailableProducts.Clear();
            foreach (var product in _service.GetAvailableProducts(_promotionId))
            {
                AvailableProducts.Add(product);
            }

            SelectedAvailable = null;
            SelectedItem = null;
        }
        catch (BusinessRuleException ex)
        {
            _dialogs.ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Не вдалося завантажити товари акції: " + ex.Message);
        }
    }

    private void Add()
    {
        if (!ValidateAll() || SelectedAvailable is null)
        {
            return;
        }

        TryParseDiscount(DiscountText, out var discount);

        try
        {
            _service.AddProduct(_promotionId, SelectedAvailable.ProductId, discount);
        }
        catch (BusinessRuleException ex)
        {
            _dialogs.ShowError(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Не вдалося додати товар: " + ex.Message);
            return;
        }

        Load();
    }

    private void Remove()
    {
        if (SelectedItem is null || !_dialogs.Confirm($"Вилучити «{SelectedItem.ProductName}» з акції?"))
        {
            return;
        }

        try
        {
            _service.RemoveProduct(_promotionId, SelectedItem.ProductId);
        }
        catch (BusinessRuleException ex)
        {
            _dialogs.ShowError(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Не вдалося вилучити товар: " + ex.Message);
            return;
        }

        Load();
    }

    private void RaiseCommandsChanged()
    {
        ((RelayCommand)AddCommand).RaiseCanExecuteChanged();
        ((RelayCommand)RemoveCommand).RaiseCanExecuteChanged();
    }
}
