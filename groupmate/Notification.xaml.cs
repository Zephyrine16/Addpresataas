using System.Collections.ObjectModel;

namespace groupmate;

public partial class Notification : ContentPage
{
    public Notification()
    {
        InitializeComponent();
    }

    public class NotificationItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Time { get; set; }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var notifications = new ObservableCollection<NotificationItem>
        {
            new NotificationItem { Title = "New Task Assigned", Description = "You have been assigned to 'Wireframe'", Time = "2m ago" },
            new NotificationItem { Title = "Group Update", Description = "John added a new file to IMP Group", Time = "1h ago" },
            new NotificationItem { Title = "Meeting Reminder", Description = "Stand-up meeting at 4:00 PM", Time = "3h ago" },
            new NotificationItem { Title = "Welcome!", Description = "Welcome to GroupMate app.", Time = "1d ago" }
        };

        NotificationList.ItemsSource = notifications;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }
}