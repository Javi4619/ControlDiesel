using ControlDiesel.APP.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Services
{
    public class ApiService
    {
        private readonly HttpClientHandler _clientHandler = new HttpClientHandler();
        private HttpClient _httpClient;

        // PRODUCCIÓN
        private const string BaseUrl = "https://calizaapi-dse3ehapeccfbwf8.canadacentral-01.azurewebsites.net/";
        // NGROK (testing)
        // private const string BaseUrl = "https://8801-45-188-76-84.ngrok-free.app/";

        public ApiService()
        {
            // Si tu backend usa TLS self-signed en entornos de prueba:
            _clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

            _httpClient = new HttpClient(_clientHandler)
            {
                Timeout = TimeSpan.FromMinutes(2),
                BaseAddress = new Uri(BaseUrl)
            };

            // Si más adelante agregas Auth:
            // _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SettingsApp.Token);
        }

        // -------------------------
        // Catálogos (existente)
        // -------------------------
        public async Task<CatalogsResponse> GetCatalogs()
        {
            var url = "api/Catalog";
            using var response = await _httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            var data = await response.Content.ReadFromJsonAsync<CatalogsResponse>();
            return data ?? new CatalogsResponse();
        }

      
        public async Task<List<MachineType>> GetMachineTypes()
        {
            var url = "api/Catalog/machine-types"; // ← CORREGIDO
            using var response = await _httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception(result);
            return await response.Content.ReadFromJsonAsync<List<MachineType>>() ?? new List<MachineType>();
        }

        // Máquinas filtradas por tipo
        public async Task<List<Machine>> GetMachinesByType(int? typeId)
        {
            var url = typeId.HasValue ? $"api/Catalog/machines?typeId={typeId.Value}"
                                      : "api/Catalog/machines"; // ← CORREGIDO
            using var response = await _httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception(result);
            return await response.Content.ReadFromJsonAsync<List<Machine>>() ?? new List<Machine>();
        }

     
        public async Task<PerfDto?> GetLastPerformance(int machid)
        {
            var url = $"api/consumption/last-performance?machid={machid}";
            using var response = await _httpClient.GetAsync(url);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            var data = await response.Content.ReadFromJsonAsync<PerfDto>();
            return data;
        }

        public async Task<OpRecordsOfLoad> PostOperation(OperationRequest request)
        {
            var url = "api/Operation";
            using var response = await _httpClient.PostAsJsonAsync(url, request);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            // La API devuelve el registro creado (CreatedAtAction con el item)
            var created = await response.Content.ReadFromJsonAsync<OpRecordsOfLoad>();
            return created ?? new OpRecordsOfLoad();
        }
    }
}
