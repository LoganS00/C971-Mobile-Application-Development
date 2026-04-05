namespace SchoolApp.Pages;

[QueryProperty(nameof(TermId), "termId")]
public partial class TermDetailPage : ContentPage
{
    
    private LocalDBServices _db;
    private int _termId;
    private Term _term;

    
    public string TermId
    {
        set
        {
            _termId = int.Parse(value);
        }
    }

    public TermDetailPage()
    {
        InitializeComponent();

        _db = App.Database;

        
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        //  Validation: Title required
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Term title is required.", "OK");
            return;
        }

        //  Validation: Date logic
        if (EndDatePicker.Date < StartDatePicker.Date)
        {
            await DisplayAlert("Error", "End date must be after start date.", "OK");
            return;
        }

        //  Ensure object exists
        if (_term == null)
        {
            _term = new Term();
        }

        //  Assign values from UI
        _term.Title = TitleEntry.Text;
        _term.StartDate = StartDatePicker.Date;
        _term.EndDate = EndDatePicker.Date;

        //  Save (insert OR update)
        if (_term.Id == 0)
        {
            await _db.CreateTerm(_term);   // new term
        }
        else
        {
            await _db.UpdateTerm(_term);   // existing term
        }

        //  Go back to main page
        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_term == null)
        {
            await DisplayAlert("Error", "Nothing to delete", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Delete",
            "Are you sure you want to delete this term?",
            "Yes", "No");

        if (!confirm)
            return;

        await _db.DeleteTerm(_term);
        await Shell.Current.GoToAsync("..");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _db = App.Database;

        //  ALWAYS initialize first
        _term = new Term
        {
            StartDate = DateTime.Now,
            EndDate = DateTime.Now
        };

        //  THEN try to load existing
        if (_termId != 0)
        {
            var existing = await _db.GetTermById(_termId);

            if (existing != null)
            {
                _term = existing;
            }
        }

        //  ALWAYS update UI from _term
        TitleEntry.Text = _term.Title;
        StartDatePicker.Date = _term.StartDate;
        EndDatePicker.Date = _term.EndDate;
    }
}