using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PromotionsManager.ViewModels;

/// <summary>Базовий клас із валідацією через INotifyDataErrorInfo (WPF показує помилки біля полів).</summary>
public abstract class ValidatableViewModelBase : ViewModelBase, INotifyDataErrorInfo
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public bool HasErrors => _errors.Count > 0;

    public IEnumerable GetErrors(string? propertyName)
    {
        if (propertyName is not null && _errors.TryGetValue(propertyName, out var list))
        {
            return list;
        }

        return Array.Empty<string>();
    }

    /// <summary>Повертає повідомлення про помилки для властивості (порожній список — все гаразд).</summary>
    protected abstract IReadOnlyList<string> Validate(string propertyName);

    /// <summary>Імена властивостей, які перевіряються при ValidateAll.</summary>
    protected abstract IEnumerable<string> ValidatedProperties { get; }

    protected bool SetAndValidate<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!SetProperty(ref field, value, propertyName))
        {
            return false;
        }

        ValidateProperty(propertyName!);
        return true;
    }

    protected void ValidateProperty(string propertyName)
    {
        var messages = Validate(propertyName);
        var hadErrors = _errors.ContainsKey(propertyName);

        if (messages.Count == 0)
        {
            if (hadErrors)
            {
                _errors.Remove(propertyName);
                RaiseErrorsChanged(propertyName);
            }

            return;
        }

        _errors[propertyName] = messages.ToList();
        RaiseErrorsChanged(propertyName);
    }

    /// <summary>Перевіряє всі поля; повертає true, якщо помилок немає.</summary>
    public bool ValidateAll()
    {
        foreach (var property in ValidatedProperties)
        {
            ValidateProperty(property);
        }

        return !HasErrors;
    }

    private void RaiseErrorsChanged(string propertyName)
    {
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        OnPropertyChanged(nameof(HasErrors));
    }
}
