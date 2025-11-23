using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Networking;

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
        public int Progress { get; set; }
    }
    public class TaskItem { public string ProjectName { get; set; } public bool IsCompleted { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "You are offline. Data may be outdated.", "OK");
            return false;
        }
        return true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!IsConnected()) return;

        await CheckSessionValidity();
        await LoadProjects();
    }

    private async Task LoadProjects()
    {
        try
        {
            var projectData = await fbc.Child("Projects").OnceAsync<Project>();
            var taskData = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            var allTasks = taskData.Select(t => t.Object).ToList();

            var list = new List<Project>();

            foreach (var item in projectData)
            {
                Project proj = item.Object;
                var projectTasks = allTasks.Where(t => t.ProjectName == proj.Name).ToList();

                int total = projectTasks.Count;
                int completed = projectTasks.Count(t => t.IsCompleted);

                if (total > 0)
                {
                    double percentage = (double)completed / total * 100;
                    proj.Progress = (int)Math.Round(percentage);
                }
                list.Add(proj);
            }
            ProjectsList.ItemsSource = list;
        }
        catch { }
    }

    private async void OnShareCodeTapped(object sender, TappedEventArgs e)
    {
        var label = sender as Label;
        var gesture = label?.GestureRecognizers[0] as TapGestureRecognizer;
        string code = gesture?.CommandParameter as string;
        if (!string.IsNullOrEmpty(code))
        {
            await Clipboard.Default.SetTextAsync(code);
            await DisplayAlert("Copied", "Project ID copied!", "OK");
        }
    }

    private void OnChatButtonTapped(object sender, TappedEventArgs e)
    {
        var border = sender as Border;
        var gesture = border?.GestureRecognizers[0] as TapGestureRecognizer;
        string name = gesture?.CommandParameter as string;
        if (!string.IsNullOrEmpty(name)) Application.Current.MainPage = new Chat(name);
    }

    private void OnProjectCardTapped(object sender, TappedEventArgs e)
    {
        var border = sender as Border;
        var gesture = border?.GestureRecognizers[0] as TapGestureRecognizer;
        string name = gesture?.CommandParameter as string;
        if (!string.IsNullOrEmpty(name)) Application.Current.MainPage = new ViewTasksPage(name);
    }

    private void OnNotificationClicked(object sender, EventArgs e) => Application.Current.MainPage = new Notification();
    private void OnProfileClicked(object sender, EventArgs e) => Application.Current.MainPage = new ProfilePage();
    private void OnAddProjectTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new AddProjectPage();
    private void OnJoinProjectTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new JoinProjectPage();

    private async Task CheckSessionValidity()
    {
    }

    private async Task ForceLogout() { Preferences.Clear(); Application.Current.MainPage = new LoginPage(); }
}