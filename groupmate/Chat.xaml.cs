using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using System.Linq;

namespace groupmate;

public partial class Chat : ContentPage
{
    FirebaseClient fbc = new FirebaseClient("https://groupmate-8d778-default-rtdb.asia-southeast1.firebasedatabase.app/",
        new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult("LkOXorEute2tH7ok17hkJQT6kNM9Rb5hygdKGccV")
        });

    public ObservableCollection<Message> Messages { get; set; } = new ObservableCollection<Message>();

    private string _currentGroupName;
    private string _myEmail;
    private string _myRealName;

    public Chat(string groupName)
    {
        InitializeComponent();
        _currentGroupName = groupName;
        GroupTitleLabel.Text = groupName;
        _myEmail = Preferences.Get("UserEmail", "");

        MessagesList.ItemsSource = Messages;

        if (IsConnected()) LoadCurrentUser();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (IsConnected()) await LoadMessageHistory();
    }


    public class User { public string FirstName { get; set; } }
    public class Message
    {
        public string Text { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public bool IsMe { get; set; }
        public LayoutOptions Alignment => IsMe ? LayoutOptions.End : LayoutOptions.Start;
        public Color BubbleColor => IsMe ? Color.FromArgb("#8B37CC") : Colors.White;
        public Color TextColor => IsMe ? Colors.White : Color.FromArgb("#3D0066");
        public bool IsNotMe => !IsMe;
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

    private async void OnMessageTapped(object sender, TappedEventArgs e)
    {
        var message = e.Parameter as Message;

        if (message != null)
        {
            string action = await DisplayActionSheet("Options", "Cancel", null, "Add to Task?");

            if (action == "Add to Task?")
            {
                Application.Current.MainPage = new AddTask(_currentGroupName, message.Text);
            }
        }
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        if (!IsConnected()) return;
        string text = MessageEntry.Text;
        if (string.IsNullOrWhiteSpace(text)) return;

        var newMessage = new Message
        {
            Text = text,
            SenderName = _myRealName ?? "Member",
            SenderEmail = _myEmail,
            IsMe = true
        };

        Messages.Add(newMessage);
        MessageEntry.Text = string.Empty;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(50);
            MessagesList.ScrollTo(Messages.Count - 1, position: ScrollToPosition.End, animate: true);
        });

        try
        {
            await fbc.Child("Chats").Child(_currentGroupName).PostAsync(newMessage);
        }
        catch { }
    }

    private async void LoadCurrentUser()
    {
        string userKey = Preferences.Get("UserKey", "");
        if (!string.IsNullOrEmpty(userKey))
        {
            try
            {
                var user = await fbc.Child("Users").Child(userKey).OnceSingleAsync<User>();
                if (user != null) _myRealName = user.FirstName;
            }
            catch { _myRealName = "Me"; }
        }
    }

    private async Task LoadMessageHistory()
    {
        try
        {
            var collection = await fbc.Child("Chats").Child(_currentGroupName).OnceAsync<Message>();
            Messages.Clear();
            foreach (var item in collection)
            {
                var msg = item.Object;
                msg.IsMe = (msg.SenderEmail == _myEmail);
                Messages.Add(msg);
            }
            if (Messages.Count > 0)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    MessagesList.ScrollTo(Messages.Count - 1, position: ScrollToPosition.End, animate: false);
                });
            }
        }
        catch { }
    }

    private void OnBackClicked(object sender, EventArgs e) => Application.Current.MainPage = new HomePage();
    private void OnInfoClicked(object sender, EventArgs e) => Application.Current.MainPage = new GroupInfoPage(GroupTitleLabel.Text);
}