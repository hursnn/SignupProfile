using SignupProfile.Views;

namespace SignupProfile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes
        Routing.RegisterRoute("profile", typeof(ProfilePage));
        Routing.RegisterRoute("signup", typeof(SignupPage));
    }
}
