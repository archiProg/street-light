using System.Threading.Tasks;
using Lamp.Models;
using Lamp.Popups;
using Lamp.Services;
using Mopups.Services;
using Newtonsoft.Json;
using Command = Lamp.Services.Command;

namespace Lamp.Pages;

public partial class MainPage : ContentView
{
    IoTClient client;
    int viewMode = 0; // 0=List, 1=Grid
    int status = 0;
    int brightness = 0;
    public MainPage()
    {
        InitializeComponent();
        client = new IoTClient();

        client.OnConnected += Client_OnConnected;
        client.OnDisconnected += Client_OnDisconnected;
        client.OnLoggedin += Client_OnLoggedin;
        client.OnRecieved += Client_OnRecieved;
        client.OnRecievedCommand += Client_OnRecievedCommand;
        client.Connect();
    }

    private void Client_OnLoggedin(object? sender, IoTLoginPayload e)
    {

        Console.WriteLine($"IoT.Client.Loggedin : {e.Name}");
        membernameLbl.Text = e.Name;
        deviceLayout.IsEnabled = true;
        client.FriendRequest();
    }

    private void Client_OnRecievedCommand(object? sender, IoTPayload e)
    {
        //Console.WriteLine($"IoT.Client.RecievedCommand : {e.cmd} - {e.param}");
        var param = JsonConvert.SerializeObject(e.param);
        if (e.cmd == (int)Command.DeviceControl)
        {
            //DeviceControl
            var json = JsonConvert.DeserializeObject<IoTDeviceControlPayload>(param);
            if (json != null)
            {
                Console.WriteLine($"IoT.Client.DeviceControl : {json.Member} - {json.Device} - {json.Ctrl} - {json.V}");
            }
        }
        else if (e.cmd == (int)Command.DeviceUpdateValue)
        {
            //DeviceUpdateValue
            var json = JsonConvert.DeserializeObject<IoTDeviceUpdateValuePayload>(param);
            if (json != null)
            {
                /*Console.WriteLine($"IoT.Client.DeviceUpdateValue : {json.Member} - {json.Device} - {json.Ctrl} - {json.V}");
                if (json.Member == AppPreferences.MemberTarget && json.Device == AppPreferences.DeviceTarget)
                {
                    if (json.Ctrl == 0)
                    {
                        //Online
                    }
                    else if (json.Ctrl == 1)
                    {
                        //Brightness
                        brightness = (int)json.V;
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            targetLight.Brightness = (int)json.V;
                        });
                        
                    }
                    else if (json.Ctrl == 2)
                    {
                        //Status
                        status = (int)json.V;
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            targetLight.Status = json.V == 0 ? false : true;
                        });
                        
                    }

                }*/
            }
        }
        else if (e.cmd == (int)Command.Ping)
        {
            //Ping
            Console.WriteLine($"IoT.Client.Ping");

        }
        else if (e.cmd == (int)Command.Pong)
        {
            //Pong  
            Console.WriteLine($"IoT.Client.Pong");
        }
        else if (e.cmd == (int)Command.CommandReject)
        {
            //CommandReject  
            Console.WriteLine($"IoT.Client.CommandReject");
        }
        else if (e.cmd == (int)Command.FriendInformation)
        {
            //CommandReject  
            /*Console.WriteLine($"IoT.Client.FriendInformation:");
            //string json = JsonConvert.SerializeObject(param);
            var rooms = JsonConvert.DeserializeObject<Gateway>(param);
            
            Console.WriteLine($"IoT.Client.Room: {rooms.Member.Count}");
            int _brightness = (int)rooms?.Member[$"{AppPreferences.MemberTarget}"]?.Device[$"{AppPreferences.DeviceTarget}"]?.Control["1"]?.Value;
            int _status = (int)rooms?.Member[$"{AppPreferences.MemberTarget}"]?.Device[$"{AppPreferences.DeviceTarget}"]?.Control["2"]?.Value;

            status = _status;
            brightness = _brightness;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                targetLight.Brightness = brightness;
                targetLight.Status = status == 0 ? false : true;
            });*/
        }
    }

    private void Client_OnRecieved(object? sender, string e)
    {
        Console.WriteLine($"IoT.Client.Recieved: {e}");
    }

    private void Client_OnDisconnected(object? sender, EventArgs e)
    {
        Console.WriteLine($"IoT.Client.Disconnect");
        deviceLayout.IsEnabled = false;
    }

    private void Client_OnConnected(object? sender, EventArgs e)
    {
        Console.WriteLine($"IoT.Client.Connect");
       // client.Login(AppPreferences.Username, AppPreferences.Password);
    }

    private void viewbtn_Clicked(object sender, EventArgs e)
    {
        viewMode ^= 1;
        if (viewMode == 0)
        {
            viewbtn.Source = "listview_64";
        }
        else
        {
            viewbtn.Source = "gridview_64";
        }
    }

    private async void targetLight_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DimmerPage(client, status, brightness));
    }

}