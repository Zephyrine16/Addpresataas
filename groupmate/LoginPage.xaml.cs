using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage; 
using System.Linq;

namespace groupmate;

public partial class LoginPage : ContentPage
{
    
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public LoginPage()
    {
        InitializeComponent();
    }

    
    public class User
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string SessionToken { get; set; } 
    }

   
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

    
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        
        if (!IsConnected()) return;

        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Please enter both email and password", "OK");
            return;
        }

        LoginButton.IsEnabled = false;
        LoginButton.Text = "Checking...";

        try
        {
            
            var usersList = await fbc.Child("Users").OnceAsync<User>();

            
            var foundUser = usersList.FirstOrDefault(u =>
                u.Object.Email == email && u.Object.Password == password);

            if (foundUser != null)
            {
                
                string token = foundUser.Object.SessionToken;

                
                if (string.IsNullOrEmpty(token))
                {
                    token = Guid.NewGuid().ToString();
                    await fbc.Child("Users").Child(foundUser.Key).Child("SessionToken").PutAsync($"\"{token}\"");
                }

                
                Preferences.Set("UserEmail", email);
                Preferences.Set("UserKey", foundUser.Key);
                Preferences.Set("SessionToken", token);

                await DisplayAlert("Success", "Login Successful!", "OK");

                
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

    

    private void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new SignupPage();
    }

    private void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new ForgotPasswordPage();
    }
}