using Lamp.Popups;
using Lamp.Services;
using Mopups.Services;

namespace Lamp.Pages;

public partial class ProfilePage : ContentView
{
    public ProfilePage()
    {
        InitializeComponent();
        //mainContainer.Children.Add(new Label { FontSize = 24, Text = "Username : " + AppPreferences.Username });
        //mainContainer.Children.Add(new Label { FontSize = 24, Text = "Password : " + AppPreferences.Password });
    }
    private void Button_Clicked(object sender, EventArgs e)
    {
        AppPreferences.Email = "";
        AppPreferences.Password = "";

        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

    private async void settingPageBtn_Clicked(object sender, EventArgs e)
    {
        //await Navigation.PushAsync(new SettingPage());
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        //await Navigation.PushAsync(new UITestPage());
        //await MopupService.Instance.PushAsync(new DimmerPopup());

        var popup = new DimmerPopup();
        await MopupService.Instance.PushAsync(popup);
        var res = await popup.PopupDismissedTask;
        Console.WriteLine($"Popup:::Res:::{res}");

    }

    private async void Button_Clicked_2(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DemoPage());
    }
}