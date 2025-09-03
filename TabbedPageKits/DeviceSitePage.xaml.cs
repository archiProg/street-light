using Lamp.Models;
using Lamp.Pages;
using Lamp.Popups;
using Lamp.Services;
using Mopups.Services;
using Newtonsoft.Json;
using RestSharp;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Lamp.TabbedPageKits;




public partial class DeviceSitePage : ContentPage
{
    /*public DeviceSitePage()
	{
		InitializeComponent();
        // /api/get-devicelist/
    }*/

    private ObservableCollection<DeviceNode> _DeviceNodes = new ObservableCollection<DeviceNode>();
    private ObservableCollection<DeviceNode> _items = new ObservableCollection<DeviceNode>();
    private ObservableCollection<DeviceNode> SelectDevices = new ObservableCollection<DeviceNode>();

    private bool _isLoading = false;
    private int _page = 1;
    private const int PageSize = 50;

    int totalDevices = 0;
    int totalSelects = 0;
    private bool _isUpdatingSelectAll = false;

    Site CurrentSite = null;
    public DeviceSitePage(Site _site)
    {
        InitializeComponent();
        // /api/get-devicelist/
        Title = _site.site_name;
        CurrentSite = _site;
        //Get All Devices
        //GetAllDevice();
        Items.ItemsSource = _items;

        // Load devices
        _ = InitLoad();
 
    }

    private async Task InitLoad()
    {
        await GetAllDevice();   // populate _DeviceNodes from API
        await LoadMoreItems();  // load first page
    }


    private async void OnLoadMoreItems(object sender, EventArgs e)
    {
        await LoadMoreItems();
    }

    private async Task LoadMoreItems()
    {
        if (_isLoading) return;
        if (_items.Count >= _DeviceNodes.Count) return;

        _isLoading = true;
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var moreItems = await FetchItems(_page++);


        foreach (var item in moreItems)
        {
            if (item.type != "gateway")
            {
                item.PropertyChanged += Device_PropertyChanged;
                totalDevices++;
            }
            _items.Add(item);
        }

        TotalDevices.Text = $"({totalDevices.ToString()})";
        TotalSelects.Text = $"(Up to {totalSelects} Items)";

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;
        _isLoading = false;

        if (_page == 2 && _items.Count > 0)
        {
            Items.ScrollTo(0, position: ScrollToPosition.Start, animate: false);
        }
    }



    private Task<List<DeviceNode>> FetchItems(int page)
    {
        int start = (page - 1) * PageSize;
        int end = Math.Min(start + PageSize, _DeviceNodes.Count);

        var list = _DeviceNodes.Skip(start).Take(end - start).ToList();
        return Task.FromResult(list);
    }

    private void OnSelectAllCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (_isUpdatingSelectAll) return; // ignore programmatic changes

        bool isChecked = e.Value;


        foreach (var device in _items)
        {
            if (device.type != "gateway")
            {
                device.IsSelected = isChecked;
            }
        }

         totalSelects = isChecked
            ? totalDevices
            : 0;

        if (!isChecked) {

            ControlMenu.IsVisible = false;

        }
        else{
            ControlMenu.IsVisible = true;
        }

            TotalSelects.Text = $"(Up to {totalSelects} Items)";
    }


    private void OnClearlChecked(object sender, EventArgs e)
    {
        SelectAllCheckBox.IsChecked = false;
         foreach (var device in _items)
        {
            if (device.type != "gateway")
            {
                device.IsSelected = false;

            }
        }
        TotalSelects.Text = $"(Up to {totalSelects} Items)";
        ControlMenu.IsVisible = false;
    }

    private void Device_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(DeviceNode.IsSelected)) return;

        var device = sender as DeviceNode;

         if (device == null)
            return;

         if (device.IsSelected )
        {
            totalSelects++;
            ControlMenu.IsVisible = true;
            if (SelectAllCheckBox.IsChecked == false && totalSelects==totalDevices) {
                SelectAllCheckBox.IsChecked = true;
            }
            SelectDevices.Add(device);
            if (SelectDevices.Count >= 1) {
                var _device = SelectDevices[0];
                // Find the "dimmer" control
                var dimmerControl = _device.controls?.FirstOrDefault(c => c.label == "dimmer");

                if (dimmerControl != null)
                {
                    mySlider.Value = dimmerControl.last_value;
                    lbSlider.Text = $"{dimmerControl.last_value}%";
                }
             }
        }
        else if (!device.IsSelected )
        {
            totalSelects--;
            if (SelectAllCheckBox.IsChecked == true)
            {
                _isUpdatingSelectAll = true;  
                SelectAllCheckBox.IsChecked = false;
                _isUpdatingSelectAll = false;
            }
            if ( totalSelects == 0)
            {
                ControlMenu.IsVisible = false;
            }
            SelectDevices.Remove(device);
        }
        TotalSelects.Text = $"(Up to {totalSelects} Items)";
        LbDevicelist.Text = SelectDevices.Count>1? $"Control ({SelectDevices.Count} Lamps)" : $"Control ({SelectDevices.Count} Lamp)";
    }


    async Task GetAllDevice()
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
                    _DeviceNodes.Add(dev);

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

    private async void OnManageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ManageDevicePage(CurrentSite, SelectDevices));
    }
}