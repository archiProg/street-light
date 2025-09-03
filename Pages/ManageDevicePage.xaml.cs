using Lamp.Models;
using System.Collections.ObjectModel;

namespace Lamp.Pages;

public partial class ManageDevicePage : ContentPage
{
    private ObservableCollection<DeviceNode> _selectDevices;
    Site CurrentSite = null;

    public ManageDevicePage(Site _site, ObservableCollection<DeviceNode> selectDevices)
	{
		InitializeComponent();
        Title = _site.site_name;
        CurrentSite = _site;
        _selectDevices = selectDevices;
        BindingContext = this;
    }
    public ObservableCollection<DeviceNode> SelectDevices => _selectDevices;

}