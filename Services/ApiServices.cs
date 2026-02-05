using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WishListWeb.Models;

namespace WishListWeb.Services
{
    public class ApiServices
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiServices(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private void SetAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<List<WishViewModel>> GetWishes()
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync("api/Wish");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<WishViewModel>>(content, _jsonOptions) ?? new List<WishViewModel>();
            }
            return new List<WishViewModel>();
        }

        public async Task<ApiResponse<LoginResponse>> Login(LoginViewModel model)
        {
            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/auth/login", content);
            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<LoginResponse>(await response.Content.ReadAsStringAsync(), _jsonOptions);
                return new ApiResponse<LoginResponse> { Success = true, Data = result };
            }
            return new ApiResponse<LoginResponse> { Success = false };
        }
    }
}