namespace SchoolApp.Pages;

[QueryProperty(nameof(Term), "Term")]
public partial class TermDetailPage : ContentPage
{
    private LocalDBServices _db;

    private Term? term;
    public Term Term
    {
        get => term;
        set
        {
            term = value;
            BindingContext = term;
        }
    }

    public TermDetailPage()
    {

        
        _db = new LocalDBServices();

        if (Term == null)
        {
            Term = new Term
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now
            };
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        await _db.SaveTerm(Term);
        await Shell.Current.GoToAsync("..");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await _db.DeleteTerm(Term);
        await Shell.Current.GoToAsync("..");
    }
}