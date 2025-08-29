using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WatsonWebsocket;
using Newtonsoft.Json.Linq;
using Microsoft.Maui.Controls;
using System.Net.NetworkInformation;


namespace Lamp.Services
{
    public class IoTClient
    {
        public event EventHandler OnConnected;
        public event EventHandler OnDisconnected;
        public event EventHandler<IoTLoginPayload> OnLoggedin;
        public event EventHandler<string> OnRecieved;
        public event EventHandler<IoTPayload> OnRecievedCommand;
        public bool IsConnected = false;
        public bool IsLoggedin = false;

        private WatsonWsClient client;
        public IoTClient()
        {
            //string serverIp = "192.168.1.20"; // Replace with IP or domain
            string serverIp = "archismarthome.com"; // Replace with IP or domain
            int serverPort = 8000;
            string endpoint = "echo";
            bool isSecure = true;


            var uri = new Uri($"{(isSecure ? "wss" : "ws")}://{serverIp}:{serverPort}/{endpoint}");
            client = new WatsonWsClient(uri);

            client.ServerConnected += (s, e) =>
            {
                IsConnected = true;
                //Console.WriteLine("Connected to server.");

                OnConnected?.Invoke(s, e);
            };

            client.ServerDisconnected += (s, e) =>
            {
                IsConnected = false;
                //Console.WriteLine("Disconnected from server.");

                OnDisconnected?.Invoke(s, e);
            };

            client.MessageReceived += (s, msg) =>
            {
                string message = Encoding.UTF8.GetString(msg.Data);
                //Console.WriteLine("Message received: " + message);

                var json = JsonConvert.DeserializeObject<IoTPayload>(message);
                if (json != null && json.param != null)
                {
                    if (json.cmd == 1)
                    {
                        //[DOTNET] Message received: {"cmd":1,"param":{"Success":true,"MemberID":2,"Name":"NottingHam Smith Ally","DeviceType":1,"Status":0,"Message":"Welcome to IOT Server"}}

                        var loginstring = JsonConvert.SerializeObject(json.param);
                        var loginmodel = JsonConvert.DeserializeObject<IoTLoginPayload>(loginstring);
                        OnLoggedin?.Invoke(null, loginmodel);
                    }
                    else
                    {
                        OnRecievedCommand?.Invoke(s, json);
                    }
                }
                else
                {
                    OnRecieved?.Invoke(s, message);
                }
            };
            //Connect();
        }
        public void Connect()
        {
            if (client != null)
            {
                client.Start();
            }
        }
        public void SendControl(int _member, int _device, int _control, double _value)
        {
            if (client != null && client.Connected)
            {
                var p = new
                {
                    cmd = Command.DeviceControl,
                    param = new
                    {
                        Member = _member,
                        Device = _device,
                        Ctrl = _control,
                        V = _value
                    }
                };
                var json = ObjToJSON(p);
                Send(json);
            }
        }
        public void Login(string _username, string _password)
        {
            if (client != null && client.Connected)
            {
                var p = new
                {
                    cmd = 1,
                    param = new
                    {
                        Username = _username,
                        Password = _password
                    }
                };
                var json = ObjToJSON(p);
                Send(json);
            }
        }
        public void FriendRequest()
        {
            if (client != null && client.Connected)
            {
                var p = new
                {
                    cmd = 32,
                    param = new
                    {
                        
                    }
                };
                var json = ObjToJSON(p);
                Send(json);
            }
        }
        public void Send(string _payload)
        {
            if (client != null && client.Connected)
            {
                client.SendAsync(_payload).Wait();
            }
        }

        string ObjToJSON(object _obj)
        {
            string json = "";
            json = JsonConvert.SerializeObject(_obj);
            return json;
        }
    }

    public enum Command
    {
        UnknowCommand = 0,
        Login = 1,
        Redirect = 7,
        Logout = 2,
        DeviceControl = 3,
        DeviceControlByteArray = 30,
        DeviceUpdateValue = 31,
        DeviceUpdateValueAddHistotory = 35,
        DeviceUpdateValueCombo = 33,
        GetFriendInformation = 32,
        FriendInformation = 34,
        DeviceControlCustom = 4,
        DeviceControlCombo = 5,
        FriendStatus = 9,
        Ping = 91,
        Pong = 92,
        ServerMessage = 90,
        CommandReject = 99
    };


    public class IoTPayload
    {
        public int cmd { get; set; } = -1;
        public object param { get; set; }
    }
    public class IoTMessagePayload
    {
        public int status { get; set; }
        public string message { get; set; }
    }
    public class IoTLoginPayload
    {
        //Message received: { "cmd":1,"param":{ "Success":false,"MemberID":0,"Name":"","DeviceType":0,"Status":1,"Message":"password is invalid"} }
        public bool Success { get; set; }
        public int MemberID { get; set; }
        public int DeviceType { get; set; }
        public int Status { get; set; }
        public string Name { get; set; }
        public string Message { get; set; }
    }
    public class IoTDeviceControlPayload
    {
        /*let p = {
            Member: jpayload.Member,
            Device: jpayload.Device,
            Ctrl: jpayload.Ctrl,
            V: jpayload.V,
            R: jpayload.R
            };*/
        public int Member { get; set; }
        public int Device { get; set; }
        public int Ctrl { get; set; }
        public double V { get; set; }
        public int R { get; set; }
    }
    public class IoTDeviceUpdateValuePayload
    {
        //{"cmd":31,"param":{"Member":5,"Device":3001,"Ctrl":1,"V":1}}
        public int Member { get; set; }
        public int Device { get; set; }
        public int Ctrl { get; set; }
        public double V { get; set; }
    }
}

