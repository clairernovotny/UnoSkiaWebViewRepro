namespace UnoSkiaWebViewRepro;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }
    private void ToggleVisibility_Click(object sender, RoutedEventArgs e)
    {
        // Issue 1: Each toggle produces a white flash
        MyWebView.Visibility = MyWebView.Visibility == Visibility.Visible
            ? Visibility.Collapsed
            : Visibility.Visible;
        StatusText.Text = $"Visibility: {MyWebView.Visibility}";
    }

    private void Recreate_Click(object sender, RoutedEventArgs e)
    {
        // Issue 1 + 2: Recreating produces white flash AND position flash at screen origin
        var parent = (Grid)MyWebView.Parent;
        var source = MyWebView.Source;
        parent.Children.Remove(MyWebView);

        var newWebView = new WebView2
        {
            Source = source,
            DefaultBackgroundColor = Windows.UI.Color.FromArgb(255, 30, 30, 30)
        };
        Grid.SetRow(newWebView, 0);
        parent.Children.Insert(0, newWebView);
        MyWebView = newWebView;

        StatusText.Text = "Recreated";
    }
}
