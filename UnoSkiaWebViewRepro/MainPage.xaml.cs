namespace UnoSkiaWebViewRepro;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }
    private async void ToggleVisibility_Click(object sender, RoutedEventArgs e)
    {
        await MyWebView.EnsureCoreWebView2Async();

        // Issue 1: Each toggle produces a white flash
        MyWebView.Visibility = MyWebView.Visibility == Visibility.Visible
            ? Visibility.Collapsed
            : Visibility.Visible;
        StatusText.Text = $"Visibility: {MyWebView.Visibility}";
    }

    private async void Recreate_Click(object sender, RoutedEventArgs e)
    {
        await MyWebView.EnsureCoreWebView2Async();

        // Issue 1 + 2: Recreating produces white flash AND position flash at screen origin      
        var source = MyWebView.Source;        

        WebViewContainer.Children.Remove(MyWebView);

        var newWebView = new WebView2
        {
            Source = source
        };

        Grid.SetRow(newWebView, 0);
        WebViewContainer.Children.Insert(0, newWebView);
        MyWebView = newWebView;

        StatusText.Text = "Recreated";
    }
}
