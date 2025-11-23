namespace groupmate;

public partial class AboutUsPage : ContentPage
{
    public AboutUsPage()
    {
        InitializeComponent();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new ProfilePage();
    }

    private void OnHomeClicked(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }

    private void OnAddProjectTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new AddProjectPage();
    }

    private void OnJoinProjectTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new JoinProjectPage();
    }
}