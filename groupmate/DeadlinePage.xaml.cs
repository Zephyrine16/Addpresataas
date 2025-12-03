namespace groupmate;

public partial class DeadlinePage : ContentPage
{
    private string _projectName; 

    public DeadlinePage(string projectName)
    {
        InitializeComponent();

        _projectName = projectName;

        ProjectDatePicker.Date = DateTime.Now;
        ProjectTimePicker.Time = DateTime.Now.TimeOfDay;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new AddProjectPage();
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
        DateTime date = ProjectDatePicker.Date;
        TimeSpan time = ProjectTimePicker.Time;

        DateTime finalDeadline = date + time;

        Application.Current.MainPage = new CreateCodePage(_projectName, finalDeadline);
    }
}