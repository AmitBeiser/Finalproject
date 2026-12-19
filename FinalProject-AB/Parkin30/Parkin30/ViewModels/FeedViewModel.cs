using System.Collections.ObjectModel;
using System.Windows.Input;
using Parkin30.Models;
using Parkin30.Services;
using Parkin30.Views;

namespace Parkin30.ViewModels;

public class FeedViewModel : ViewModelBase
{
    private readonly IDatabaseService _dbService;

    private string _welcomeText = string.Empty;
    private string _roleBadgeText = string.Empty;
    private bool _canAddPost;

    public ObservableCollection<Post> Posts { get; } = new();

    public string WelcomeText
    {
        get => _welcomeText;
        set => SetProperty(ref _welcomeText, value);
    }

    public string RoleBadgeText
    {
        get => _roleBadgeText;
        set => SetProperty(ref _roleBadgeText, value);
    }

    // אורח יכול לקרוא את הפיד, אבל לא להוסיף דיווח
    public bool CanAddPost
    {
        get => _canAddPost;
        set => SetProperty(ref _canAddPost, value);
    }

    public ICommand RefreshCommand { get; }
    public ICommand AddPostCommand { get; }
    public ICommand DeletePostCommand { get; }

    public FeedViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
        RefreshCommand = new Command(async () => await LoadPostsAsync());
        AddPostCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(AddPostView)));
        DeletePostCommand = new Command<Post>(async post => await DeletePostAsync(post));
    }

    public async Task LoadPostsAsync()
    {
        if (IsBusy)
            return;

        var user = AppSession.CurrentUser;
        WelcomeText = $"שלום, {user?.FullName ?? "אורח"}";
        CanAddPost = AppSession.IsLoggedIn;

        if (AppSession.IsAdmin)
            RoleBadgeText = "מנהל מערכת";
        else if (AppSession.IsLoggedIn)
            RoleBadgeText = "משתמש רשום";
        else
            RoleBadgeText = "צפייה כאורח. כדי להוסיף דיווח צריך להתחבר";

        IsBusy = true;
        StatusMessage = string.Empty;
        try
        {
            var items = await _dbService.GetPostsAsync();
            Posts.Clear();
            foreach (var post in items)
            {
                post.CanDelete = user != null && (user.IsAdmin || post.UserId == user.UserId);
                Posts.Add(post);
            }
        }
        catch (Exception ex)
        {
            SetError($"שגיאה בטעינת הדיווחים: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeletePostAsync(Post post)
    {
        bool confirmed = await Shell.Current.DisplayAlertAsync("מחיקת דיווח", "למחוק את הדיווח?", "מחק", "ביטול");
        if (!confirmed)
            return;

        try
        {
            await _dbService.DeletePostAsync(post);
            Posts.Remove(post);
        }
        catch (Exception ex)
        {
            SetError($"שגיאה במחיקה: {ex.Message}");
        }
    }
}
