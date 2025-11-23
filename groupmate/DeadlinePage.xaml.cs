namespace groupmate;

public partial class DeadlinePage : ContentPage
{
    private string _projectName; // Variable to store the name

    // 1. UPDATE CONSTRUCTOR: Accept string projectName
    public DeadlinePage(string projectName)
    {
        InitializeComponent();

        _projectName = projectName; // Save it for later

        // Set default date/time
        ProjectDatePicker.Date = DateTime.Now;
        ProjectTimePicker.Time = DateTime.Now.TimeOfDay;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        // Go back to the Add Project code entry screen
        Application.Current.MainPage = new AddProjectPage();
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
        // 1. Capture the data
        DateTime date = ProjectDatePicker.Date;
        TimeSpan time = ProjectTimePicker.Time;

        // Combine them into one DateTime object
        DateTime finalDeadline = date + time;

        // 2. Navigate to the Create Code Page
        // We pass BOTH the name and the deadline to the final step
        Application.Current.MainPage = new CreateCodePage(_projectName, finalDeadline);
    }
}