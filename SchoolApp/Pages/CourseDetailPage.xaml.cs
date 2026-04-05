namespace SchoolApp.Pages;

using SchoolApp.Models;



[QueryProperty(nameof(TermId), "termId")]
public partial class CourseDetailPage : ContentPage
{
    private LocalDBServices _db;
    private int _termId;
    private Course _course;

    public string TermId
    {
        set => _termId = int.Parse(value);
    }

    public CourseDetailPage()
    {
        InitializeComponent();
        _db = App.Database;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_course == null)
        {
            _course = new Course
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now,
                TermId = _termId
            };
        }

        NameEntry.Text = _course.Name;
        StartDatePicker.Date = _course.StartDate;
        EndDatePicker.Date = _course.EndDate;
        StatusPicker.SelectedItem = _course.Status;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Error", "Course name required", "OK");
            return;
        }

        _course.Name = NameEntry.Text;
        _course.StartDate = StartDatePicker.Date;
        _course.EndDate = EndDatePicker.Date;
        _course.Status = StatusPicker.SelectedItem?.ToString();
        _course.TermId = _termId;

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