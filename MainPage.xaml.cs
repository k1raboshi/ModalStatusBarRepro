namespace ModalStatusBarRepro;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnOpenModalClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(ModalPage));
	}
}
