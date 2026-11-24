/*using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Net.Http.Json;
namespace Beat_Legend.Services
{
    internal class TestApi
    {
        public class ServiceApi
        {
            private readonly HttpClient _http = new()
            {
                BaseAddress = new Uri("https://api-cartes-g1.fldsio.com/swagger") // Android émulateur ; sinon https://localhost:5001/
            };

            public async Task<bool> LoginAsync(string Username, string password)
            {
                var response = await _http.PostAsJsonAsync("auth/login", new { Username, Password });
                return response.IsSuccessStatusCode;
            }
        }
    }
}

*/