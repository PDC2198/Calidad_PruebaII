using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using EvaluaciónII.Models;

namespace EvaluaciónII.Services
{
    public class UserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Obtener lista de usuarios
        public async Task<UserResponse> GetUsersAsync(int page, int resultsPerPage)
        {
            string apiUrl = $"https://randomuser.me/api/?page={page}&results={resultsPerPage}&seed=abc";
            var response = await _httpClient.GetStringAsync(apiUrl);

            // Deserializar la respuesta a UserResponse
            return JsonConvert.DeserializeObject<UserResponse>(response);
        }

        // Obtener detalles de un usuario por email
        public async Task<User> GetUserDetailsAsync(string email)
        {
            var response = await _httpClient.GetAsync($"https://randomuser.me/api/?email={email}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var userResponse = JsonConvert.DeserializeObject<UserResponse>(content);
                return userResponse?.Results?.FirstOrDefault();
            }
            return null;
        }

    }
}
