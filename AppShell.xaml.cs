namespace G7app
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for pages that will be navigated to directly (e.g., from a button click)
            // We register the ReportIncidentPage here as it can be accessed directly from the Dashboard
            Routing.RegisterRoute(nameof(ReportIncidentPage), typeof(ReportIncidentPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));

            // Register placeholder pages for the other main tabs
            Routing.RegisterRoute(nameof(PlaceholderPage), typeof(PlaceholderPage));
        }
    }
}
