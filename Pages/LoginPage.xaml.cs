using Lamp.Models;
using Lamp.Services;
using Lamp.TabbedPageKits;
using Newtonsoft.Json;
using RestSharp;
using System.Timers;

namespace Lamp.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }
    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {

    }

    private async void googleAccountBtn_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Google", "Try to login with google account.", "Close");
    }

    async Task<LoginResult> Login(string _username, string _password)
    {        
        //await DisplayAlert("Login", $"User:{_username}\nPass:{_password}", "Close");
        var response = await HTTPAgent.Post($"{Provider.APIHost}/api/loginv2", JsonConvert.SerializeObject(new
        {
            email = _username,
            password = _password,
        }));
        Console.WriteLine($"Login Response:::{response.HttpStatusCode}|{response.Message}");
        var res = JsonConvert.DeserializeObject<loginv2>(response.Message);
        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {//200
            Console.WriteLine($"Success::: {response.HttpStatusCode}");
            AppPreferences.Email = _username;
            AppPreferences.Password = _password;
            return new LoginResult
            {
                Success = true,
                Reason = LoginResultReason.Success,

            };
        }
        else if (response.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
        {//401
            Console.WriteLine($"Unauthorized::: {response.HttpStatusCode}");
            return new LoginResult
            {
                Success = false,
                Reason = LoginResultReason.UsernameOrPasswordWrong,
                Message = res.message
            };
        }
        else {
            Console.WriteLine($"Error::: {response.HttpStatusCode}");
            return new LoginResult
            {
                Success = false,
                Reason = LoginResultReason.Other,
                Message = res.message
            };
        }
        /*if (true)
        {
            return true;
        }
        else
        {
            return false;
        }*/
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        var user = usernameTxt.Text;
        var pass = passTxt.Text;
        if (string.IsNullOrEmpty(user))
        {
            await DisplayAlert("Infomation", "Username must be empty.", "Close");
            usernameTxt.Focus();
        }
        else if (string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Infomation", "Password must be empty.", "Close");
            passTxt.Focus();
        }
        else
        {
            var res = await Login(user, pass);
            if (res.Success == true)
            {
                Application.Current.MainPage = new NavigationPage(new BaseTabbedPage());
            }
            else
            {
                await DisplayAlert("Login",$"{res.Message}","Close");
            }
            //Application.Current.MainPage = new NavigationPage(new BaseTabbedPage());
            //await Navigation.PushAsync(new MainPage());
        }
    }
}