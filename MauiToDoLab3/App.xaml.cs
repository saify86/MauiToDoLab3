namespace MauiToDoLab3
{
    // Указываем, что главной страницей будет AppShell
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
