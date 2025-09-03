using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lamp.Models
{
    public class LoginResult
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; }
        public LoginResultReason Reason { get; set; }
        public System.Net.HttpStatusCode HttpStatusCode { get; set; }
    }
    public class APIResult
    {
        //public bool Success { get; set; } = false;
        public string Message { get; set; }
        public System.Net.HttpStatusCode HttpStatusCode { get; set; }
    }

    public enum LoginResultReason
    {
        Success = 1,
        UsernameOrPasswordWrong = 2,
        CannotConnectToServer = 3,
        Other = 99
    }

    public class loginv2
    {
        public string message { get; set; }
        public string token { get; set; }
        public User user { get; set; }
    }
    public class User
    {
        public int id { get; set; }
        public string username { get; set; }
        public string member_name { get; set; }
        public string email { get; set; }
        public object img { get; set; }
        public string role { get; set; }
        public List<Site> sites { get; set; }
    }

    public enum UserRole
    {
        Admin,
        Owner,
        Customer,
        None,
    }
    public class Site
    {
        public int site_id { get; set; }
        public string site_name { get; set; }
        public string site_label { get; set; }
        public string site_role { get; set; }
    }
    public class Config
    {
        public int config_id { get; set; }
        public string type { get; set; }
        public string detail { get; set; }
        public string status { get; set; }
    }

    public class Control
    {
        public int control_id { get; set; }
        public string label { get; set; }
        public double last_value { get; set; }
    }

    public class DeviceNode : INotifyPropertyChanged
    {
        public int site_id { get; set; }
        public int contract_id { get; set; }
        public string contract_number { get; set; }
        public int gateway_id { get; set; }
        public string gateway_name { get; set; }
        public double gateway_lat { get; set; }
        public double gateway_long { get; set; }
        public string type { get; set; }
        public int? device_id { get; set; }
        public string device_name { get; set; }
        public int? device_style { get; set; }
        public double? lat { get; set; }
        public double? @long { get; set; }
        public int? group_id { get; set; }
        public string group_name { get; set; }
        public string description { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }

        public double StatusValue
        {
            get => controls?.FirstOrDefault(c => c.label == "status")?.last_value ?? 0;
            set
            {
                var ctrl = controls?.FirstOrDefault(c => c.label == "status");
                if (ctrl != null)
                {
                    ctrl.last_value = value;
                    OnPropertyChanged(nameof(StatusValue));
                }
            }
        }


        public string DimmerValue
        {
            get => controls?.FirstOrDefault(c => c.label == "dimmer" || c.label == "Dimmer")?.last_value.ToString() + "%" ?? "0%";
            set
            {
                var ctrl = controls?.FirstOrDefault(c => c.label == "dimmer" || c.label == "Dimmer");
                if (ctrl != null)
                {
                    if (double.TryParse(value.Replace("%", ""), out double parsedValue))
                    {
                        ctrl.last_value = parsedValue;
                        OnPropertyChanged(nameof(DimmerValue));
                    }
                }
            }
        }

        public string BattValue
        {
            get
            {
                var val = controls?.FirstOrDefault(c => c.label == "batt" || c.label == "Batt")?.last_value;
                return val.HasValue ? (val.Value ).ToString() + "%" : "0%";
            }
            set
            {
                var ctrl = controls?.FirstOrDefault(c => c.label == "batt" || c.label == "Batt");
                if (ctrl != null)
                {
                    if (double.TryParse(value.Replace("%", ""), out double parsedValue))
                    {
                        ctrl.last_value = parsedValue;
                        OnPropertyChanged(nameof(BattValue));
                    }
                }
            }
        }

        public string BattVolt
        {
            get
            {
                var val = controls?.FirstOrDefault(c => c.label == "batt_volt/mv")?.last_value;
                return val.HasValue ? (val.Value/1000.0).ToString("F2") + "V" : "0V";
            }
            set
            {
                var ctrl = controls?.FirstOrDefault(c => c.label == "batt_volt/mv");
                if (ctrl != null)
                {
                    if (double.TryParse(value.Replace("0V", ""), out double parsedValue))
                    {
                        ctrl.last_value = parsedValue;
                        OnPropertyChanged(nameof(BattVolt));
                    }
                }
            }
        }

        public string Capacity
        {
            get
            {
                var val = controls?.FirstOrDefault(c => c.label == "capacity")?.last_value;
                return val.HasValue ? (val.Value / 1000.0).ToString("F2") + "Ah" : "0Ah";
            }
            set
            {
                var ctrl = controls?.FirstOrDefault(c => c.label == "capacity");
                if (ctrl != null)
                {
                    if (double.TryParse(value.Replace("Ah", ""), out double parsedValue))
                    {
                        ctrl.last_value = parsedValue;
                        OnPropertyChanged(nameof(BattValue));
                    }
                }
            }
        }


 
        public List<Control> controls { get; set; }
        public List<Config> config { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
