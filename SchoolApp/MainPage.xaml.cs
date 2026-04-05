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
        Terms.Clear();
        var terms = await _db.GetTerms(); 
        foreach (var term in terms)
        {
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
        var term = button?.CommandParameter as Term;

        if (term == null)
        {
            await DisplayAlert("Error", "Term not found", "OK");
            return;
        }

        await Shell.Current.GoToAsync($"TermDetailPage?termId={term.Id}");
    }
}