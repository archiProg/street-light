using Lamp.Models;
using Lamp.Services;
using Newtonsoft.Json;
using RestSharp;

namespace Lamp.TabbedPageKits;

public partial class DeviceSitePage : ContentPage
{
    /*public DeviceSitePage()
	{
		InitializeComponent();
        // /api/get-devicelist/
    }*/
    Site CurrentSite = null;
    public DeviceSitePage(Site _site)
    {
        InitializeComponent();
        // /api/get-devicelist/
        Title = _site.site_name;
        CurrentSite = _site;
        //Get All Devices
        GetAllDevice();
    }

    async void GetAllDevice()
    {
        Console.WriteLine($"{Provider.APIHost}/api/get-devicelist/{CurrentSite.site_id}");
        var response = await HTTPAgent.GetJWT($"{Provider.APIHost}/api/get-devicelist/{CurrentSite.site_id}");
        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            Console.WriteLine($"GetAllDevice:::{response.Message}");
            List<DeviceNode> deviceList = JsonConvert.DeserializeObject<List<DeviceNode>>(response?.Message?.ToString());
            if (deviceList != null)
            {
                foreach (var dev in deviceList)
                {
                    var lbl = new Label
                    {
                        Text = (dev.type == "gateway" ? dev.gateway_name : dev.device_name) + $"|type:{dev.type}|gw:{dev.gateway_id}|dv:{dev.device_id}",
                    };
                    devicePanel.Children.Add(lbl);
                }
            }
            else
            {
                Console.WriteLine("Device list is null or empty.");
            }
        }
        else
        {
            await DisplayAlert("Error", $"Failed to get device list: {response.Message}", "OK");
        }
    }
}