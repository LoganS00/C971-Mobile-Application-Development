namespace SchoolApp.Pages;

using SchoolApp.Models;

[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(TermId), "termId")]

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

        InstructorNameEntry.Text = _course.InstructorName;
        InstructorPhoneEntry.Text = _course.InstructorPhone;
        InstructorEmailEntry.Text = _course.InstructorEmail;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        //  VALIDATION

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

        //  ASSIGN VALUES
        _course.Name = NameEntry.Text;
        _course.StartDate = StartDatePicker.Date;
        _course.EndDate = EndDatePicker.Date;
        _course.Status = StatusPicker.SelectedItem?.ToString();

        _course.InstructorName = InstructorNameEntry.Text;
        _course.InstructorPhone = InstructorPhoneEntry.Text;
        _course.InstructorEmail = InstructorEmailEntry.Text;

        _course.TermId = _termId;

        //  SAVE
        if (_course.Id == 0)
            await _db.CreateCourse(_course);
        else
            await _db.UpdateCourse(_course);

        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_course == null) return;

        await _db.DeleteCourse(_course);
        await Shell.Current.GoToAsync("..");
    }
}