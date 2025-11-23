using Microsoft.Maui.Controls;

namespace groupmate;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(1000);

        if (Application.Current != null)
        {
            Application.Current.MainPage = new SignupPage();
        }
    }

    private void OnSplashPageTapped(object sender, TappedEventArgs e)
    {
        if (Application.Current != null)
        {
            Application.Current.MainPage = new SignupPage();
        }
    }
}