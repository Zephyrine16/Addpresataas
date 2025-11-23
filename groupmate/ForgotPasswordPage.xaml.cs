using Firebase.Database;
using Firebase.Database.Query;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class ForgotPasswordPage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ForgotPasswordPage()
    {
        InitializeComponent();
    }

    public class User { public string Email { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Please check your connection.", "OK");
            return false;
        }
        return true;
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return; 

        string email = EmailEntry.Text;

        if (string.IsNullOrEmpty(email))
        {
            await DisplayAlert("Error", "Please enter your email.", "OK");
            return;
        }

        SendButton.IsEnabled = false;
        SendButton.Text = "Sending...";

        try
        {
            var users = await fbc.Child("Users").OnceAsync<User>();
            var userExists = users.FirstOrDefault(u => u.Object.Email == email);

            if (userExists == null)
            {
                await DisplayAlert("Error", "This email is not registered.", "OK");
                return;
            }

            Random random = new Random();
            string generatedOtp = random.Next(100000, 999999).ToString();

            MimeMessage mm = new MimeMessage();
            mm.From.Add(new MailboxAddress("GroupMate App", "lianzpascua08@gmail.com"));
            mm.To.Add(MailboxAddress.Parse(email));
            mm.Subject = "Password Reset Code";
            mm.Body = new TextPart("plain") { Text = $"Your Reset Code is: {generatedOtp}" };

            using (SmtpClient client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 465, true);
                await client.AuthenticateAsync("lianzpascua08@gmail.com", "fpoufewavoyrlrcn");
                await client.SendAsync(mm);
                await client.DisconnectAsync(true);
            }

            await DisplayAlert("Success", "Code sent!", "OK");
            Application.Current.MainPage = new OtpVerificationPage(generatedOtp, email, true);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            SendButton.IsEnabled = true;
            SendButton.Text = "SEND";
        }
    }

    private void OnBackClicked(object sender, EventArgs e) => Application.Current.MainPage = new LoginPage();
    private void SignIn_Tapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new LoginPage();
}