using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace groupmate;

public partial class GroupInfoPage : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ObservableCollection<Member> Members { get; set; } = new ObservableCollection<Member>();
    private string _currentProjectName;
    private string _projectKey;
    private CircularDrawable _progressDrawable;

    public GroupInfoPage(string projectName)
    {
        InitializeComponent();
        _currentProjectName = projectName;
        GroupNameLabel.Text = projectName;

        _progressDrawable = new CircularDrawable();
        ProgressView.Drawable = _progressDrawable;

        MembersList.ItemsSource = Members;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGroupData();
    }

    public class Member { public string FullName { get; set; } public string Email { get; set; } }
    public class Project { public string Name { get; set; } public string CreatorEmail { get; set; } }
    public class TaskItem { public string ProjectName { get; set; } public bool IsCompleted { get; set; } }

    private async Task LoadGroupData()
    {
        try
        {
            string myEmail = Preferences.Get("UserEmail", "");

            var projects = await fbc.Child("Projects").OnceAsync<Project>();
            var targetProject = projects.FirstOrDefault(p => p.Object.Name == _currentProjectName);

            if (targetProject != null)
            {
                _projectKey = targetProject.Key;

                if (targetProject.Object.CreatorEmail == myEmail)
                {
                    DeleteGroupButton.IsVisible = true;
                    LeaveGroupButton.IsVisible = false;
                }
                else
                {
                    DeleteGroupButton.IsVisible = false;
                    LeaveGroupButton.IsVisible = true;
                }

                Members.Clear();
                var memberList = await fbc.Child("Projects").Child(targetProject.Key).Child("Members").OnceAsync<Member>();

                if (memberList.Count > 0)
                {
                    foreach (var item in memberList) Members.Add(item.Object);
                }
                else { Members.Add(new Member { FullName = "No members yet" }); }

                var allTasks = await fbc.Child("Tasks").OnceAsync<TaskItem>();
                var myTasks = allTasks.Where(t => t.Object.ProjectName == _currentProjectName).ToList();

                double total = (double)myTasks.Count;
                double completed = (double)myTasks.Count(t => t.Object.IsCompleted);

                if (total > 0)
                {
                    double percentage = completed / total;
                    ProgressLabel.Text = $"{Math.Round(percentage * 100)}%";
                    _progressDrawable.Progress = percentage;
                    ProgressView.Invalidate();
                }
                else
                {
                    ProgressLabel.Text = "0%";
                    _progressDrawable.Progress = 0;
                    ProgressView.Invalidate();
                }
            }
        }
        catch { ProgressLabel.Text = "Err"; }
    }


    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new Chat(_currentProjectName);
    }

    private void OnAddTaskTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new AddTask(_currentProjectName);
    }

    private async void OnLeaveTapped(object sender, TappedEventArgs e)
    {
        bool confirm = await DisplayAlert("Leave", "Leave this group?", "Yes", "No");
        if (!confirm) return;

        try
        {
            string myEmail = Preferences.Get("UserEmail", "");

            var members = await fbc.Child("Projects").Child(_projectKey).Child("Members").OnceAsync<Member>();
            var myEntry = members.FirstOrDefault(m => m.Object.Email == myEmail);

            if (myEntry != null)
            {
                await fbc.Child("Projects").Child(_projectKey).Child("Members").Child(myEntry.Key).DeleteAsync();
                await DisplayAlert("Success", "You left the group.", "OK");
                Application.Current.MainPage = new HomePage();
            }
        }
        catch { await DisplayAlert("Error", "Failed to leave.", "OK"); }
    }

    private async void OnDeleteTapped(object sender, TappedEventArgs e)
    {
        bool confirm = await DisplayAlert("Delete", "Delete this group PERMANENTLY?", "Delete", "Cancel");
        if (!confirm) return;

        try
        {
            await fbc.Child("Projects").Child(_projectKey).DeleteAsync();

            var allTasks = await fbc.Child("Tasks").OnceAsync<TaskItem>();
            foreach (var t in allTasks)
            {
                if (t.Object.ProjectName == _currentProjectName)
                    await fbc.Child("Tasks").Child(t.Key).DeleteAsync();
            }

            await DisplayAlert("Deleted", "Group deleted.", "OK");
            Application.Current.MainPage = new HomePage();
        }
        catch { await DisplayAlert("Error", "Failed to delete.", "OK"); }
    }
}

public class CircularDrawable : IDrawable
{
    public double Progress { get; set; } = 0;
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float size = 50; float stroke = 5; float offset = (float)dirtyRect.Width / 2 - (size / 2);
        canvas.StrokeLineCap = LineCap.Round; canvas.StrokeSize = stroke;
        canvas.StrokeColor = Colors.White.WithAlpha(0.3f); canvas.DrawEllipse(offset, offset, size, size);
        if (Progress > 0)
        {
            canvas.StrokeColor = Colors.White;
            float startAngle = 90; float endAngle = startAngle - (float)(360 * Progress);
            canvas.DrawArc(offset, offset, size, size, startAngle, endAngle, true, false);
        }
    }
}