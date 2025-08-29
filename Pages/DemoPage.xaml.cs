using Lamp.Services;

namespace Lamp.Pages;

public partial class DemoPage : ContentPage
{
    public DemoPage()
    {
        InitializeComponent();
        //memberTxt.Text = AppPreferences.MemberTarget + "";
        //deviceTxt.Text = AppPreferences.DeviceTarget + "";
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            //AppPreferences.MemberTarget = Convert.ToInt32((string)memberTxt.Text);
            //AppPreferences.DeviceTarget = Convert.ToInt32((string)deviceTxt.Text);
        }
        catch (Exception err)
        {
            DisplayAlert("Alert", $"Error:{err}", "Close");
        }

    }
}