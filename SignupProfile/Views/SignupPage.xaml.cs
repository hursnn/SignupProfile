using System.Net;

namespace SignupProfile.Views;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        string username = UsernameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirm = ConfirmPasswordEntry.Text ?? "";

        // Required fields validation
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirm))
        {
            ShowError("Please fill in all fields.");
            return;
        }

        // Password match validation
        if (password != confirm)
        {
            ShowError("Passwords do not match.");
            return;
        }

        // Encode for URI
        string u = WebUtility.UrlEncode(username);
        string em = WebUtility.UrlEncode(email);

        // URI-based navigation with query parameters
        await Shell.Current.GoToAsync($"profile?username={u}&email={em}");
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}