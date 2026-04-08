using SchoolApp.Models;
namespace SchoolApp.Pages;
using Plugin.LocalNotification;


[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(AssessmentId), "assessmentId")]
public partial class AssessmentPage : ContentPage
{
    private LocalDBServices _db;

    private int _courseId;
    private int _assessmentId;
    private Assessment _assessment;

    public string CourseId
    {
        set => _courseId = int.Parse(value);
    }

    public string AssessmentId
    {
        set => _assessmentId = int.Parse(value);
    }

    public AssessmentPage()
    {
        InitializeComponent();
        _db = App.Database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // EDIT MODE
        if (_assessmentId != 0)
        {
            _assessment = await _db.GetAssessmentById(_assessmentId);
        }
        else
        {
            _assessment = new Assessment
            {
                CourseId = _courseId,
                DueDate = DateTime.Now
            };
        }

        // LOAD INTO UI
        TitleEntry.Text = _assessment.Title;
        DueDatePicker.Date = _assessment.DueDate;
        StartDatePicker.Date = _assessment.StartDate;

        if (!string.IsNullOrEmpty(_assessment.Type))
            TypePicker.SelectedItem = _assessment.Type;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // VALIDATION
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Title is required", "OK");
            return;
        }

        if (TypePicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Select assessment type", "OK");
            return;
        }

        // LOAD EXISTING ASSESSMENTS
        var existing = await _db.GetAssessmentsByCourse(_courseId);

        string selectedType = TypePicker.SelectedItem.ToString();

        //  RULE: ONLY 2 TOTAL + NO DUPLICATE TYPE
        if (_assessmentId == 0) // only when adding
        {
            if (existing.Count >= 2)
            {
                await DisplayAlert("Limit", "Only 2 assessments allowed.", "OK");
                return;
            }

            if (existing.Any(a => a.Type == selectedType))
            {
                await DisplayAlert("Error", $"A {selectedType} assessment already exists.", "OK");
                return;
            }
        }

        

        // ASSIGN VALUES
        _assessment.Title = TitleEntry.Text;
        _assessment.Type = selectedType;
        _assessment.DueDate = DueDatePicker.Date;
        _assessment.CourseId = _courseId;
        _assessment.StartDate = StartDatePicker.Date;

        // SAVE
        if (_assessment.Id == 0)
            await _db.CreateAssessment(_assessment);
        else
            await _db.UpdateAssessment(_assessment);

        await Shell.Current.GoToAsync("..");

        if (NotifySwitch.IsToggled)
        {
            var request = new NotificationRequest
            {
                NotificationId = _assessment.Id,
                Title = "Assessment Due",
                Description = $"{_assessment.Title} is due today!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = _assessment.DueDate
                }
            };

            await LocalNotificationCenter.Current.Show(request);
        }

        if (StartNotifySwitch.IsToggled)
        {
            var startRequest = new NotificationRequest
            {
                NotificationId = _assessment.Id + 1000, // unique id
                Title = "Assessment Starting",
                Description = $"{_assessment.Title} starts today!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = _assessment.StartDate
                }
            };

            await LocalNotificationCenter.Current.Show(startRequest);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_assessment == null || _assessment.Id == 0)
        {
            await DisplayAlert("Error", "Nothing to delete", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Delete",
            "Are you sure you want to delete this assessment?",
            "Yes", "No");

        if (!confirm)
            return;

        await _db.DeleteAssessment(_assessment);
        await Shell.Current.GoToAsync("..");
    }
}