using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class EditProfile : ContentPage
{
    private string _imageToSave = "profile_placeholder.png";

    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public EditProfile()
    {
        InitializeComponent();
    }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Check connection.", "OK");
            return false;
        }
        return true;
    }

    private void OnAvatarSelected(object sender, TappedEventArgs e)
    {
        ResetBorders();
        var border = sender as Border;
        if (border != null)
        {
            border.Stroke = Color.FromArgb("#A855F7");
            border.StrokeThickness = 4;
            _imageToSave = e.Parameter.ToString();
        }
    }

    private async void OnUploadClicked(object sender, EventArgs e)
    {
        try
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo != null)
            {
                ResetBorders();
                using Stream sourceStream = await photo.OpenReadAsync();
                using MemoryStream memoryStream = new MemoryStream();
                await sourceStream.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                _imageToSave = Convert.ToBase64String(imageBytes);
                await DisplayAlert("Selected", "Photo selected!", "OK");
            }
        }
        catch { await DisplayAlert("Error", "Permission denied.", "OK"); }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return; 

        string userKey = Preferences.Get("UserKey", "");
        if (string.IsNullOrEmpty(userKey)) return;

        try
        {
            await fbc.Child("Users").Child(userKey).Child("ProfileImage").PutAsync($"\"{_imageToSave}\"");
            await DisplayAlert("Success", "Profile Updated!", "OK");
            Application.Current.MainPage = new ProfilePage();
        }
        catch (Exception ex) { await DisplayAlert("Error", "Failed: " + ex.Message, "OK"); }
    }

    private void OnBackTapped(object sender, EventArgs e) => Application.Current.MainPage = new ProfilePage();

    private void ResetBorders()
    {
        Avatar1.StrokeThickness = 0; Avatar2.StrokeThickness = 0; Avatar3.StrokeThickness = 0; Avatar4.StrokeThickness = 0; Avatar5.StrokeThickness = 0;
    }
}