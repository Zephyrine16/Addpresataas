using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using System.Linq;

namespace groupmate;

public partial class JoinProjectPage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public JoinProjectPage()
    {
        InitializeComponent();
    }

    public class Project { public string Name { get; set; } public string Code { get; set; } }
    public class User { public string FirstName { get; set; } public string LastName { get; set; } public string Email { get; set; } }
    public class Member { public string FullName { get; set; } public string Email { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Check connection.", "OK");
            return false;
        }
        return true;
    }

    private async void OnJoinClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return;

        string code = InviteCodeEntry.Text;

        if (string.IsNullOrWhiteSpace(code))
        {
            await DisplayAlert("Error", "Please enter a code", "OK");
            return;
        }

        try
        {
            var projects = await fbc.Child("Projects").OnceAsync<Project>();
            var targetProject = projects.FirstOrDefault(p => p.Object.Code == code);

            if (targetProject == null)
            {
                await DisplayAlert("Error", "Project not found", "OK");
                return;
            }

            string userKey = Preferences.Get("UserKey", "");
            var currentUser = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();

            if (currentUser != null)
            {
                var existingMembers = await fbc.Child("Projects").Child(targetProject.Key).Child("Members").OnceAsync<Member>();
                if (existingMembers.Any(m => m.Object.Email == currentUser.Email))
                {
                    await DisplayAlert("Info", "You are already in this group.", "OK");
                    Application.Current.MainPage = new HomePage();
                    return;
                }

                var newMember = new Member
                {
                    FullName = $"{currentUser.FirstName} {currentUser.LastName}",
                    Email = currentUser.Email
                };

                await fbc.Child("Projects").Child(targetProject.Key).Child("Members").PostAsync(newMember);

                await DisplayAlert("Success", $"Joined {targetProject.Object.Name}!", "OK");
                Application.Current.MainPage = new HomePage();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Join failed: " + ex.Message, "OK");
        }
    }

    private void OnHomeClicked(object sender, TappedEventArgs e) => Application.Current.MainPage = new HomePage();
    private void OnAddProjectTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new AddProjectPage();
    private void OnProfileClicked(object sender, TappedEventArgs e) => Application.Current.MainPage = new ProfilePage();

}