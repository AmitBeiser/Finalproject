using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Parkin30.ViewModels;

public abstract class ViewModelBase : INotifyPropertyChanged
{
    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                OnPropertyChanged(nameof(IsNotBusy));
        }
    }

    public bool IsNotBusy => !IsBusy;

    // הודעת הצלחה או שגיאה שמוצגת במסך
    private string _statusMessage = string.Empty;
    private bool _isError;

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (SetProperty(ref _statusMessage, value))
                OnPropertyChanged(nameof(HasStatus));
        }
    }

    public bool IsError
    {
        get => _isError;
        set => SetProperty(ref _isError, value);
    }

    public bool HasStatus => !string.IsNullOrEmpty(StatusMessage);

    protected void SetError(string message)
    {
        IsError = true;
        StatusMessage = message;
    }

    protected void SetSuccess(string message)
    {
        IsError = false;
        StatusMessage = message;
    }

    protected static bool IsValidEmail(string email) => email.Contains('@') && email.Contains('.');

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}