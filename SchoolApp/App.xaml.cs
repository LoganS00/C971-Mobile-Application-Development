namespace SchoolApp;


public partial class App : Application
{
    public static LocalDBServices Database { get; private set; }
    public App()
    {
        
        InitializeComponent();

        Database = new LocalDBServices(); // ✅ ONLY ONE DB

        Task.Run(async () =>
        {
            await Database.SeedData();
        });

        MainPage = new AppShell(); 
    }
}
