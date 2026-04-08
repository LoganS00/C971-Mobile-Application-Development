namespace SchoolApp.Pages;

using SchoolApp.Models;
using Plugin.LocalNotification;

[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(TermId), "termId")]


public partial class CourseDetailPage : ContentPage
{
    private LocalDBServices _db;
    private int _termId;
    private Course _course;
    private int _courseId;

    public string CourseId
    {
        set => _courseId = int.Parse(value);
    }

    public string TermId
    {
        set => _termId = int.Parse(value);
    }
    

    public CourseDetailPage()
    {
        InitializeComponent();
        _db = App.Database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_courseId != 0)
        {
            _course = await _db.GetCourseById(_courseId);
        }
        else
        {
            _course = new Course
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                TermId = _termId
            };
        }

        //  LOAD EVERYTHING INTO UI

        NameEntry.Text = _course.Name;
        StartDatePicker.Date = _course.StartDate;
        EndDatePicker.Date = _course.EndDate;

        StatusPicker.SelectedItem = _course.Status;
        NotesEditor.Text = _course.Notes;

        InstructorNameEntry.Text = _course.InstructorName;
        InstructorPhoneEntry.Text = _course.InstructorPhone;
        InstructorEmailEntry.Text = _course.InstructorEmail;

        
        NotesEditor.Text = _course.Notes;

        StartNotifySwitch.IsToggled = _course.NotifyStart;
        EndNotifySwitch.IsToggled = _course.NotifyEnd;

        var assessments = await _db.GetAssessmentsByCourse(_course.Id);
        _course.Assessments = assessments;
        BindingContext = _course;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // VALIDATION
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Error", "Course title is required", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(InstructorNameEntry.Text))
        {
            await DisplayAlert("Error", "Instructor name is required", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(InstructorPhoneEntry.Text))
        {
            await DisplayAlert("Error", "Instructor phone is required", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(InstructorEmailEntry.Text) ||
            !InstructorEmailEntry.Text.Contains("@"))
        {
            await DisplayAlert("Error", "Valid email required", "OK");
            return;
        }

        if (EndDatePicker.Date < StartDatePicker.Date)
        {
            await DisplayAlert("Error", "End date must be after start date", "OK");
            return;
        }

        // ASSIGN VALUES
        _course.Name = NameEntry.Text;
        _course.StartDate = StartDatePicker.Date;
        _course.EndDate = EndDatePicker.Date;
        _course.Status = StatusPicker.SelectedItem?.ToString();

        _course.InstructorName = InstructorNameEntry.Text;
        _course.InstructorPhone = InstructorPhoneEntry.Text;
        _course.InstructorEmail = InstructorEmailEntry.Text;

        _course.TermId = _termId;
        _course.Notes = NotesEditor.Text;

        _course.Notes = NotesEditor.Text;

        _course.NotifyStart = StartNotifySwitch.IsToggled;
        _course.NotifyEnd = EndNotifySwitch.IsToggled;

        // SAVE FIRST 
        if (_course.Id == 0)
            await _db.CreateCourse(_course);
        else
            await _db.UpdateCourse(_course);

        // NOW notifications (ID exists now)
        if (_course.NotifyStart)
        {
            var request = new NotificationRequest
            {
                NotificationId = _course.Id * 10 + 1,
                Title = "Course Starting",
                Description = $"{_course.Name} starts today!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = _course.StartDate
                }
            };

            await LocalNotificationCenter.Current.Show(request);
        }

        if (_course.NotifyEnd)
        {
            var request = new NotificationRequest
            {
                NotificationId = _course.Id * 10 + 2,
                Title = "Course Ending",
                Description = $"{_course.Name} ends today!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = _course.EndDate
                }
            };

            await LocalNotificationCenter.Current.Show(request);
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_course == null) return;

        await _db.DeleteCourse(_course);
        await Shell.Current.GoToAsync("..");
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NotesEditor.Text))
        {
            await DisplayAlert("Error", "No notes to share", "OK");
            return;
        }

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Text = NotesEditor.Text,
            Title = "Course Notes"
        });
    }

    private async void OnAddAssessmentClicked(object sender, EventArgs e)
    {
        var existing = await _db.GetAssessmentsByCourse(_course.Id);

        if (existing.Count >= 2)
        {
            await DisplayAlert("Limit", "Only 2 assessments allowed", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"AssessmentPage?courseId={_course.Id}");
    }

    private async void OnEditAssessmentClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var assessment = button?.BindingContext as Assessment;

        if (assessment == null)
            return;

        await Shell.Current.GoToAsync(
            $"AssessmentPage?courseId={_course.Id}&assessmentId={assessment.Id}");
    }

}