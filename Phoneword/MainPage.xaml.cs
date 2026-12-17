namespace Phoneword;

public partial class MainPage : ContentPage
{
    private string? translatedNumber;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnTranslate(object? sender, EventArgs e)
    {
        translatedNumber = PhonewordTranslator.ToNumber(PhoneNumberText.Text);
        CallButton.IsEnabled = !string.IsNullOrEmpty(translatedNumber);
        CallButton.Text = CallButton.IsEnabled ? $"Call {translatedNumber}" : "Call";
    }

    private async void OnCall(object? sender, EventArgs e)
    {
        string? number = translatedNumber;
        if (string.IsNullOrWhiteSpace(number))
            return;

        await DisplayAlertAsync("Dial a Number", $"Would you like to call {number}?", "Yes", "No");
    }
}
