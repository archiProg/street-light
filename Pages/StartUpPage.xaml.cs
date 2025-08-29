using Lamp.Models;
using Lamp.Services;
using Lamp.TabbedPageKits;
using Newtonsoft.Json;
using RestSharp;

namespace Lamp.Pages;

public partial class StartUpPage : ContentPage
{
    public StartUpPage()
    {
        InitializeComponent();

        Dispatcher.Dispatch(async () =>
        {
            var user = AppPreferences.Email;
            var pass = AppPreferences.Password;
            if (string.IsNullOrEmpty(user) || user == "null" || string.IsNullOrEmpty(pass) || pass == "null")
            {
                //App.Current.MainPage = new NavigationPage(new LoginPage());
                Application.Current.MainPage = new NavigationPage(new LoginPage())
                {
                    //BarBackgroundColor = Colors.Blue,  // Set background color
                    BarTextColor = Color.FromArgb("#182032")       // Set title and back button color
                };

            }
            else
            {
                //var loginResult = true;
                //var loginResult = Login(user, pass);
                var res = await Login(AppPreferences.Email, AppPreferences.Password);
                if (res.HttpStatusCode == System.Net.HttpStatusCode.OK && res.Success)
                {
                    Provider.Initialize();
                    var page = new NavigationPage(new BaseTabbedPage())
                    {
                        BarTextColor = Colors.Black,
                        //BarBackgroundColor = Color.FromHex("FFFFFF"),

                    };
                    Application.Current.MainPage = new NavigationPage(page);
                }
                else if (res.Reason == LoginResultReason.CannotConnectToServer)
                {
                    Application.Current.MainPage = new NavigationPage(new MaintenancePage())
                    {
                        //BarBackgroundColor = Colors.Blue,  // Set background color
                        BarTextColor = Color.FromArgb("#182032")       // Set title and back button color
                    };
                }
                else if (res.Reason == LoginResultReason.UsernameOrPasswordWrong)
                {
                    Application.Current.MainPage = new NavigationPage(new LoginPage())
                    {
                        //BarBackgroundColor = Colors.Blue,  // Set background color
                        BarTextColor = Color.FromArgb("#182032")       // Set title and back button color
                    };
                }
                else
                {
                    Application.Current.MainPage = new NavigationPage(new LoginPage())
                    {
                        //BarBackgroundColor = Colors.Blue,  // Set background color
                        BarTextColor = Color.FromArgb("#182032")       // Set title and back button color
                    };
                }

            }
        });
    }
    async Task<LoginResult> Login(string _username, string _password)
    {
        //await DisplayAlert("Login", $"User:{_username}\nPass:{_password}", "Close");
        var body = new
        {
            email = AppPreferences.Email,
            password = AppPreferences.Password,
        };
        var loginReq = await HTTPAgent.Post($"{Provider.APIHost}/api/loginv2", JsonConvert.SerializeObject(body));
        Console.WriteLine($"StartUp.Login:::{loginReq.HttpStatusCode}|{loginReq.Message}");
        if (loginReq.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            //200
            var loginres = JsonConvert.DeserializeObject<loginv2>(loginReq.Message);
            if (loginres != null)
            {
                //Grab the data
                Provider.ProfileName = loginres.user.member_name;
                Provider.Username = loginres.user.username;
                Provider.UserEmail = loginres.user.email;
                Provider.UserToken = loginres.token;
                Provider.UserImage = loginres.user?.img?.ToString();
                Provider.SiteList = loginres.user?.sites;
                if (Enum.TryParse(loginres.user?.role, out UserRole role))
                {
                    Provider.UserRole = role;
                }
                else
                {
                    Provider.UserRole = UserRole.None; // or handle error
                }

                return new LoginResult
                {
                    Success = true,
                    Reason = LoginResultReason.Success,
                    HttpStatusCode = loginReq.HttpStatusCode,
                };
            }
            else
            {
                return new LoginResult
                {
                    Success = false,
                    Reason = LoginResultReason.Other,
                    HttpStatusCode = loginReq.HttpStatusCode,
                };
            }                
        }
        else if (loginReq.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
        {//401
            Console.WriteLine($"Unauthorized::: {loginReq.HttpStatusCode}");
            return new LoginResult
            {
                Success = false,
                Reason = LoginResultReason.UsernameOrPasswordWrong,
                Message = loginReq.Message,
                HttpStatusCode = loginReq.HttpStatusCode,
            };
        }
        else
        {
            Console.WriteLine($"Error::: {loginReq.HttpStatusCode}");
            return new LoginResult
            {
                Success = false,
                Reason = LoginResultReason.Other,
                Message = loginReq.Message,
                HttpStatusCode = loginReq.HttpStatusCode,
            };
        }
    }
}