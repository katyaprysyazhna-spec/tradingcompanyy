namespace PromotionsManager.ViewModels;

public interface IDialogService
{
    void ShowError(string message);
    void ShowInfo(string message);
    bool Confirm(string message);
}
