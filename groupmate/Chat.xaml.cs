using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;

namespace groupmate;

public partial class Chat : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ObservableCollection<Message> Messages { get; set; } = new ObservableCollection<Message>();

    private string _myRealName = "Loading...";

    public Chat(string groupName)
    {
        InitializeComponent();

        GroupTitleLabel.Text = groupName;
        MessagesList.ItemsSource = Messages;

        LoadCurrentUser();
    }

    public class User { public string FirstName { get; set; } }

    public class Message
    {
        public string Text { get; set; }
        public string SenderName { get; set; }
        public bool IsMe { get; set; }

        public LayoutOptions Alignment => IsMe ? LayoutOptions.End : LayoutOptions.Start;
        public Color BubbleColor => IsMe ? Color.FromArgb("#8B37CC") : Colors.White;
        public Color TextColor => IsMe ? Colors.White : Color.FromArgb("#3D0066");

        public bool IsNotMe => !IsMe;
    }

    private async void LoadCurrentUser()
    {
        string userKey = Preferences.Get("UserKey", "");
        if (string.IsNullOrEmpty(userKey)) return;

        try
        {
            var user = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
            if (user != null)
            {
                _myRealName = user.FirstName;
            }
        }
        catch
        {
            _myRealName = "Unknown";
        }
    }

    private void OnSendClicked(object sender, EventArgs e)
    {
        string text = MessageEntry.Text;

        if (string.IsNullOrWhiteSpace(text)) return;

        var newMessage = new Message
        {
            Text = text,
            SenderName = _myRealName, 
            IsMe = true
        };

        Messages.Add(newMessage);
        MessageEntry.Text = string.Empty;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(100);
            MessagesList.ScrollTo(Messages.Count - 1, position: ScrollToPosition.End, animate: true);
        });
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new HomePage();
    }

    private void OnInfoClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new GroupInfoPage(GroupTitleLabel.Text);
    }
}