using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;
using Parkin30.Helpers;

namespace Parkin30.ViewModels;

public class AddPostViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    private string _licensePlate = string.Empty;
    private string _caption = string.Empty;

    public string LicensePlate
    {
        get => _licensePlate;
        set => SetProperty(ref _licensePlate, value);
    }

    public string Caption
    {
        get => _caption;
        set => SetProperty(ref _caption, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddPostViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private async Task SaveAsync()
    {
        if (IsBusy)
            return;

        if (AppSession.CurrentUser == null)
        {
            SetError("צריך להתחבר כדי להוסיף דיווח.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Caption))
        {
            SetError("יש לכתוב תיאור לדיווח.");
            return;
        }

        if (!LicensePlateHelper.TryNormalize(LicensePlate, out string plate))
        {
            SetError("לוחית רישוי צריכה להכיל 7 או 8 ספרות.");
            return;
        }

        IsBusy = true;
        try
        {
            // השירות מקשר את הדיווח לרכב אם הלוחית רשומה במערכת
            await _dbService.SavePostAsync(new Post
            {
                Caption = Caption,
                LicensePlate = plate,
                UserId = AppSession.CurrentUser.UserId
            });
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בשמירה: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
