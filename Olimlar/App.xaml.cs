namespace Olimlar
{
        public partial class App : Application
        {
            public App()
            {
                InitializeComponent();
                MainPage = new NavigationPage(new MainPage())
                {
                    BarBackgroundColor = Color.FromArgb("#1A237E"),
                    BarTextColor = Colors.White
                };
            }
        }
    }
