using Font_End.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Font_End.ViewModel
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7186")
            };
        }

        public async Task<List<MenuItem>> GetRandomMenuItems(int count = 5)
        {
            return await _http.GetFromJsonAsync<List<MenuItem>>($"api/Menu/random?count={count}");
        }

        public async Task<List<MenuItem>> GetAll()
        {
            return await _http.GetFromJsonAsync<List<MenuItem>>("api/Menu");
        }
    }
}
