using Microsoft.Maui.Controls;

namespace groupmate;

public partial class OtpVerificationPage : ContentPage
{
    private string _generatedOtp;
    private string _userEmail;
    private bool _isPasswordReset; 

    public OtpVerificationPage(string otp, string email, bool isReset = false)
    {
        InitializeComponent();
        _generatedOtp = otp;
        _userEmail = email;
        _isPasswordReset = isReset;
    }

    private async void OnVerifyClicked(object sender, EventArgs e)
    {
        string enteredOtp = OtpEntry.Text;

        if (string.IsNullOrEmpty(enteredOtp))
        {
            await DisplayAlert("Error", "Please enter the code", "OK");
            return;
        }

        if (enteredOtp == _generatedOtp)
        {
            if (_isPasswordReset)
            {
                await DisplayAlert("Success", "Code Verified. Please reset your password.", "OK");
                Application.Current.MainPage = new NewPasswordPage(_userEmail);
            }
            else
            {
                await DisplayAlert("Success", "Email Verified! Please Login.", "OK");
                Application.Current.MainPage = new LoginPage();
            }
        }
        else
        {
            await DisplayAlert("Error", "Invalid Verification Code", "OK");
            OtpEntry.Text = string.Empty;
        }
    }

    private void Resend_Tapped(object sender, TappedEventArgs e)
    {
        DisplayAlert("Info", "Resend code feature pending", "OK");
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        if (_isPasswordReset)
            Application.Current.MainPage = new ForgotPasswordPage();
        else
            Application.Current.MainPage = new SignupPage();
    }
}