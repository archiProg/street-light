using Lamp.Models;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lamp.Services
{
    public static class HTTPAgent
    {
        static long ExpireAt = 0;
        /// <summary>
        /// Normal Post request to the server.
        /// </summary>
        /// <param name="_endpoint"></param>
        /// <param name="_body"></param>
        /// <param name="_header"></param>
        /// <returns></returns>
        public static async Task<APIResult> Post(string _endpoint, string _body, Dictionary<string, string> _header = null)
        {
            var options = new RestClientOptions()//$"{Provider.APIHost}"
            {
                //MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest($"{_endpoint}", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            if (_header != null)
            {
                foreach (var item in _header)
                {
                    request.AddHeader(item.Key, item.Value);
                }
            }
            //request.AddHeader("Authorization", "••••••");
            //request.AddHeader("Cookie", "connect.sid=s%3AsTA_qBMmVn-Uw0cnKmsbFdD5axmKIgtg.qsjVY7KZWuJG4Hbd0H0hu5cg%2FuLuH7EtyzAEbe6Ft2Y; lang=en");

            request.AddStringBody(_body, DataFormat.Json);
            RestResponse response = await client.ExecuteAsync(request);
            Console.WriteLine($"Login Response:::{response.Content}");

            return new APIResult
            {
                Message = response?.Content?.ToString(),
                HttpStatusCode = response.StatusCode,
            };
        }
        /// <summary>
        /// Post request with JWT token to the server.
        /// </summary>
        /// <returns></returns>
        public static async Task<APIResult> PostJWT(string _endpoint, string _body, Dictionary<string, string> _header = null)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now > ExpireAt || string.IsNullOrEmpty(Provider.UserToken))//Check if the token is expired
            {
                // If the token is expired, Need to refresh it.
                var body = new
                {
                    email = AppPreferences.Email,
                    password = AppPreferences.Password,
                };
                var loginReq = await Post($"{Provider.APIHost}/api/loginv2", JsonConvert.SerializeObject(body));
                if (loginReq.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    var loginres = JsonConvert.DeserializeObject<loginv2>(loginReq?.Message?.ToString());
                    //Grab the data
                    Provider.ProfileName = loginres.user.member_name;
                    Provider.Username = loginres.user.username;
                    Provider.UserEmail = loginres.user.email;
                    Provider.UserToken = loginres.token;
                    Provider.UserImage = loginres.user?.img?.ToString();
                    Provider.SiteList = loginres.user?.sites;
                    int secondsInOneDay = 60 * 60 * 24; // 1 day
                    int expireOffset = secondsInOneDay - 10;  // 1 day minus 10 sec
                    ExpireAt = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expireOffset);
                    //ExpireAt = (long)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (60 * 60 * 24); // 1 day
                    Console.WriteLine($"ExpireAt:::{ExpireAt}");
                    if (Enum.TryParse(loginres.user?.role, out UserRole role))
                    {
                        Provider.UserRole = role;
                    }
                    else
                    {
                        Provider.UserRole = UserRole.None; // or handle error
                    }

                }
            }
            if (_header != null)
            {
                if (!_header.ContainsKey("Authorization"))
                {
                    _header.Add("Authorization", $"Bearer {Provider.UserToken}");
                }
            }
            else
            {
                _header = new Dictionary<string, string>();
                _header.Add("Authorization", $"Bearer {Provider.UserToken}");
            }
            var res = await Post(_endpoint, _body, _header);
            return new APIResult
            {
                HttpStatusCode = res.HttpStatusCode,
                Message = res.Message
            };
        }
        /// <summary>
        /// Normal Get request to the server.
        /// </summary>
        /// <param name="_endpoint"></param>
        /// <param name="_body"></param>
        /// <param name="_header"></param>
        /// <returns></returns>
        public static async Task<APIResult> Get(string _endpoint, Dictionary<string, string> _header = null)
        {
            var options = new RestClientOptions()//$"{Provider.APIHost}"
            {
                //MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest($"{_endpoint}", Method.Get);
            
            if (_header != null)
            {
                foreach (var kv in _header)
                {
                    request.AddHeader(kv.Key, kv.Value);
                }
            }
            /*if (!string.IsNullOrWhiteSpace(_body))
            {
                request.AddParameter("text/plain", _body, ParameterType.RequestBody);
            }*/
            RestResponse response = await client.ExecuteAsync(request);
            Console.WriteLine(response.Content);

            return new APIResult
            {
                Message = response?.Content?.ToString(),
                HttpStatusCode = response.StatusCode,
            };
        }
        /// <summary>
        /// Get request with JWT token to the server.
        /// </summary>
        /// <param name="_endpoint"></param>
        /// <param name="_body"></param>
        /// <param name="_header"></param>
        /// <returns></returns>
        public static async Task<APIResult> GetJWT(string _endpoint, Dictionary<string, string> _header = null)
        {
            Console.WriteLine($"GetJWT:::{_endpoint}");
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now > ExpireAt || string.IsNullOrEmpty(Provider.UserToken))//Check if the token is expired
            {
                // If the token is expired, Need to refresh it.
                var body = new
                {
                    email = AppPreferences.Email,
                    password = AppPreferences.Password,
                };
                var loginReq = await Post($"{Provider.APIHost}/api/loginv2", JsonConvert.SerializeObject(body));
                if (loginReq.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    var loginres = JsonConvert.DeserializeObject<loginv2>(loginReq?.Message?.ToString());
                    //Grab the data
                    Provider.ProfileName = loginres.user.member_name;
                    Provider.Username = loginres.user.username;
                    Provider.UserEmail = loginres.user.email;
                    Provider.UserToken = loginres.token;
                    Provider.UserImage = loginres.user?.img?.ToString();
                    Provider.SiteList = loginres.user?.sites;
                    int secondsInOneDay = 60 * 60 * 24; // 1 day
                    int expireOffset = secondsInOneDay - 10;  // 1 day minus 10 sec
                    ExpireAt = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expireOffset);
                    //ExpireAt = (long)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (60 * 60 * 24); // 1 day
                    Console.WriteLine($"ExpireAt:::{ExpireAt}");
                    if (Enum.TryParse(loginres.user?.role, out UserRole role))
                    {
                        Provider.UserRole = role;
                    }
                    else
                    {
                        Provider.UserRole = UserRole.None; // or handle error
                    }
                    
                }
            }
            if (_header != null)
            {
                if (!_header.ContainsKey("Authorization"))
                {
                    _header.Add("Authorization", $"Bearer {Provider.UserToken}");
                }                
            }
            else
            {
                _header = new Dictionary<string, string>();
                _header.Add("Authorization", $"Bearer {Provider.UserToken}");
            }
            var res = await Get(_endpoint, _header);
            return new APIResult
            {
                HttpStatusCode = res.HttpStatusCode,
                Message = res.Message
            };
        }
    }
}
