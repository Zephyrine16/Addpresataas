using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class CreateCodePage : ContentPage
{
    private string _projectName;
    private DateTime _deadline;

    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public CreateCodePage(string projectName, DateTime deadline)
    {
        InitializeComponent();
        _projectName = projectName;
        _deadline = deadline;
        GenerateRandomCode();
    }

    public class Project
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string CreatorEmail { get; set; }
        public string Color { get; set; }
        public DateTime Deadline { get; set; }
    }

    public class Member
    {
        public string FullName { get; set; }
        public string Email { get; set; }
    }

    public class User { public string FirstName { get; set; } public string LastName { get; set; } }

    private void GenerateRandomCode()
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        Random random = new Random();
        string result = new string(Enumerable.Repeat(chars, 11).Select(s => s[random.Next(s.Length)]).ToArray());
        GeneratedCodeEntry.Text = result;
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

    private async void OnDoneClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return;

        string projectCode = GeneratedCodeEntry.Text;
        string userEmail = Preferences.Get("UserEmail", "Unknown");
        string userKey = Preferences.Get("UserKey", "");

        try
        {
            var newProject = new Project
            {
                Name = _projectName,
                Code = projectCode,
                CreatorEmail = userEmail,
                Color = "#7F00FF",
                Deadline = _deadline
            };

            var result = await fbc.Child("Projects").PostAsync(newProject);
            string newProjectKey = result.Key;

            string creatorName = "Admin";
            if (!string.IsNullOrEmpty(userKey))
            {
                var userObj = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
                if (userObj != null) creatorName = $"{userObj.FirstName} {userObj.LastName}";
            }

            var adminMember = new Member
            {
                FullName = creatorName,
                Email = userEmail
            };

            await fbc.Child("Projects")
                     .Child(newProjectKey)
                     .Child("Members")
                     .PostAsync(adminMember);

            await DisplayAlert("Success", "Group Created!", "OK");
            Application.Current.MainPage = new HomePage();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed: " + ex.Message, "OK");
        }
    }

    private void OnBackClicked(object sender, EventArgs e) => Application.Current.MainPage = new DeadlinePage(_projectName);
    private void OnGenerateClicked(object sender, EventArgs e) => GenerateRandomCode();
}