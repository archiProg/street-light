using System;
using System.Collections.Generic;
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

    public class DeviceNode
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
        public List<Control> controls { get; set; }
        public List<Config> config { get; set; }
    }
}
