using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Networking;
using System.Globalization; 

namespace groupmate;

public partial class HomePage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public HomePage()
    {
        InitializeComponent();
    }

    public class User { public string SessionToken { get; set; } }

    public class Project
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Color { get; set; }
        public string CreatorEmail { get; set; }
        public DateTime Deadline { get; set; } 
        public int Progress { get; set; }
    }

    public class TaskItem { public string ProjectName { get; set; } public bool IsCompleted { get; set; } }
    public class Member { public string Email { get; set; } }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!IsConnected()) return;

        LoadingOverlay.IsVisible = true;
        await CheckSessionValidity();
        await LoadProjects();
        LoadingOverlay.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        if (IsConnected()) await LoadProjects();
        ProjectsRefreshView.IsRefreshing = false;
    }

    private async Task LoadProjects()
    {
        try
        {
            string myEmail = Preferences.Get("UserEmail", "");
            if (string.IsNullOrEmpty(myEmail)) return;

            var projectData = await fbc.Child("Projects").OnceAsync<Project>();
            var taskData = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            var allTasks = taskData.Select(t => t.Object).ToList();

            var list = new List<Project>();

            foreach (var item in projectData)
            {
                Project proj = item.Object;
                string projectKey = item.Key;

                if (proj.Deadline < DateTime.Now)
                {
                    await DeleteExpiredProject(projectKey, proj.Name);
                    continue;
                }

                bool shouldShow = false;

                if (proj.CreatorEmail == myEmail) shouldShow = true;

                if (!shouldShow)
                {
                    var members = await fbc.Child("Projects").Child(projectKey).Child("Members").OnceAsync<Member>();
                    if (members.Any(m => m.Object.Email == myEmail)) shouldShow = true;
                }

                if (shouldShow)
                {
                    var projectTasks = allTasks.Where(t => t.ProjectName == proj.Name).ToList();
                    int total = projectTasks.Count;
                    int completed = projectTasks.Count(t => t.IsCompleted);

                    if (total > 0)
                        proj.Progress = (int)Math.Round((double)completed / total * 100);
                    else
                        proj.Progress = 0;

                    list.Add(proj);
                }
            }
            ProjectsList.ItemsSource = list;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading: {ex.Message}");
        }
    }

    private async Task DeleteExpiredProject(string key, string name)
    {
        try
        {
            await fbc.Child("Projects").Child(key).DeleteAsync();

            var allTasks = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            foreach (var task in allTasks)
            {
                if (task.Object.ProjectName == name)
                {
                    await fbc.Child("Tasks").Child(task.Key).DeleteAsync();
                }
            }
            Console.WriteLine($"Expired project '{name}' was auto-deleted.");
        }
        catch { }
    }

    private async void OnShareCodeTapped(object sender, TappedEventArgs e)
    {
        var label = sender as Label;
        string code = ((TapGestureRecognizer)label.GestureRecognizers[0]).CommandParameter as string;
        if (!string.IsNullOrEmpty(code))
        {
            await Clipboard.Default.SetTextAsync(code);
            await DisplayAlert("Copied", "Project ID copied!", "OK");
        }
    }

    private void OnChatButtonTapped(object sender, TappedEventArgs e)
    {
        var border = sender as Border;
        string name = ((TapGestureRecognizer)border.GestureRecognizers[0]).CommandParameter as string;
        if (!string.IsNullOrEmpty(name)) Application.Current.MainPage = new Chat(name);
    }

    private void OnProjectCardTapped(object sender, TappedEventArgs e)
    {
        var border = sender as Border;
        string name = ((TapGestureRecognizer)border.GestureRecognizers[0]).CommandParameter as string;
        if (!string.IsNullOrEmpty(name)) Application.Current.MainPage = new ViewTasksPage(name);
    }

    private void OnNotificationClicked(object sender, EventArgs e) => Application.Current.MainPage = new Notification();
    private void OnProfileClicked(object sender, EventArgs e) => Application.Current.MainPage = new ProfilePage();
    private void OnAddProjectTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new AddProjectPage();
    private void OnJoinProjectTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new JoinProjectPage();

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "You are offline.", "OK");
            return false;
        }
        return true;
    }

    private async Task CheckSessionValidity()
    {
        string savedToken = Preferences.Get("SessionToken", "");
        string userKey = Preferences.Get("UserKey", "");

        if (string.IsNullOrEmpty(savedToken) || string.IsNullOrEmpty(userKey))
        {
            await ForceLogout();
            return;
        }

        try
        {
            var serverUser = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
            if (serverUser == null || serverUser.SessionToken != savedToken)
            {
                await DisplayAlert("Session Expired", "Please login again.", "OK");
                await ForceLogout();
            }
        }
        catch { }
    }

    private async Task ForceLogout()
    {
        Preferences.Clear();
        Application.Current.MainPage = new LoginPage();
    }
}