namespace G7app
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set the AppShell as the main page container
            LoginPage = new AppShell();
        }

        public AppShell LoginPage { get; }
    }
}
