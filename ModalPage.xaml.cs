namespace ModalStatusBarRepro;

public partial class ModalPage : ContentPage
{
	public ModalPage()
	{
		InitializeComponent();
	}

	private async void OnCloseClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}
