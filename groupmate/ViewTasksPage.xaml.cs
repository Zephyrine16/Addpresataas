using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using Microsoft.Maui.Networking;
using System.Globalization;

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

    public class TaskItem
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public string AssignedTo { get; set; }
        public string Time { get; set; } 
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
                    var task = item.Object;
                    task.Key = item.Key;

                    DateTime taskDeadline;
                    bool hasValidDate = DateTime.TryParseExact(task.Time, "MMM dd, h:mm tt",
                                                               CultureInfo.InvariantCulture,
                                                               DateTimeStyles.None,
                                                               out taskDeadline);

                    if (hasValidDate && taskDeadline < DateTime.Now)
                    {
                        await fbc.Child("Tasks").Child(task.Key).DeleteAsync();
                        continue; 
                    }

                    Tasks.Add(task);
                }
            }
            UpdateCount();
        }
        catch { }
    }

    private async void OnTaskStatusChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!IsConnected()) return;

        var checkBox = sender as CheckBox;
        var task = checkBox?.BindingContext as TaskItem;

        if (task != null && !string.IsNullOrEmpty(task.Key))
        {
            try
            {
                await fbc.Child("Tasks")
                         .Child(task.Key)
                         .Child("IsCompleted")
                         .PutAsync(e.Value.ToString().ToLower());
            }
            catch { }
        }
    }

    private async void OnDeleteTaskInvoked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        var task = swipeItem?.CommandParameter as TaskItem;

        if (task == null) return;

        bool confirm = await DisplayAlert("Delete Task", $"Delete '{task.Title}'?", "Yes", "No");
        if (!confirm) return;

        try
        {
            await fbc.Child("Tasks").Child(task.Key).DeleteAsync();
            Tasks.Remove(task);
            UpdateCount();
        }
        catch { await DisplayAlert("Error", "Failed to delete task", "OK"); }
    }

    private void UpdateCount()
    {
        TaskCountLabel.Text = $"{Tasks.Count} tasks";
    }

    private void OnAddTaskClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new AddTask(_currentProjectName);
    }

    private void OnBackTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }
}