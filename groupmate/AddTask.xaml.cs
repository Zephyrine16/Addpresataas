using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using System.Linq;
using Microsoft.Maui.Networking;

namespace groupmate;

public partial class AddTask : ContentPage
{
    private string _currentProjectName;
    private string _selectedTime;

    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public AddTask(string projectName)
    {
        InitializeComponent();
        _currentProjectName = projectName;
        ProjectNameLabel.Text = projectName;
        _selectedTime = DateTime.Now.ToShortTimeString();
        TimeDisplayLabel.Text = _selectedTime;

        LoadMembers();
    }
    
    public class Project { public string Name { get; set; } }
    public class Member { public string FullName { get; set; } }
    public class TaskItem { public string Title { get; set; } public string AssignedTo { get; set; } public string Time { get; set; } public bool IsCompleted { get; set; } public string ProjectName { get; set; } }

    private bool IsConnected()
    {
        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
        {
            DisplayAlert("No Internet", "Check connection.", "OK");
            return false;
        }
        return true;
    }

    private async void LoadMembers()
    {
        if (!IsConnected()) return; 

        try
        {
            var projects = await fbc.Child("Projects").OnceAsync<Project>();
            var targetProject = projects.FirstOrDefault(p => p.Object.Name == _currentProjectName);

            if (targetProject != null)
            {
                var memberList = await fbc.Child("Projects").Child(targetProject.Key).Child("Members").OnceAsync<Member>();
                MemberPicker.Items.Clear();
                if (memberList.Count > 0)
                {
                    MemberPicker.Items.Add("Unassigned");
                    foreach (var item in memberList) MemberPicker.Items.Add(item.Object.FullName);
                }
                else
                {
                    MemberPicker.Items.Add("No members available");
                    MemberPicker.IsEnabled = false;
                }
            }
        }
        catch { MemberPicker.Items.Add("Unassigned"); }
    }

    private void OnTimeSelected(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "Time")
        {
            var time = DateTime.Today.Add(RealTimePicker.Time);
            _selectedTime = time.ToString("h:mm tt");
            TimeDisplayLabel.Text = _selectedTime;
        }
    }

    private async void OnCreateTaskClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return;

        string taskName = TaskNameEntry.Text;
        string member = MemberPicker.IsEnabled && MemberPicker.SelectedIndex != -1 ? MemberPicker.SelectedItem.ToString() : "Unassigned";
        if (member == "No members available") member = "Unassigned";

        if (string.IsNullOrWhiteSpace(taskName))
        {
            await DisplayAlert("Error", "Enter task name", "OK");
            return;
        }

        try
        {
            var newTask = new TaskItem
            {
                Title = taskName,
                AssignedTo = member,
                Time = _selectedTime,
                IsCompleted = false,
                ProjectName = _currentProjectName
            };

            await fbc.Child("Tasks").PostAsync(newTask);
            await DisplayAlert("Success", "Task Added!", "OK");
            Application.Current.MainPage = new ViewTasksPage(_currentProjectName);
        }
        catch (Exception ex) { await DisplayAlert("Error", "Failed to save", "OK"); }
    }

    private void OnBackClicked(object sender, EventArgs e) => Application.Current.MainPage = new ViewTasksPage(_currentProjectName);
}