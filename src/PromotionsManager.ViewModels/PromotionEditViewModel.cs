using System.Windows.Input;
using PromotionsManager.BL;
using PromotionsManager.BL.Models;
using PromotionsManager.BL.Services;

namespace PromotionsManager.ViewModels;

/// <summary>Сторінка створення / редагування акції (редагування — тільки майбутньої).</summary>
public sealed class PromotionEditViewModel : ValidatableViewModelBase
{
    private readonly IPromotionService _service;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogs;
    private readonly TimeProvider _time;

    private int? _promotionId;
    private string _title = "Нова акція";
    private string _name = string.Empty;
    private string? _description;
    private DateTime? _startDate;
    private DateTime? _endDate;

    public PromotionEditViewModel(
        IPromotionService service,
        INavigationService navigation,
        IDialogService dialogs,
        TimeProvider time)
    {
        _service = service;
        _navigation = navigation;
        _dialogs = dialogs;
        _time = time;

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => _navigation.NavigateTo<PromotionsListViewModel>());

        Initialize(null);
    }

    private DateTime Today => _time.GetLocalNow().Date;

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public string Name
    {
        get => _name;
        set => SetAndValidate(ref _name, value);
    }

    public string? Description
    {
        get => _description;
        set => SetAndValidate(ref _description, value);
    }

    public DateTime? StartDate
    {
        get => _startDate;
        set
        {
            if (SetAndValidate(ref _startDate, value))
            {
                ValidateProperty(nameof(EndDate));
            }
        }
    }

    public DateTime? EndDate
    {
        get => _endDate;
        set => SetAndValidate(ref _endDate, value);
    }

    public ICommand SaveCommand { get; }

    public ICommand CancelCommand { get; }

    protected override IEnumerable<string> ValidatedProperties =>
        new[] { nameof(Name), nameof(Description), nameof(StartDate), nameof(EndDate) };

    /// <summary>null — нова акція, інакше — редагування існуючої.</summary>
    public void Initialize(PromotionInfo? promotion)
    {
        if (promotion is null)
        {
            _promotionId = null;
            Title = "Нова акція";
            Name = string.Empty;
            Description = null;
            StartDate = Today.AddDays(1);
            EndDate = Today.AddDays(8);
        }
        else
        {
            _promotionId = promotion.PromotionId;
            Title = "Редагування акції";
            Name = promotion.Name;
            Description = promotion.Description;
            StartDate = promotion.StartDate.ToDateTime(TimeOnly.MinValue);
            EndDate = promotion.EndDate.ToDateTime(TimeOnly.MinValue);
        }
    }

    protected override IReadOnlyList<string> Validate(string propertyName)
    {
        switch (propertyName)
        {
            case nameof(Name):
                if (string.IsNullOrWhiteSpace(Name))
                {
                    return new[] { "Введіть назву акції." };
                }

                if (Name.Trim().Length > PromotionService.MaxNameLength)
                {
                    return new[] { $"Назва не може бути довшою за {PromotionService.MaxNameLength} символів." };
                }

                break;

            case nameof(Description):
                if (Description is not null && Description.Trim().Length > PromotionService.MaxDescriptionLength)
                {
                    return new[] { $"Опис не може бути довшим за {PromotionService.MaxDescriptionLength} символів." };
                }

                break;

            case nameof(StartDate):
                if (StartDate is null)
                {
                    return new[] { "Вкажіть дату початку." };
                }

                if (StartDate.Value.Date < Today)
                {
                    return new[] { "Дата початку не може бути в минулому." };
                }

                break;

            case nameof(EndDate):
                if (EndDate is null)
                {
                    return new[] { "Вкажіть дату завершення." };
                }

                if (StartDate is not null && EndDate.Value.Date < StartDate.Value.Date)
                {
                    return new[] { "Дата завершення не може бути раніше за дату початку." };
                }

                break;
        }

        return Array.Empty<string>();
    }

    private void Save()
    {
        if (!ValidateAll())
        {
            return;
        }

        var start = DateOnly.FromDateTime(StartDate!.Value);
        var end = DateOnly.FromDateTime(EndDate!.Value);

        try
        {
            if (_promotionId is null)
            {
                _service.CreatePromotion(Name, Description, start, end);
            }
            else
            {
                _service.UpdatePromotion(_promotionId.Value, Name, Description, start, end);
            }
        }
        catch (BusinessRuleException ex)
        {
            _dialogs.ShowError(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            _dialogs.ShowError("Не вдалося зберегти акцію: " + ex.Message);
            return;
        }

        _navigation.NavigateTo<PromotionsListViewModel>();
    }
}
