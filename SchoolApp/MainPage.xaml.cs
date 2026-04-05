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
        _db = new LocalDBServices();
        TermsList.ItemsSource = Terms;

        LoadAndSeed();
    }

    private async void Seed()
    {
        await _db.SeedData();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTerms();
    }

    private async Task LoadTerms()
    {
        Terms.Clear();
        var terms = await _db.GetTerms(); // we'll fix this next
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
        { "Term", selectedTerm }
    });

        TermsList.SelectedItem = null;
    }

    private async void OnAddTermClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TermDetailPage");
    }

    private async void LoadAndSeed()
    {
        await _db.SeedData();   // adds test terms
        await LoadTerms();      // loads into UI
    }
}