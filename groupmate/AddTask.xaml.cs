using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using System.Collections.Generic;
using System.Linq;

namespace groupmate;

public partial class AddTask : ContentPage
{
    private string _currentProjectName;
    private string _selectedTime;
    private string _currentUserName = "Me";
    private List<Member> _membersData = new List<Member>();

    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public AddTask(string projectName, string initialTaskTitle = "")
    {
        InitializeComponent();
        _currentProjectName = projectName;
        ProjectNameLabel.Text = projectName;

        _selectedTime = DateTime.Now.ToShortTimeString();
        TimeDisplayLabel.Text = _selectedTime;
        TaskDatePicker.Date = DateTime.Now;

        if (!string.IsNullOrEmpty(initialTaskTitle))
        {
            TaskNameEntry.Text = initialTaskTitle;
        }

        if (IsConnected())
        {
            FetchCurrentUserName();
            LoadMembers();
        }
    }

    public class Project { public string Name { get; set; } }
    public class Member { public string FullName { get; set; } public string Email { get; set; } }
    public class User { public string FirstName { get; set; } public string LastName { get; set; } }

    public class TaskItem
    {
        public string Title { get; set; }
        public string AssignedTo { get; set; }
        public string Time { get; set; }
        public bool IsCompleted { get; set; }
        public string ProjectName { get; set; }
    }

    public class NotificationItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Time { get; set; }
        public string TargetEmail { get; set; }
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

    private async void FetchCurrentUserName()
    {
        string userKey = Preferences.Get("UserKey", "");
        if (!string.IsNullOrEmpty(userKey))
        {
            try
            {
                var user = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
                if (user != null) _currentUserName = $"{user.FirstName} {user.LastName}";
            }
            catch { }
        }
    }

    private async void LoadMembers()
    {
        try
        {
            var projects = await fbc.Child("Projects").OnceAsync<Project>();
            var targetProject = projects.FirstOrDefault(p => p.Object.Name == _currentProjectName);

            if (targetProject != null)
            {
                var memberList = await fbc.Child("Projects").Child(targetProject.Key).Child("Members").OnceAsync<Member>();

                MemberPicker.Items.Clear();
                _membersData.Clear();

                MemberPicker.Items.Add("Assign Task to Me");

                if (memberList.Count > 0)
                {
                    foreach (var item in memberList)
                    {
                        if (item.Object.FullName != _currentUserName)
                        {
                            MemberPicker.Items.Add(item.Object.FullName);
                        }
                        _membersData.Add(item.Object);
                    }
                }
            }
        }
        catch { MemberPicker.Items.Add("Assign Task to Me"); }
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
        string selectedOption = MemberPicker.SelectedItem?.ToString();
        string finalName = "Unassigned";
        string finalEmail = "";

        if (MemberPicker.IsEnabled && MemberPicker.SelectedIndex != -1)
        {
            if (selectedOption == "Assign Task to Me")
            {
                finalName = _currentUserName;
            }
            else
            {
                finalName = selectedOption;
                var mem = _membersData.FirstOrDefault(m => m.FullName == finalName);
                if (mem != null) finalEmail = mem.Email;
            }
        }

        if (string.IsNullOrWhiteSpace(taskName))
        {
            await DisplayAlert("Error", "Please enter a task name", "OK");
            return;
        }

        string fullDateTime = $"{TaskDatePicker.Date.ToString("MMM dd")}, {_selectedTime}";

        try
        {
            var newTask = new TaskItem
            {
                Title = taskName,
                AssignedTo = finalName,
                Time = fullDateTime,
                IsCompleted = false,
                ProjectName = _currentProjectName
            };

            await fbc.Child("Tasks").PostAsync(newTask);

            if (!string.IsNullOrEmpty(finalEmail))
            {
                var notif = new NotificationItem
                {
                    Title = "New Task Assigned",
                    Description = $"You have been assigned to '{taskName}' in {_currentProjectName}",
                    Time = DateTime.Now.ToString("MMM dd, h:mm tt"),
                    TargetEmail = finalEmail
                };
                await fbc.Child("Notifications").PostAsync(notif);
            }

            await DisplayAlert("Success", "Task Added!", "OK");
            Application.Current.MainPage = new ViewTasksPage(_currentProjectName);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to save: " + ex.Message, "OK");
        }
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new ViewTasksPage(_currentProjectName);
    }
}