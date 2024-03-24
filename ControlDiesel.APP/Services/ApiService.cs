using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Services
{
    public class ApiService
    {
        HttpClient httpClient;
        HttpClientHandler clientHandler = new HttpClientHandler();
        string URL = "https://suindi-qa.com/";

        public ApiService()
        {
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
        }

        public async Task<UserResponse> GetUserDataAsync()
        {
            httpClient = new HttpClient(clientHandler);
            httpClient.Timeout = TimeSpan.FromMinutes(2);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SettingsApp.Token);
            UserResponse data = new UserResponse();
            var url = $"{URL}api/getMyUser?id_corp=1";
            var response = await httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                data = await response.Content.ReadFromJsonAsync<UserResponse>();
            }
            return data;
        }
    }
}
