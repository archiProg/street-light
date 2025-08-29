using Lamp.Services;
using Newtonsoft.Json;

namespace Lamp.Pages;

public partial class DimmerPage : ContentPage
{
    IoTClient client;
    bool currentStatus = false;
    int currentBrightness = 100;
    public DimmerPage(IoTClient _client, int _status, int _brightness)
    {
        InitializeComponent();

        client = _client;
        _client.OnRecievedCommand += _client_OnRecievedCommand;
        currentStatus = _status == 0 ? false : true;
        currentBrightness = _brightness;
        slider.Value = currentBrightness;
        powerbtn.Text = (currentStatus ? "Power on" : "Power off");
        powerbtn.BackgroundColor = (currentStatus ? Colors.Green : Colors.Red);
    }

    private void _client_OnRecievedCommand(object? sender, IoTPayload e)
    {
        var param = JsonConvert.SerializeObject(e.param);
        if (e.cmd == (int)Services.Command.DeviceUpdateValue)
        {
            //DeviceUpdateValue
            var json = JsonConvert.DeserializeObject<IoTDeviceUpdateValuePayload>(param);
            if (json != null)
            {
                Console.WriteLine($"IoT.Client.DeviceUpdateValue : {json.Member} - {json.Device} - {json.Ctrl} - {json.V}");
                /*if (json.Member == AppPreferences.MemberTarget && json.Device == AppPreferences.DeviceTarget)
                {
                    if (json.Ctrl == 0)
                    {
                        //Online
                    }
                    else if (json.Ctrl == 1)
                    {
                        //Brightness
                        currentBrightness = (int)json.V;
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            brightLbl.Text = (int)json.V + "";
                            slider.Value = (int)json.V;
                        });

                    }
                    else if (json.Ctrl == 2)
                    {
                        currentStatus = (json.V == 0 ? false : true);
                        //Status
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            powerbtn.Text = (currentStatus ? "Power on" : "Power off");
                            powerbtn.BackgroundColor = (currentStatus ? Colors.Green : Colors.Red);
                        });

                    }

                }*/
            }
        }
    }

    private void powerbtn_Clicked(object sender, EventArgs e)
    {
        /*currentStatus ^= true;
        client.SendControl(AppPreferences.MemberTarget, AppPreferences.DeviceTarget, 2, (currentStatus ? 1 : 0));
        powerbtn.Text = (currentStatus ? "Power on" : "Power off");
        powerbtn.BackgroundColor = (currentStatus ? Colors.Green : Colors.Red);*/
    }

    private void slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        currentBrightness = (int)e.NewValue;
        brightLbl.Text = currentBrightness + "";
    }

    private void slider_DragCompleted(object sender, EventArgs e)
    {

        //client.SendControl(AppPreferences.MemberTarget, AppPreferences.DeviceTarget, 1, currentBrightness);
    }
}