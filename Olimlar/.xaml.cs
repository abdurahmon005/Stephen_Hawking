public class TimelinePage : ContentPage
{
    public TimelinePage()
    {
        Title = "Hayot Xronologiyasi";
        BackgroundColor = Color.FromArgb("#F5F5F5");

        var scrollView = new ScrollView();
        var stackLayout = new VerticalStackLayout
        {
            Padding = new Thickness(20),
            Spacing = 15
        };
        var events = new[]
        {
                ("1942", "🎂 Oksford shahrida tug'ilgan", "#E3F2FD"),
                ("1959", "🎓 Oksford universitetiga kirdi", "#F3E5F5"),
                ("1963", "⚕️ ALS kasalligi tashxisi", "#FFE0B2"),
                ("1965", "💍 Jeyn Uayld bilan turmush qurdi", "#F8BBD0"),
                ("1974", "💫 Hawking nurlanishi kashfiyoti", "#C5E1A5"),
                ("1979", "👨‍🏫 Kembridj matematikasi professori", "#B2DFDB"),
                ("1988", "📖 \"Vaqtning qisqa tarixi\" nashr etildi", "#FFCCBC"),
                ("2007", "🚀 Fazoda og'irliksizlik tajribasi", "#D1C4E9"),
                ("2014", "🎬 \"Hamma narsa nazariyasi\" filmi", "#B2EBF2"),
                ("2018", "⭐ Kembridjda vafot etdi", "#CFD8DC")
            };

        foreach (var (year, desc, color) in events)
        {
            var eventFrame = new Frame
            {
                BackgroundColor = Color.FromArgb(color),
                CornerRadius = 15,
                Padding = new Thickness(20),
                HasShadow = true,
                Margin = new Thickness(0, 5)
            };

            var grid = new Grid
            {
                ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = 70 },
                        new ColumnDefinition { Width = GridLength.Star }
                    },
                RowSpacing = 5
            };

            var yearLabel = new Label
            {
                Text = year,
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1A237E"),
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(yearLabel, 0);
            grid.Add(yearLabel);

            var descLabel = new Label
            {
                Text = desc,
                FontSize = 16,
                TextColor = Color.FromArgb("#212121"),
                VerticalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.WordWrap
            };
            Grid.SetColumn(descLabel, 1);
            grid.Add(descLabel);

            eventFrame.Content = grid;
            stackLayout.Add(eventFrame);
        }

        scrollView.Content = stackLayout;
        Content = scrollView;
    }
}