using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage; // For Preferences
using System.Linq;

namespace groupmate;

public partial class LoginPage : ContentPage
{
    // 1. Setup Firebase Client
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public LoginPage()
    {
        InitializeComponent();
    }

    // 2. Define User Model
    public class User
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string SessionToken { get; set; } // Important for security features
    }

    // ---------------------------------------------------------
    // HELPER: CHECK INTERNET CONNECTION
    // ---------------------------------------------------------
    private bool IsConnected()
    {
        var current = Connectivity.NetworkAccess;

        if (current != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Please check your internet connection and try again.", "OK");
            return false;
        }
        return true;
    }

    // ---------------------------------------------------------
    // MAIN LOGIN LOGIC
    // ---------------------------------------------------------
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // 1. Check Internet First!
        if (!IsConnected()) return;

        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        // Basic Validation
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Please enter both email and password", "OK");
            return;
        }

        LoginButton.IsEnabled = false;
        LoginButton.Text = "Checking...";

        try
        {
            // 2. Get all users from Firebase
            var usersList = await fbc.Child("Users").OnceAsync<User>();

            // 3. Find matching user
            var foundUser = usersList.FirstOrDefault(u =>
                u.Object.Email == email && u.Object.Password == password);

            if (foundUser != null)
            {
                // --- SESSION TOKEN LOGIC ---
                string token = foundUser.Object.SessionToken;

                // If user is old and has no token, generate one and save it
                if (string.IsNullOrEmpty(token))
                {
                    token = Guid.NewGuid().ToString();
                    await fbc.Child("Users").Child(foundUser.Key).Child("SessionToken").PutAsync($"\"{token}\"");
                }

                // --- SAVE TO PHONE ---
                Preferences.Set("UserEmail", email);
                Preferences.Set("UserKey", foundUser.Key);
                Preferences.Set("SessionToken", token);

                await DisplayAlert("Success", "Login Successful!", "OK");

                // 4. Navigate to Dashboard
                Application.Current.MainPage = new HomePage();
            }
            else
            {
                await DisplayAlert("Error", "Incorrect Email or Password", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Connection failed: {ex.Message}", "OK");
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Text = "LOGIN";
        }
    }

    // ---------------------------------------------------------
    // NAVIGATION LINKS
    // ---------------------------------------------------------

    private void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new SignupPage();
    }

    private void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new ForgotPasswordPage();
    }
}