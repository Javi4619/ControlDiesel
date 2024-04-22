using ControlDiesel.APP.Models;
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
#if DEBUG
        string URL = "https://8801-45-188-76-84.ngrok-free.app/";
#else
        string URL = "https://controldiesel.azurewebsites.net/";
#endif

        public ApiService()
        {
            clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
        }

        public async Task<CatalogsResponse> GetCatalogs()
        {
            httpClient = new HttpClient(clientHandler);
            httpClient.Timeout = TimeSpan.FromMinutes(2);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SettingsApp.Token);
            CatalogsResponse data = new CatalogsResponse();
            var url = $"{URL}api/Catalog";
            var response = await httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                data = await response.Content.ReadFromJsonAsync<CatalogsResponse>();
            }
            return data;
        }

        public async Task<OpRecordsOfLoad> PostOperation(OperationRequest request)
        {
            httpClient = new HttpClient(clientHandler);
            httpClient.Timeout = TimeSpan.FromMinutes(2);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SettingsApp.Token);
            OpRecordsOfLoad data = new OpRecordsOfLoad();
            var url = $"{URL}api/Operation";
            var response = await httpClient.PostAsJsonAsync(url, request);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return data;
            }
            else
            {
                throw new Exception(result);
            }
        }
    }
}
