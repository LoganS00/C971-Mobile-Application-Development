using SchoolApp.Models;
using SchoolApp.Pages;
using System.Collections.ObjectModel;


namespace SchoolApp;

public partial class MainPage : ContentPage
{
    private LocalDBServices _db;
    public ObservableCollection<Term> Terms { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();
        
        TermsList.ItemsSource = Terms;

        _db = App.Database;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTerms();
    }

    private async Task LoadTerms()
    {
        var terms = await _db.GetTerms();

        Terms.Clear();

        foreach (var term in terms)
        {
            var courses = await _db.GetCoursesByTerm(term.Id);

            foreach (var course in courses)
            {
                var assessments = await _db.GetAssessmentsByCourse(course.Id);
                course.Assessments = assessments;
            }

            
            term.Courses = new ObservableCollection<Course>(courses);

            Terms.Add(term);
        }
    }
    
    private async void OnTermSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedTerm = e.CurrentSelection.FirstOrDefault() as Term;

        if (selectedTerm == null)
            return;

        await Shell.Current.GoToAsync("TermDetailPage", true, new Dictionary<string, object>
    {
        { "Term", selectedTerm } });

        TermsList.SelectedItem = null;
    }

    private async void OnAddTermClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TermDetailPage");
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as ImageButton;
        var selectedTerm = button?.CommandParameter as Term;

        if (selectedTerm == null)
            return;

        await Shell.Current.GoToAsync($"TermDetailPage?termId={selectedTerm.Id}");
    }

    private async void OnEditTermClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var term = button?.BindingContext as Term;

        if (term == null)
            return;

        await Shell.Current.GoToAsync($"TermDetailPage?termId={term.Id}");
    }
}