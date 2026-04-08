using SchoolApp.Pages;

namespace SchoolApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("TermDetailPage", typeof(TermDetailPage));
        Routing.RegisterRoute("CourseDetailPage", typeof(CourseDetailPage));
        Routing.RegisterRoute("AssessmentPage", typeof(AssessmentPage));
    }
}


