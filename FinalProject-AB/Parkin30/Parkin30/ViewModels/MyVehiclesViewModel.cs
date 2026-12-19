using System.Collections.ObjectModel;
using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;
using Parkin30.Views;

namespace Parkin30.ViewModels;

public class MyVehiclesViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    public ObservableCollection<Vehicle> Vehicles { get; } = new();

    public ICommand AddVehicleCommand { get; }
    public ICommand EditVehicleCommand { get; }
    public ICommand RemoveVehicleCommand { get; }

    public MyVehiclesViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        AddVehicleCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(AddEditVehicleView)));
        EditVehicleCommand = new Command<Vehicle>(async vehicle => await EditVehicleAsync(vehicle));
        RemoveVehicleCommand = new Command<Vehicle>(async vehicle => await RemoveVehicleAsync(vehicle));
    }

    public async Task LoadVehiclesAsync()
    {
        Vehicles.Clear();
        if (AppSession.CurrentUser == null)
            return;

        StatusMessage = string.Empty;
        try
        {
            var items = await _dbService.GetVehiclesForUserAsync(AppSession.CurrentUser.UserId);
            foreach (var vehicle in items)
                Vehicles.Add(vehicle);
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בטעינת הרכבים: {ex.Message}");
        }
    }

    // מעביר את הרכב שנבחר למסך העריכה
    private static async Task EditVehicleAsync(Vehicle vehicle)
    {
        await Shell.Current.GoToAsync(nameof(AddEditVehicleView),
            new Dictionary<string, object> { ["Vehicle"] = vehicle });
    }

    private async Task RemoveVehicleAsync(Vehicle vehicle)
    {
        if (AppSession.CurrentUser == null)
            return;

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "הסרת רכב", $"להסיר את {vehicle.ModelName} מהרכבים שלך?", "הסר", "ביטול");
        if (!confirmed)
            return;

        try
        {
            await _dbService.RemoveVehicleFromUserAsync(AppSession.CurrentUser.UserId, vehicle);
            Vehicles.Remove(vehicle);
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בהסרה: {ex.Message}");
        }
    }
}
