using Microsoft.Maui.Controls;
using static Olimlar.TimeLine;

namespace Olimlar
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnTimelineClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TimelinePage());
        }

        
    }
}