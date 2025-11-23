using Firebase.Database;
using Firebase.Database.Query;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Graphics;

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

    // Required for the progress circle logic
    private CircularDrawable _progressDrawable;

    public GroupInfoPage(string projectName)
    {
        InitializeComponent();
        _currentProjectName = projectName;
        GroupNameLabel.Text = projectName;

        // Initialize Drawing
        _progressDrawable = new CircularDrawable();
        ProgressView.Drawable = _progressDrawable;

        MembersList.ItemsSource = Members;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGroupData();
    }

    // Models
    public class Member { public string FullName { get; set; } public string Email { get; set; } }
    public class Project { public string Name { get; set; } }
    public class TaskItem { public string ProjectName { get; set; } public bool IsCompleted { get; set; } }

    private async Task LoadGroupData()
    {
        try
        {
            var projects = await fbc.Child("Projects").OnceAsync<Project>();
            var targetProject = projects.FirstOrDefault(p => p.Object.Name == _currentProjectName);

            if (targetProject != null)
            {
                Members.Clear();
                var memberList = await fbc.Child("Projects").Child(targetProject.Key).Child("Members").OnceAsync<Member>();

                if (memberList.Count > 0)
                {
                    foreach (var item in memberList) Members.Add(item.Object);
                }
                else
                {
                    Members.Add(new Member { FullName = "No members yet" });
                }

                var allTasks = await fbc.Child("Tasks").OnceAsync<TaskItem>();
                var myTasks = allTasks.Where(t => t.Object.ProjectName == _currentProjectName).ToList();

                int total = myTasks.Count;
                int completed = myTasks.Count(t => t.Object.IsCompleted);

                if (total > 0)
                {
                    double percentage = (double)completed / total;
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

    // --- THIS IS THE FIX FOR YOUR BACK BUTTON ---
    // Since your XAML uses an ImageButton with 'Clicked="OnBackClicked"', 
    // this signature matches it perfectly.
    private void OnBackClicked(object sender, EventArgs e)
    {
        // Go back to Chat Page
        Application.Current.MainPage = new Chat(_currentProjectName);
    }

    private void OnAddTaskTapped(object sender, TappedEventArgs e)
    {
        Application.Current.MainPage = new AddTask(_currentProjectName);
    }

    private async void OnLeaveTapped(object sender, TappedEventArgs e)
    {
        bool confirm = await DisplayAlert("Leave Group", "Are you sure?", "Yes", "No");
        if (confirm)
        {
            await DisplayAlert("Left", "You have left the group.", "OK");
            Application.Current.MainPage = new HomePage();
        }
    }
}

// Drawing Class (Keep this)
public class CircularDrawable : IDrawable
{
    public double Progress { get; set; } = 0;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float size = 50;
        float stroke = 5;
        float offset = (float)dirtyRect.Width / 2 - (size / 2);

        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeSize = stroke;

        canvas.StrokeColor = Colors.White.WithAlpha(0.3f);
        canvas.DrawEllipse(offset, offset, size, size);

        if (Progress > 0)
        {
            canvas.StrokeColor = Colors.White;
            float startAngle = 90;
            float endAngle = startAngle - (float)(360 * Progress);
            canvas.DrawArc(offset, offset, size, size, startAngle, endAngle, true, false);
        }
    }
}