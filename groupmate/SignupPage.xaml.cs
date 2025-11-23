using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using System.Linq;
using Microsoft.Maui.Networking; // Required

namespace groupmate;

public partial class SignupPage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    string EmailRegex = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";

    public SignupPage()
    {
        InitializeComponent();
    }

    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }
        public string Password { get; set; }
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

    private async void SignupClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return; 

        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;
        string firstName = FirstNameEntry.Text;
        string lastName = LastNameEntry.Text;
        string course = CoursePicker.SelectedItem?.ToString();

        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Please fill all fields", "OK");
            return;
        }


        SignUpButton.IsEnabled = false;
        SignUpButton.Text = "Processing...";

        try
        {
            Random random = new Random();
            string generatedOtp = random.Next(100000, 999999).ToString();

            MimeMessage mm = new MimeMessage();
            mm.From.Add(new MailboxAddress("GroupMate App", "lianzpascua08@gmail.com"));
            mm.To.Add(MailboxAddress.Parse(email));
            mm.Subject = "GroupMate Verification Code";
            mm.Body = new TextPart("plain") { Text = $"Your Verification Code is: {generatedOtp}" };

            using (SmtpClient client = new SmtpClient())
            {
                string pass = "fpoufewavoyrlrcn";
                await client.ConnectAsync("smtp.gmail.com", 465, true);
                await client.AuthenticateAsync("lianzpascua08@gmail.com", pass);
                await client.SendAsync(mm);
                await client.DisconnectAsync(true);
            }

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Course = course,
                Password = password
            };

            await fbc.Child("Users").PostAsync(user);

            await DisplayAlert("Success", "OTP sent to your email!", "OK");
            Application.Current.MainPage = new OtpVerificationPage(generatedOtp, email);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error: {ex.Message}", "OK");
        }
        finally
        {
            SignUpButton.IsEnabled = true;
            SignUpButton.Text = "SIGN UP";
        }
    }

    private void Login_Tapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new LoginPage();
    }
}