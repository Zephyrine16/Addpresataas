using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class ProfilePage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ProfilePage()
    {
        InitializeComponent();
    }

    public class User { public string FirstName { get; set; } public string LastName { get; set; } public string Email { get; set; } public string ProfileImage { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Check connection.", "OK");
            return false;
        }
        return true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!IsConnected()) return; 
        await LoadUserData();
    }

    private async Task LoadUserData()
    {
        string userKey = Preferences.Get("UserKey", "");
        if (string.IsNullOrEmpty(userKey)) return;

        try
        {
            var user = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
            if (user != null)
            {
                NameLabel.Text = $"{user.FirstName} {user.LastName}";
                EmailLabel.Text = user.Email;

                if (!string.IsNullOrEmpty(user.ProfileImage))
                {
                    if (user.ProfileImage.StartsWith("avatar_")) UserProfileImage.Source = user.ProfileImage;
                    else
                    {
                        byte[] imageBytes = Convert.FromBase64String(user.ProfileImage);
                        UserProfileImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                    }
                }
            }
        }
        catch { NameLabel.Text = "Error loading"; }
    }

    private void OnBackTapped(object sender, EventArgs e) => Application.Current.MainPage = new HomePage();
    private void OnLogoutClicked(object sender, EventArgs e) { Preferences.Clear(); Application.Current.MainPage = new LoginPage(); }
    private void OnEditProfileClicked(object sender, EventArgs e) => Application.Current.MainPage = new EditProfile();
    private void OnGettingStartClicked(object sender, EventArgs e) => Application.Current.MainPage = new GettingStartedPage();
    private void OnAboutUsClicked(object sender, EventArgs e) => Application.Current.MainPage = new AboutUsPage();
}