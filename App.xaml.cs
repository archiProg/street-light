using Lamp.Models;
using Lamp.Pages;
using Lamp.Services;
using Lamp.TabbedPageKits;
using Newtonsoft.Json;
using RestSharp;

namespace Lamp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            DeviceDisplay.KeepScreenOn = true;
            return new Window(new NavigationPage(new StartUpPage())
            {
                //BarBackgroundColor = Colors.Blue,  // Set background color
                BarTextColor = Color.FromArgb("#182032")       // Set title and back button color
            });
            //GetHTTP();

            /*return new Window(new NavigationPage(new MainPage())
            {
                //BarBackgroundColor = Colors.Blue,  // Set background color
                BarTextColor = Colors.DodgerBlue       // Set title and back button color
            });*/
            //return new Window(new AppShell());
            //AppPreferences.Username = "";
            //AppPreferences.Password = "";
            var user = AppPreferences.Email;
            var pass = AppPreferences.Password;
            if (string.IsNullOrEmpty(user) || user == "null" || string.IsNullOrEmpty(pass) || pass == "null")
            {
                return new Window(new NavigationPage(new LoginPage()));
            }
            else
            {
                //var loginResult = true;
                var loginResult = Login(user, pass);

                var res = JsonConvert.SerializeObject(loginResult);
                Console.WriteLine($"Login Response2 : {res}");

                if (loginResult.Success == true)
                {
                    Provider.Initialize();
                    var page = new NavigationPage(new BaseTabbedPage())
                    {
                        BarTextColor = Colors.Black,
                        //BarBackgroundColor = Color.FromHex("FFFFFF"),

                    };
                    //Force Hidden NavigationBar
                    //NavigationPage.SetHasNavigationBar(page, false);
                    return new Window(page);
                    /*return new Window(new NavigationPage(new MainTabbedPage())
                    {
                        BarTextColor = Colors.Black,
                        //BarBackgroundColor = Color.FromHex("FFFFFF"),
                    });*/
                }
                else if (loginResult.Reason == LoginResultReason.CannotConnectToServer)
                {
                    return new Window(new NavigationPage(new MaintenancePage()));
                }
                else if (loginResult.Reason == LoginResultReason.UsernameOrPasswordWrong)
                {
                    return new Window(new NavigationPage(new LoginPage()));
                }
                else
                {
                    return new Window(new NavigationPage(new LoginPage()));
                }
            }
        }

        async void GetHTTP()
        {
            var options = new RestClientOptions("https://api.archismarthome.com")
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/app/auth/login", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            var body = @"{
                " + "\n" +
                            @"    ""Username"":""ham"",
                " + "\n" +
                            @"    ""Password"":""123456""
                " + "\n" +
                            @"}";
            request.AddStringBody(body, DataFormat.Json);
            RestResponse response = await client.ExecuteAsync(request);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine(response.Content);
            Console.WriteLine("");
            Console.WriteLine("");
        }
        LoginResult Login(string _username, string _password)
        {
            var res = new LoginResult
            {
                Success = true,
                Reason = LoginResultReason.Success
            };
            return res;
        }
    }
}