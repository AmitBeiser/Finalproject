using System.Windows.Input;

namespace Parkin30.ViewModels;

public class ContactViewModel : ViewModelBase
{
    public string ProjectUrl => "https://github.com/AmitBeiser/Finalproject";

    public ICommand OpenProjectCommand { get; }

    public ContactViewModel()
    {
        OpenProjectCommand = new Command(async () => await OpenProjectAsync());
    }

    private async Task OpenProjectAsync()
    {
        try
        {
            await Launcher.Default.OpenAsync(ProjectUrl);
        }
        catch (Exception ex)
        {
            SetError($"לא ניתן לפתוח את הקישור: {ex.Message}");
        }
    }
}
