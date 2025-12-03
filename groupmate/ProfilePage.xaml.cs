using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;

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

    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ProfileImage { get; set; }
    }

    public class Member
    {
        public string Email { get; set; }
    }

    public class Project
    {
        public string Name { get; set; }
        public DateTime Deadline { get; set; } 
    }

    public class TaskItem
    {
        public string Title { get; set; }
        public string AssignedTo { get; set; }
        public bool IsCompleted { get; set; }
        public string ProjectName { get; set; }
    }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet) return false;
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
                string fullName = $"{user.FirstName} {user.LastName}";

                NameLabel.Text = fullName;
                EmailLabel.Text = user.Email;

                if (!string.IsNullOrEmpty(user.ProfileImage))
                {
                    if (user.ProfileImage.StartsWith("avatar_"))
                        UserProfileImage.Source = user.ProfileImage;
                    else
                    {
                        byte[] imageBytes = Convert.FromBase64String(user.ProfileImage);
                        UserProfileImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                    }
                }

                await CalculateUserStats(user.Email, fullName);
            }
        }
        catch { NameLabel.Text = "Error loading"; }
    }

    private async Task CalculateUserStats(string myEmail, string myFullName)
    {
        try
        {
            int finishedProjectsCount = 0;
            int failedTasksCount = 0;
            int collaboratedCount = 0;

            var projectsSnapshot = await fbc.Child("Projects").OnceAsync<Project>();

            var tasksSnapshot = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            var allTasks = tasksSnapshot.Select(t => t.Object).ToList();

            foreach (var projItem in projectsSnapshot)
            {
                Project proj = projItem.Object;
                string projectKey = projItem.Key;

                var members = await fbc.Child("Projects").Child(projectKey).Child("Members").OnceAsync<Member>();
                bool isMember = members.Any(m => m.Object.Email == myEmail);

                if (isMember)
                {
                    if (DateTime.Now > proj.Deadline)
                    {
                        finishedProjectsCount++;

                        
                        
                        var myTasksInThisProject = allTasks.Where(t =>
                            t.ProjectName == proj.Name &&
                            t.AssignedTo == myFullName).ToList();

                        foreach (var task in myTasksInThisProject)
                        {
                            if (!task.IsCompleted)
                            {
                                
                                failedTasksCount++;
                            }
                        }
                    }

                   
                    var myCompletedTasks = allTasks.Where(t =>
                        t.ProjectName == proj.Name &&
                        t.AssignedTo == myFullName &&
                        t.IsCompleted).Count();

                    collaboratedCount += myCompletedTasks;
                }
            }

            TotalProjectsValueLabel.Text = finishedProjectsCount.ToString();
            FailedValueLabel.Text = failedTasksCount.ToString();
            CollaboratedValueLabel.Text = collaboratedCount.ToString();
        }
        catch
        {
        }
    }

   
    private void OnBackTapped(object sender, EventArgs e) => Application.Current.MainPage = new HomePage();
    private void OnLogoutClicked(object sender, EventArgs e) { Preferences.Clear(); Application.Current.MainPage = new LoginPage(); }
    private void OnEditProfileClicked(object sender, EventArgs e) => Application.Current.MainPage = new EditProfile();
    private void OnGettingStartClicked(object sender, EventArgs e) => Application.Current.MainPage = new GettingStartedPage();
    private void OnAboutUsClicked(object sender, EventArgs e) => Application.Current.MainPage = new AboutUsPage();
}