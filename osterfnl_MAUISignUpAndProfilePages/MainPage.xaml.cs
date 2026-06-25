using System.Text.RegularExpressions;

namespace osterfnl_MAUISignUpAndProfilePages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        ErrorLbl.IsVisible = false;
        ErrorLbl.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
            string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
        {
            ShowError("All fields are required.");
            return;
        }

        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(EmailEntry.Text.Trim(), emailPattern))
        {
            ShowError("Please enter a valid email address.");
            return;
        }

        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            ShowError("Passwords do not match.");
            return;
        }

        string username = Uri.EscapeDataString(UsernameEntry.Text.Trim());
        string email = Uri.EscapeDataString(EmailEntry.Text.Trim());

        await Shell.Current.GoToAsync($"ProfilePage?Username={username}&Email={email}");
    }

    private void ShowError(string message)
    {
        ErrorLbl.Text = message;
        ErrorLbl.IsVisible = true;
    }
}
