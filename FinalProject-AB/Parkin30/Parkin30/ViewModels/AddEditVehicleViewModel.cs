using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;
using Parkin30.Helpers;

namespace Parkin30.ViewModels;

// IQueryAttributable מאפשר לקבל רכב ממסך הרכבים. אם לא התקבל רכב, זו הוספה
public class AddEditVehicleViewModel : ViewModelBase, IQueryAttributable
{
    private readonly IDatabaseService _dbService;

    private Vehicle? _editedVehicle;
    private string _pageTitle = "הוספת רכב";
    private string _modelName = string.Empty;
    private string _licensePlate = string.Empty;

    public string PageTitle
    {
        get => _pageTitle;
        set => SetProperty(ref _pageTitle, value);
    }

    public string ModelName
    {
        get => _modelName;
        set => SetProperty(ref _modelName, value);
    }

    public string LicensePlate
    {
        get => _licensePlate;
        set => SetProperty(ref _licensePlate, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddEditVehicleViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Vehicle", out var value) && value is Vehicle vehicle)
        {
            _editedVehicle = vehicle;
            PageTitle = "עריכת רכב";
            ModelName = vehicle.ModelName;
            LicensePlate = vehicle.LicensePlate;
        }
    }

    private async Task SaveAsync()
    {
        if (IsBusy || AppSession.CurrentUser == null)
            return;

        if (string.IsNullOrWhiteSpace(ModelName))
        {
            SetError("יש להזין את דגם הרכב.");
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
            var existing = await _dbService.GetVehicleByLicensePlateAsync(plate);

            bool saved = _editedVehicle == null
                ? await AddAsync(plate, existing, AppSession.CurrentUser.UserId)
                : await UpdateAsync(plate, existing, _editedVehicle);

            if (saved)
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

    private async Task<bool> AddAsync(string plate, Vehicle? existing, int userId)
    {
        if (existing == null)
        {
            var vehicle = new Vehicle { LicensePlate = plate, ModelName = ModelName };
            await _dbService.SaveVehicleAsync(vehicle);
            return await _dbService.LinkUserToVehicleAsync(userId, vehicle.VehicleId);
        }

        // הרכב כבר רשום: אם הדגם זהה אפשר להצטרף אליו כשותף
        if (!string.Equals(existing.ModelName, ModelName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            SetError("לוחית הרישוי כבר רשומה עם דגם אחר.");
            return false;
        }

        bool join = await Shell.Current.DisplayAlertAsync(
            "רכב קיים", "הרכב כבר רשום במערכת. להצטרף כשותף?", "הצטרף", "ביטול");
        if (!join)
            return false;

        if (await _dbService.LinkUserToVehicleAsync(userId, existing.VehicleId))
            return true;

        SetError("הרכב כבר נמצא ברשימה שלך.");
        return false;
    }

    private async Task<bool> UpdateAsync(string plate, Vehicle? existing, Vehicle edited)
    {
        if (existing != null && existing.VehicleId != edited.VehicleId)
        {
            SetError("לוחית הרישוי שייכת לרכב אחר.");
            return false;
        }

        await _dbService.SaveVehicleAsync(new Vehicle
        {
            VehicleId = edited.VehicleId,
            LicensePlate = plate,
            ModelName = ModelName,
            VehicleImagePath = edited.VehicleImagePath
        });
        return true;
    }
}
