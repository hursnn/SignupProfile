namespace SignupProfile.Views;

[QueryProperty(nameof(Username), "username")]
[QueryProperty(nameof(Email), "email")]
public partial class ProfilePage : ContentPage
{
    private string _username = "";
    public string Username
    {
        get => _username;
        set
        {
            _username = value ?? "";
            UsernameLabel.Text = $"Username: {_username}";
        }
    }

    private string _email = "";
    public string Email
    {
        get => _email;
        set
        {
            _email = value ?? "";
            EmailLabel.Text = $"Email: {_email}";
        }
    }

    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//signup");
    }
}