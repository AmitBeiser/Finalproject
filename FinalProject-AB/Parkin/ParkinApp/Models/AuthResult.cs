namespace ParkinApp.Models;

public class AuthResult
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public User? AuthenticatedUser { get; set; }
}