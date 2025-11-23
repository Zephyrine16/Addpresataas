// Add this using for the TintColor behavior to work
using CommunityToolkit.Maui.Behaviors;

namespace groupmate;

public partial class AddProjectPage : ContentPage
{
    public AddProjectPage()
    {
        InitializeComponent();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }

    // Removed OnHomeClicked as it is not in the design

    private async void OnNextClicked(object sender, EventArgs e)
    {
        string projectName = ProjectNameEntry.Text;

        if (string.IsNullOrWhiteSpace(projectName))
        {
            await DisplayAlert("Error", "Please enter a project name.", "OK");
            return;
        }

        Application.Current.MainPage = new DeadlinePage(projectName);
    }

    private void OnJoinProjectTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new JoinProjectPage();
    }
}