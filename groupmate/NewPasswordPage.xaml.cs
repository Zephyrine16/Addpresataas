using Firebase.Database;
using Firebase.Database.Query;
using System.Linq;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class NewPasswordPage : ContentPage
{
    private string _userEmail;

    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public NewPasswordPage(string email)
    {
        InitializeComponent();
        _userEmail = email;
    }

    public class User
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string SessionToken { get; set; }
    }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Please check your connection.", "OK");
            return false;
        }
        return true;
    }

    private async void OnUpdateClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return; 

        string newPass = NewPassEntry.Text;
        string confirmPass = ConfirmPassEntry.Text;

        if (string.IsNullOrEmpty(newPass) || newPass.Length < 8)
        {
            await DisplayAlert("Error", "Password must be at least 8 characters", "OK");
            return;
        }

        if (newPass != confirmPass)
        {
            await DisplayAlert("Error", "Passwords do not match", "OK");
            return;
        }

        UpdatePasswordButton.IsEnabled = false;
        UpdatePasswordButton.Text = "Updating...";

        try
        {
            var users = await fbc.Child("Users").OnceAsync<User>();
            var userToUpdate = users.FirstOrDefault(u => u.Object.Email == _userEmail);

            if (userToUpdate != null)
            {
                string newToken = Guid.NewGuid().ToString();

                await fbc.Child("Users").Child(userToUpdate.Key).Child("Password").PutAsync($"\"{newPass}\"");
                await fbc.Child("Users").Child(userToUpdate.Key).Child("SessionToken").PutAsync($"\"{newToken}\"");

                await DisplayAlert("Success", "Password Reset Successfully!", "OK");
                Application.Current.MainPage = new LoginPage();
            }
            else
            {
                await DisplayAlert("Error", "User account not found.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update: {ex.Message}", "OK");
        }
        finally
        {
            UpdatePasswordButton.IsEnabled = true;
            UpdatePasswordButton.Text = "UPDATE PASSWORD";
        }
    }

    private void OnBackClicked(object sender, EventArgs e) => Application.Current.MainPage = new ForgotPasswordPage();
}