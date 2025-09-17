namespace MAUI_Reproductions
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                HiddenButton.Text = $"Clicked {count} time";
            else
                HiddenButton.Text = $"Clicked {count} times";
            OverlayGrid.IsVisible = true;
            SemanticScreenReader.Announce(HiddenButton.Text);
        }

        private Random rnd = new Random();
        private void Button_Clicked(object sender, EventArgs e)
        {
            Color randomColor = Color.FromRgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            BaseGrid.BackgroundColor = randomColor;
            OverlayGrid.IsVisible = false;
        }
    }
}
