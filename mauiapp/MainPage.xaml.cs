namespace mauiapp;

public partial class MainPage : ContentPage
{
    private readonly IDemoClient demoClient;
    int count = 0;

	public MainPage(IDemoClient demoClient)
	{
		InitializeComponent();
        this.demoClient = demoClient;
    }

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);

		var result = demoClient.GetDemoData();

		Response.Text = result;

    }
}
