using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class ViewTasksPage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ObservableCollection<TaskItem> Tasks { get; set; } = new ObservableCollection<TaskItem>();
    private string _currentProjectName;

    public ViewTasksPage(string projectName)
    {
        InitializeComponent();
        _currentProjectName = projectName;
        ProjectNameLabel.Text = projectName;
        TaskList.ItemsSource = Tasks;
    }

    public class TaskItem { public string Title { get; set; } public string AssignedTo { get; set; } public string Time { get; set; } public bool IsCompleted { get; set; } public string ProjectName { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Cannot load tasks.", "OK");
            return false;
        }
        return true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!IsConnected()) return; // CHECK
        await LoadTasks();
    }

    private async Task LoadTasks()
    {
        try
        {
            Tasks.Clear();
            var collection = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            foreach (var item in collection)
            {
                if (item.Object.ProjectName == _currentProjectName)
                {
                    Tasks.Add(item.Object);
                }
            }
            TaskCountLabel.Text = $"{Tasks.Count} tasks";
        }
        catch { }
    }

    private void OnAddTaskClicked(object sender, EventArgs e) => Application.Current.MainPage = new AddTask(_currentProjectName);
    private void OnBackTapped(object sender, TappedEventArgs e) => Application.Current.MainPage = new HomePage();
}